namespace DiscountCalculator;

// نتیجه محاسبه تخفیف: مبلغ تخفیف و مبلغ نهایی قابل پرداخت.
public readonly record struct DiscountResult(
    decimal DiscountAmount,
    decimal FinalAmount);

public static class OrderDiscountCalculator
{
    public static DiscountResult Calculate(decimal subtotal, decimal percentage)
    {
        // مبلغ اولیه سفارش نباید منفی باشد.
        if (subtotal < 0m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(subtotal),
                subtotal,
                "Subtotal must be zero or greater.");
        }

        // درصد تخفیف باید بین صفر و صد (با احتساب دو سر بازه) باشد.
        if (percentage < 0m || percentage > 100m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(percentage),
                percentage,
                "Discount percentage must be between 0 and 100 inclusive.");
        }

        // ابتدا درصد را به ضریب تبدیل می‌کنیم تا مقدار میانیِ ضرب،
        // برای مبلغ‌های نزدیک به decimal.MaxValue بی‌دلیل بزرگ نشود.
        // این ترتیب از نظر ریاضی معادل subtotal * percentage / 100 است.
        var discount = Math.Round(
            subtotal * (percentage / 100m),
            2,
            MidpointRounding.AwayFromZero);

        // مبلغ تخفیفِ گرد‌شده از مبلغ اولیه کم می‌شود.
        return new DiscountResult(
            DiscountAmount: discount,
            FinalAmount: subtotal - discount);
    }
}
