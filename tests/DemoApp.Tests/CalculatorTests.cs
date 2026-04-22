using DemoApp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DemoApp.Tests;

[TestClass]
public class CalculatorTests
{
    [TestMethod]
    public void Add_WhenTwoPositiveNumbers_ReturnsSum()
    {
        var sut = new Calculator();

        var result = sut.Add(2, 3);

        Assert.AreEqual(5, result);
    }

    [TestMethod]
    public void Divide_WhenDivisorIsNonZero_ReturnsQuotient()
    {
        var sut = new Calculator();

        var result = sut.Divide(10, 2);

        Assert.AreEqual(5, result);
    }

    [TestMethod]
    public void Divide_WhenDivisorIsZero_ThrowsDivideByZeroException()
    {
        var sut = new Calculator();

        Assert.ThrowsException<DivideByZeroException>(() => sut.Divide(10, 0));
    }
}
