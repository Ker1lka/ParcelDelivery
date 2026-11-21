namespace ParcelDelivery.Core.Domain;

/// <summary>Посилка в довіднику об'єктів обліку.</summary>
public sealed class Parcel
{
    public string Code { get; init; } = string.Empty;

    public string Title { get; init; } = string.Empty;

    public decimal Price { get; init; }

    public int Stock { get; init; }
}
