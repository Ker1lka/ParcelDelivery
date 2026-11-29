namespace ParcelDelivery.Core.Legacy;

/// <summary>
/// Позиція замовлення у вихідному процесорі доставки.
/// </summary>
public sealed class OrderLine
{
    /// <summary>
    /// Код або артикул позиції.
    /// </summary>
    public string Sku { get; set; } = string.Empty;

    /// <summary>
    /// Кількість одиниць товару.
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Ціна за одиницю товару.
    /// </summary>
    public decimal UnitPrice { get; set; }
}