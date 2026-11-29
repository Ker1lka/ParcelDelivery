namespace ParcelDelivery.Domain;

/// <summary>Відправлення у каталозі.</summary>
public class Parcel
{
    /// <summary>Код відправлення.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Назва відправлення.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Вартість відправлення.</summary>
    public decimal Price { get; set; }

    /// <summary>Доступна кількість на складі.</summary>
    public int Stock { get; set; }
}
