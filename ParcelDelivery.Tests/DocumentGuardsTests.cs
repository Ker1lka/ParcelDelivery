using ParcelDelivery.Domain;
using ParcelDelivery.Core.Legacy;
using ParcelDelivery.Core.Validation;
using Xunit;

namespace ParcelDelivery.Tests;

/// <summary>
/// Перевіряє захисні передумови у <see cref="DeliveryStatus"/>.
/// </summary>
public class DocumentGuardsTests
{
    private static List<OrderLine> CreateValidLines() =>
        [
            new OrderLine { Sku = "P-01", Quantity = 2, UnitPrice = 150m },
        ];

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void ValidateDocumentInput_InvalidDocId_Throws(int invalidId)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            DeliveryStatus.ValidateDocumentInput(
                invalidId,
                "Іваненко",
                "i@ex.com",
                CreateValidLines(),
                DocumentStatus.New,
                60m));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ValidateDocumentInput_InvalidClientName_Throws(string? invalidName)
    {
        Assert.Throws<ArgumentException>(() =>
            DeliveryStatus.ValidateDocumentInput(
                1,
                invalidName,
                "i@ex.com",
                CreateValidLines(),
                DocumentStatus.New,
                60m));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-an-email")]
    public void ValidateDocumentInput_InvalidEmail_Throws(string? invalidEmail)
    {
        Assert.Throws<ArgumentException>(() =>
            DeliveryStatus.ValidateDocumentInput(
                1,
                "Іваненко",
                invalidEmail,
                CreateValidLines(),
                DocumentStatus.New,
                60m));
    }

    [Fact]
    public void ValidateDocumentInput_NullLines_Throws()
    {
        Assert.Throws<ArgumentNullException>(() =>
            DeliveryStatus.ValidateDocumentInput(
                1,
                "Іваненко",
                "i@ex.com",
                null,
                DocumentStatus.New,
                60m));
    }

    [Fact]
    public void ValidateDocumentInput_EmptyLines_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            DeliveryStatus.ValidateDocumentInput(
                1,
                "Іваненко",
                "i@ex.com",
                [],
                DocumentStatus.New,
                60m));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ValidateLine_InvalidQuantity_Throws(int invalidQty)
    {
        var line = new OrderLine { Sku = "P-01", Quantity = invalidQty, UnitPrice = 100m };

        Assert.Throws<ArgumentOutOfRangeException>(() => DeliveryStatus.ValidateLine(line));
    }

    [Fact]
    public void ValidateLine_NegativeUnitPrice_Throws()
    {
        var line = new OrderLine { Sku = "P-01", Quantity = 1, UnitPrice = -10m };

        Assert.Throws<ArgumentOutOfRangeException>(() => DeliveryStatus.ValidateLine(line));
    }
}