namespace ParcelDelivery.Core.Domain;

/// <summary>Позиція доставки: код посилки, кількість і ціна одиниці.</summary>
public sealed class DeliveryLine
{
    public string Code { get; init; } = string.Empty;

    public int Quantity { get; init; }

    public decimal UnitPrice { get; init; }

    public decimal Amount => Quantity * UnitPrice;
}
