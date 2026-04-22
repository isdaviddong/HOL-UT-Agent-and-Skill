using DemoApp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DemoApp.Tests;

[TestClass]
public class DiscountCalculatorTests
{
    [TestMethod]
    public void GetFinalPrice_WhenVip_ReturnsTwentyPercentDiscount()
    {
        var sut = new DiscountCalculator();

        var result = sut.GetFinalPrice(1000m, isVip: true);

        Assert.AreEqual(800m, result);
    }

    [TestMethod]
    public void GetFinalPrice_WhenRegularCustomerAndPriceAtLeast1000_ReturnsTenPercentDiscount()
    {
        var sut = new DiscountCalculator();

        var result = sut.GetFinalPrice(1000m, isVip: false);

        Assert.AreEqual(900m, result);
    }

    [TestMethod]
    public void GetFinalPrice_WhenRegularCustomerAndPriceBelow1000_ReturnsOriginalPrice()
    {
        var sut = new DiscountCalculator();

        var result = sut.GetFinalPrice(999m, isVip: false);

        Assert.AreEqual(999m, result);
    }

    [TestMethod]
    public void GetFinalPrice_WhenPriceIsNegative_ThrowsArgumentOutOfRangeException()
    {
        var sut = new DiscountCalculator();

        Assert.ThrowsException<ArgumentOutOfRangeException>(() => sut.GetFinalPrice(-1m, isVip: false));
    }
}
