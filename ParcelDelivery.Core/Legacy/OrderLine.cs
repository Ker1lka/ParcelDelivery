namespace ParcelDelivery.Core.Legacy;

/// <summary>
/// Позиція відправлення у вихідному методі розрахунку.
/// </summary>
public sealed class OrderLine
{
    /// <summary>
    /// Отримує або задає код чи артикул позиції.
    /// </summary>
    public string Sku { get; set; } = string.Empty;

    /// <summary>
    /// Отримує або задає кількість одиниць позиції.
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Отримує або задає ціну за одиницю позиції.
    /// </summary>
    public decimal UnitPrice { get; set; }
}