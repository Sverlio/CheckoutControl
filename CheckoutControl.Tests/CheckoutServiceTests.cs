using CheckoutControl.Core;
using Moq;
using NUnit.Framework;

namespace CheckoutControl.Tests;

[TestFixture]
public class CheckoutServiceTests
{
    // Един примерен тест. НЕ го изтривайте.
    [Test]
    public void IsFreeDelivery_Amount150_ReturnsTrue()
    {
        // Arrange
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        // Act
        bool actual = checkout.IsFreeDelivery(150m);

        // Assert
        Assert.That(actual, Is.True);
    }

    [TestCase(99,false)]
    [TestCase(100,true)]
    [TestCase(101,true)]
    public void TestCaseIsFreeDelivery(decimal amount ,bool result)
    {
        // Arrange
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        // Act
        bool actual = checkout.IsFreeDelivery(amount);

        // Assert
        Assert.That(actual, Is.EqualTo(result));
    }

    [Test]
    public void IsFreeDelivery_ThrowsEx()
    {
        // Arrange
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        // Act
        bool actual = checkout.IsFreeDelivery(-1m);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => checkout.IsFreeDelivery(-1m));
    }

    [Test]
    public void Does_SAVE10_ReturnsTheNewPrice()
    {
        // Arrange
        var discountMock = new Mock<IDiscountService>();

        discountMock.Setup(x => x.GetDiscount("SAVE10")).Returns(10m);

        var checkout = new CheckoutService(discountMock.Object);

        decimal actual = checkout.CalculateFinalPrice(80m, "SAVE10");

        Assert.That(actual, Is.EqualTo(70m));
    }

    [Test]
    public void Is_SAVE10_UsedOnce()
    {
        var discountMock = new Mock<IDiscountService>();
        discountMock.Setup(x => x.GetDiscount("SAVE10")).Returns(10m);

        var checkout = new CheckoutService(discountMock.Object);

        checkout.CalculateFinalPrice(80m, "SAVE10");

        discountMock.Verify(x => x.GetDiscount("SAVE10"), Times.Once);
    }

    [Test]
    public void CalculateFinalPrice_TestFor_EmptyPromoCode_()
    {
        var discountMock = new Mock<IDiscountService>();

        var checkout = new CheckoutService(discountMock.Object);

        decimal actual = checkout.CalculateFinalPrice(80m, "");

        Assert.That(actual, Is.EqualTo(80m));

        discountMock.Verify(x => x.GetDiscount(It.IsAny<string>()), Times.Never);
    }



    // ТУК ДОБАВЕТЕ СВОИТЕ ТЕСТОВЕ.
    // 1) [TestCase] за 99, 100 и 101
    // 2) Assert.Throws при отрицателна сума
    // 3) Setup / Returns + Assert.That за промокод SAVE10
    // 4) Verify / Times.Once за SAVE10
    // 5) Verify / Times.Never за празен промокод
}
