namespace ParcelDelivery.Core.Domain;

/// <summary>Документ доставки відправлення.</summary>
public sealed class Delivery
{
    private readonly List<DeliveryLine> _lines = new();

    public int Id { get; init; }

    public int CustomerId { get; init; }

    public DeliveryStatus Status { get; set; } = DeliveryStatus.New;

    public DateTimeOffset CreatedAt { get; init; }

    public IReadOnlyList<DeliveryLine> Lines => _lines;

    /// <summary>Додає позицію до доставки.</summary>
    /// <param name="line">Позиція доставки, яку потрібно додати.</param>
    public void AddLine(DeliveryLine line) => _lines.Add(line);

    /// <summary>Обчислює підсумкову вартість доставки з урахуванням оплати за доставку.</summary>
    /// <returns>Підсумкова вартість доставки або 0, якщо доставка порожня чи скасована.</returns>
    public decimal Total()
    {
        const decimal deliveryPay = 50.00m;

        if (_lines.Count == 0 || Status == DeliveryStatus.Cancelled)
        {
            return 0m;
        }

        decimal sum = 0m;
        foreach (DeliveryLine line in _lines)
        {
            sum += line.Amount;
        }

        return sum + deliveryPay;
    }
}
