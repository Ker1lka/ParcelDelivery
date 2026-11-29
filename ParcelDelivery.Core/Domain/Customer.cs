namespace ParcelDelivery.Domain;

/// <summary>Клієнт служби доставки.</summary>
public class Customer
{
    /// <summary>Ідентифікатор клієнта.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>Ім'я або назва клієнта.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Ознака постійного клієнта.</summary>
    public bool IsRegular { get; set; }
}
