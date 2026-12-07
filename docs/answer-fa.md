# پاسخ تشریحی تسک دوم

## بخش الف — کش توزیع‌شده

### مسئله و معماری
چون سرویس روی چند نود اجرا می‌شود، از Redis مشترک استفاده می‌کنیم؛ نه حافظه محلی مستقل هر نود. الگوی خواندن Cache-Aside است: ابتدا Redis، در cache miss خواندن از منبع اصلی و سپس ذخیره با TTL. کلید نمونه: `catalog:product:{productId}`.

### به‌روزرسانی و invalidation
پس از commit موفق تغییر فروشنده یا موجودی، سرویس مالک داده باید رویداد invalidation شامل نوع موجودیت و شناسه منتشر کند. در این نمونه از Redis Pub/Sub استفاده شده تا نودها اعلان را سریع دریافت کنند و کلید مربوطه حذف شود. TTL کوتاه نقش شبکه ایمنی را دارد.

نکته مهم: Redis Pub/Sub پیام بادوام نیست؛ subscriber قطع‌شده ممکن است پیام را از دست بدهد. برای production انتشار رویداد را با Transactional Outbox به commit دیتابیس متصل می‌کنم و از broker بادوام یا Redis Streams با consumer قابل تکرار استفاده می‌کنم. مصرف‌کننده باید idempotent باشد. اگر چند منبع داده مستقل‌اند، هر منبع باید رویداد تغییر خودش را منتشر کند یا یک سرویس تجمیع‌کننده مسئول هماهنگی باشد.

### Redis در دسترس نباشد
برای endpoint خواندنی/نمایشی **Fail-Open**: با timeout کوتاه cache را bypass و از منبع اصلی می‌خوانیم. مزیت، حفظ availability است؛ هزینه‌اش افزایش بار دیتابیس و احتمالاً latency است. برای مهار آن timeout، circuit breaker، rate limit، محدودیت concurrency و monitoring لازم است. اگر منبع اصلی هم در دسترس نباشد، خطای کنترل‌شده می‌دهیم.

این تصمیم به معنی Fail-Open برای عملیات نوشتن موجودی نیست. رزرو/کاهش موجودی باید در منبع اصلی authoritative و به‌شکل اتمیک انجام شود؛ اتکا به cache می‌تواند overselling ایجاد کند. اگر پاسخ cache‌شده برای تصمیم مالی/موجودی قابل قبول نیست، Fail-Closed یا مراجعه اجباری به منبع اصلی لازم است.

## بخش ب — SQL Server

### فرض schema
چون صورت سؤال schema مشخصی ارائه نمی‌کند، مثال بر اساس این جداول است:
- `Orders(OrderId, CustomerId, CreatedAt, Status)`
- `SellerOrders(SellerOrderId, OrderId, SellerId)`
- `OrderItems(OrderItemId, SellerOrderId, ProductId, Quantity, UnitPrice)`
- `Products(ProductId, Name)`

هر سفارش می‌تواند چند SellerOrder داشته باشد. خروجی، جزئیات اقلام سفارش‌های یک فروشنده در بازه زمانی است. این فرض‌ها باید با دیتابیس واقعی جایگزین شوند.

### کوئری قبل
```sql
SELECT o.*, so.*, oi.*, p.*
FROM dbo.Orders AS o
JOIN dbo.SellerOrders AS so ON so.OrderId = o.OrderId
JOIN dbo.OrderItems AS oi ON oi.SellerOrderId = so.SellerOrderId
JOIN dbo.Products AS p ON p.ProductId = oi.ProductId
WHERE so.SellerId = 200
  AND CONVERT(date, o.CreatedAt) >= '2026-11-01'
  AND CONVERT(date, o.CreatedAt) <  '2026-12-01';
```

اعمال `CONVERT` روی ستون تاریخ می‌تواند مانع seek مؤثر روی ایندکس CreatedAt شود. `SELECT *` نیز ستون‌های غیرضروری را می‌خواند و منتقل می‌کند.

