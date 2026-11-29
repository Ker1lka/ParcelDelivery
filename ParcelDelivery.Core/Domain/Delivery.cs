namespace ParcelDelivery.Domain;

/// <summary>Замовлення на доставку відправлень.</summary>
public class Delivery
{
    /// <summary>Ідентифікатор доставки.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>Ідентифікатор клієнта.</summary>
    public string CustomerId { get; set; } = string.Empty;

    /// <summary>Поточний статус доставки.</summary>
    public DeliveryStatus Status { get; set; }

    /// <summary>Дата і час створення доставки.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Перелік позицій доставки.</summary>
    public List<DeliveryLine> Lines { get; set; } = new List<DeliveryLine>();
}
