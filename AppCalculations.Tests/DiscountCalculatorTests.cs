using AppCalculations;
using Xunit;

namespace AppCalculations.Tests;

public class DiscountCalculatorTests
{
    [Fact]
    public void Should_Apply_Discount_When_Value_Is_Greater_Than_100()
    {
        var calculator = new DiscountCalculator();
        double purchaseValue = 150.0;
        double expectedValue = 135.0; // 150 - 10%

        var result = calculator.Calculate(purchaseValue);
        Assert.Equal(expectedValue, result);
    }

    [Fact]
    public void Should_Not_Apply_Discount_When_Value_Is_Less_Or_Equal_To_100()
    {
        var calculator = new DiscountCalculator();
        double purchaseValue = 100.0;
        double expectedValue = 100.0;

        var result = calculator.Calculate(purchaseValue);
        Assert.Equal(expectedValue, result);
    }
}