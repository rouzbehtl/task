namespace DiscountCalculator;

/// <summary>
/// نتیجه محاسبه تخفیف سفارش را نگه می‌دارد.
/// </summary>
/// <param name="DiscountAmount">مبلغ تخفیف پس از گرد کردن تا دو رقم اعشار.</param>
/// <param name="FinalAmount">مبلغ نهایی سفارش پس از کسر تخفیف.</param>
public readonly record struct DiscountResult(
    decimal DiscountAmount,
    decimal FinalAmount);

/// <summary>
/// محاسبه‌گر مستقل تخفیف درصدی سفارش.
/// این کلاس به دیتابیس، شبکه یا زیرساخت برنامه وابستگی ندارد.
/// </summary>
public static class OrderDiscountCalculator
{
    /// <summary>
    /// تخفیف سفارش را بر اساس مبلغ اولیه و درصد تخفیف محاسبه می‌کند.
    /// </summary>
    /// <param name="subtotal">مبلغ اولیه سفارش؛ باید صفر یا بیشتر باشد.</param>
    /// <param name="percentage">درصد تخفیف؛ باید بین صفر تا صد باشد.</param>
    /// <returns>مبلغ تخفیف و مبلغ نهایی قابل پرداخت.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// اگر مبلغ اولیه منفی یا درصد تخفیف خارج از بازه صفر تا صد باشد.
    /// </exception>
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
