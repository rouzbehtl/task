using DiscountCalculator;

namespace DiscountCalculator.Tests;

public sealed class OrderDiscountCalculatorTests
{
    // سناریوهای معتبر: محاسبه عادی، تخفیف صفر و صددرصدی و مبلغ اولیه صفر.
    [Theory]
    [InlineData(200, 10, 20, 180)]
    [InlineData(99.99, 15, 15, 84.99)]
    [InlineData(100, 0, 0, 100)]
    [InlineData(100, 100, 100, 0)]
    [InlineData(0, 25, 0, 0)]
    public void Calculate_ReturnsExpectedAmounts(
        decimal subtotal,
        decimal percentage,
        decimal expectedDiscount,
        decimal expectedFinalAmount)
    {
        var result = OrderDiscountCalculator.Calculate(subtotal, percentage);

        Assert.Equal(expectedDiscount, result.DiscountAmount);
        Assert.Equal(expectedFinalAmount, result.FinalAmount);
    }

    // بررسی گرد کردن مبلغ تخفیف تا دو رقم اعشار با روش AwayFromZero.
    [Theory]
    [InlineData(0.05, 10, 0.01)]
    [InlineData(0.15, 10, 0.02)]
    [InlineData(0.14, 10, 0.01)]
    public void Calculate_RoundsDiscountToTwoPlacesAwayFromZero(
        decimal subtotal,
        decimal percentage,
        decimal expectedDiscount)
    {
        var result = OrderDiscountCalculator.Calculate(subtotal, percentage);

        Assert.Equal(expectedDiscount, result.DiscountAmount);
    }

    // مبلغ اولیه منفی باید با ذکر نام پارامتر نامعتبر رد شود.
    [Fact]
    public void Calculate_WithNegativeSubtotal_ThrowsArgumentOutOfRangeException()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => OrderDiscountCalculator.Calculate(-0.01m, 10m));

        Assert.Equal("subtotal", exception.ParamName);
    }

    // درصد کمتر از صفر یا بیشتر از صد مجاز نیست.
    [Theory]
    [InlineData(-0.01)]
    [InlineData(100.01)]
    public void Calculate_WithPercentageOutsideRange_ThrowsArgumentOutOfRangeException(
        decimal percentage)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => OrderDiscountCalculator.Calculate(100m, percentage));

        Assert.Equal("percentage", exception.ParamName);
    }

    // حالت مرزی: تخفیف صددرصدی برای بزرگ‌ترین مقدار decimal نباید
    // به دلیل یک ضرب میانی غیرضروری دچار سرریز شود.
    [Fact]
    public void Calculate_WithMaximumSubtotalAndFullDiscount_DoesNotOverflowIntermediateMultiplication()
    {
        var result = OrderDiscountCalculator.Calculate(decimal.MaxValue, 100m);

        Assert.Equal(decimal.MaxValue, result.DiscountAmount);
        Assert.Equal(0m, result.FinalAmount);
    }
}