### کوئری بعد
```sql
DECLARE @SellerId int = 200;
DECLARE @FromDate datetime2(0) = '2026-11-01T00:00:00';
DECLARE @ToDate datetime2(0) = '2026-12-01T00:00:00';

SELECT
    o.OrderId, o.CreatedAt, o.Status,
    so.SellerOrderId, so.SellerId,
    oi.OrderItemId, oi.ProductId, p.Name AS ProductName,
    oi.Quantity, oi.UnitPrice
FROM dbo.SellerOrders AS so
JOIN dbo.Orders AS o ON o.OrderId = so.OrderId
JOIN dbo.OrderItems AS oi ON oi.SellerOrderId = so.SellerOrderId
JOIN dbo.Products AS p ON p.ProductId = oi.ProductId
WHERE so.SellerId = @SellerId
  AND o.CreatedAt >= @FromDate
  AND o.CreatedAt < @ToDate
ORDER BY o.CreatedAt DESC, o.OrderId DESC;
```

بازه نیمه‌باز `[FromDate, ToDate)` همه زمان‌های روز آخر را بدون خطای precision پوشش می‌دهد و روی ستون تابع اجرا نمی‌کند. نوع پارامتر باید با نوع ستون هماهنگ باشد تا implicit conversion ایجاد نشود. ترتیب نوشتاری join الزاماً ترتیب اجرای فیزیکی نیست؛ optimizer بر اساس آمار تصمیم می‌گیرد.

### ایندکس‌های شروع پیشنهادی
```sql
CREATE INDEX IX_SellerOrders_SellerId_OrderId
ON dbo.SellerOrders (SellerId, OrderId)
INCLUDE (SellerOrderId);

CREATE INDEX IX_OrderItems_SellerOrderId
ON dbo.OrderItems (SellerOrderId)
INCLUDE (OrderItemId, ProductId, Quantity, UnitPrice);

CREATE INDEX IX_Orders_CreatedAt_OrderId
ON dbo.Orders (CreatedAt, OrderId)
INCLUDE (Status);
```

فرض بر این است که `Products.ProductId` از قبل کلید اصلی/ایندکس‌شده است. قبل از ساخت، ایندکس‌های موجود را بررسی می‌کنم تا ایندکس تکراری نسازم. این ایندکس‌ها نسخه قطعی نیستند: selectivity فروشنده، توزیع تاریخ، حجم داده، الگوی نوشتن و Actual Plan تعیین می‌کنند ترتیب کلیدها و INCLUDEها مناسب‌اند یا خیر.

### Execution Plan و اندازه‌گیری
در SSMS گزینه Include Actual Execution Plan (Ctrl+M) را روشن می‌کنم و با مقادیر پارامتری واقع‌گرایانه اجرا می‌کنم. Actual Rows را با Estimated Rows مقایسه می‌کنم؛ Scan روی جدول بزرگ، Key Lookup پرتعداد، Hash Match/Sort پرهزینه، spill به tempdb، memory grant و هشدار implicit conversion را بررسی می‌کنم. سپس `SET STATISTICS IO, TIME ON` را فعال می‌کنم و logical reads و CPU/elapsed time را قبل و بعد می‌سنجم. بهبود واقعی باید با داده و بار نماینده اندازه‌گیری شود، نه صرفاً درصد cost در plan.

### Partitioning
در قدم اول partitioning پیشنهاد نمی‌کنم؛ ابتدا query، statistics و indexها را اصلاح و اندازه‌گیری می‌کنم. اگر Orders بسیار بزرگ باشد و بیشتر گزارش‌ها بازه تاریخ داشته باشند، partition ماهانه بر اساس `CreatedAt` می‌تواند partition elimination و آرشیو/نگهداری را تسهیل کند. شرط آن استفاده از predicate قابل جست‌وجو روی ستون partition و طراحی درست unique indexها و partition scheme است. Partitioning جای index مناسب را نمی‌گیرد و به‌تنهایی تضمین‌کننده سرعت نیست.
