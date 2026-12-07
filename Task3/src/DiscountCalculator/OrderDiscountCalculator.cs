namespace DiscountCalculator;

public readonly record struct DiscountResult(
    decimal DiscountAmount,
    decimal FinalAmount);

public static class OrderDiscountCalculator
{
    public static DiscountResult Calculate(decimal subtotal, decimal percentage)
    {
        if (subtotal < 0m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(subtotal),
                subtotal,
                "Subtotal must be zero or greater.");
        }

        if (percentage < 0m || percentage > 100m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(percentage),
                percentage,
                "Discount percentage must be between 0 and 100 inclusive.");
        }

        // Divide the percentage first to avoid an unnecessarily large
        // intermediate value when subtotal is close to decimal.MaxValue.
        var discount = Math.Round(
            subtotal * (percentage / 100m),
            2,
            MidpointRounding.AwayFromZero);

        return new DiscountResult(
            DiscountAmount: discount,
            FinalAmount: subtotal - discount);
    }
}
