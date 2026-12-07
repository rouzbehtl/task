using System.Collections.Concurrent;
using System.Text.Json;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);
var redisConnection = builder.Configuration["Redis:Connection"] ?? "localhost:6379";
builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
    ConnectionMultiplexer.Connect(redisConnection));
builder.Services.AddSingleton<CatalogSource>();
builder.Services.AddSingleton<DistributedCatalogCache>();

var app = builder.Build();

app.MapGet("/catalog/{productId:int}", async (
    int productId, DistributedCatalogCache cache, CancellationToken ct) =>
{
    try { return Results.Ok(await cache.GetAsync(productId, ct)); }
    catch (KeyNotFoundException) { return Results.NotFound(); }
});

app.MapPut("/catalog/{productId:int}", async (
    int productId, CatalogUpdate update, CatalogSource source,
    DistributedCatalogCache cache, CancellationToken ct) =>
{
    await source.UpdateAsync(productId, update, ct);
    await cache.PublishInvalidationAsync(productId);
    return Results.NoContent();
});

app.MapGet("/health/redis", (IConnectionMultiplexer redis) =>
    redis.IsConnected ? Results.Ok(new { redis = "connected" }) : Results.StatusCode(503));

app.Run();

public sealed record CatalogUpdate(string SellerName, int AvailableQuantity);
public sealed record CatalogItem(int ProductId, string SellerName, int AvailableQuantity);

// In-memory stand-in for the authoritative repositories/APIs.
// Replace with database-backed repositories in a real deployment.
public sealed class CatalogSource
{
    private readonly ConcurrentDictionary<int, CatalogItem> _items = new(
        new[] { new KeyValuePair<int, CatalogItem>(
            42, new CatalogItem(42, "Demo Seller", 12)) });

    public Task<CatalogItem> GetAsync(int id, CancellationToken ct) =>
        _items.TryGetValue(id, out var item)
            ? Task.FromResult(item)
            : Task.FromException<CatalogItem>(new KeyNotFoundException());

    public Task UpdateAsync(int id, CatalogUpdate update, CancellationToken ct)
    {
        _items[id] = new CatalogItem(id, update.SellerName, update.AvailableQuantity);
        return Task.CompletedTask;
    }
}

public sealed class DistributedCatalogCache
{
    private const string Channel = "catalog:invalidate";
    private static readonly TimeSpan Ttl = TimeSpan.FromSeconds(20);
    private static readonly TimeSpan RedisTimeout = TimeSpan.FromMilliseconds(250);
    private readonly IConnectionMultiplexer _redis;
    private readonly CatalogSource _source;
    private readonly ILogger<DistributedCatalogCache> _logger;

    public DistributedCatalogCache(
        IConnectionMultiplexer redis, CatalogSource source,
        ILogger<DistributedCatalogCache> logger)
    {
        _redis = redis;
        _source = source;
        _logger = logger;
    }

    public async Task<CatalogItem> GetAsync(int id, CancellationToken ct)
    {
        var key = $"catalog:product:{id}";
        try
        {
            var db = _redis.GetDatabase();
            var value = await db.StringGetAsync(key).WaitAsync(RedisTimeout, ct);
            if (value.HasValue)
            {
                var cached = JsonSerializer.Deserialize<CatalogItem>((string)value!);
                if (cached is not null) return cached;
            }

            var item = await _source.GetAsync(id, ct);
            await db.StringSetAsync(key, JsonSerializer.Serialize(item), Ttl)
                .WaitAsync(RedisTimeout, ct);
            return item;
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException)
        {
            _logger.LogWarning(ex, "Redis unavailable; bypassing cache for {ProductId}", id);
            // Fail-open only for this read path; source remains authoritative.
            return await _source.GetAsync(id, ct);
        }
    }

    public async Task PublishInvalidationAsync(int id)
    {
        try
        {
            await _redis.GetSubscriber()
                .PublishAsync(RedisChannel.Literal(Channel), id.ToString())
                .WaitAsync(RedisTimeout);
            await _redis.GetDatabase().KeyDeleteAsync($"catalog:product:{id}")
                .WaitAsync(RedisTimeout);
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException)
        {
            // TTL is fallback only. Production should retry from a durable outbox.
            _logger.LogError(ex, "Invalidation publish/delete failed for {ProductId}", id);
        }
    }
}
