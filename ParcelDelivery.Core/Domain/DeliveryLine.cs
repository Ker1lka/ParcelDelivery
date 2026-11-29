namespace ParcelDelivery.Domain;

/// <summary>Позиція у складі доставки.</summary>
public class DeliveryLine
{
    /// <summary>Код позиції відправлення.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Кількість одиниць.</summary>
    public int Quantity { get; set; }

    /// <summary>Ціна за одиницю.</summary>
    public decimal UnitPrice { get; set; }

    /// <summary>Загальна сума рядка.</summary>
    public decimal Amount { get; set; }
}
