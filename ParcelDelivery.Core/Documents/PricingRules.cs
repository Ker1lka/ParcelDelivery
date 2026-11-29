namespace ParcelDelivery.Core.Documents;

/// <summary>
/// Іменовані константи порогів, ставок знижок і кодів купонів для розрахунку документа.
/// </summary>
public static class PricingRules
{
    /// <summary>
    /// Мінімальна кількість одиниць для застосування гуртової знижки.
    /// </summary>
    public const int BulkQuantity = 10;

    /// <summary>
    /// Ставка гуртової знижки за позицією.
    /// </summary>
    public const decimal BulkRate = 0.05m;

    /// <summary>
    /// Ставка знижки для постійного клієнта.
    /// </summary>
    public const decimal RegularClientRate = 0.07m;

    /// <summary>
    /// Поріг суми великого замовлення для підвищеної знижки.
    /// </summary>
    public const decimal LargeOrderFrom = 5000m;

    /// <summary>
    /// Ставка знижки для великого замовлення.
    /// </summary>
    public const decimal LargeOrderRate = 0.10m;

    /// <summary>
    /// Поріг суми середнього замовлення для знижки.
    /// </summary>
    public const decimal MediumOrderFrom = 2000m;

    /// <summary>
    /// Ставка знижки для середнього замовлення.
    /// </summary>
    public const decimal MediumOrderRate = 0.05m;

    /// <summary>
    /// Ставка знижки у вихідний день (неділя).
    /// </summary>
    public const decimal WeekendRate = 0.02m;

    /// <summary>
    /// Відсоткова знижка за купоном SALE10.
    /// </summary>
    public const decimal CouponSaleRate = 0.10m;

    /// <summary>
    /// Фіксована знижка за купоном MINUS200.
    /// </summary>
    public const decimal CouponFixed = 200m;

    /// <summary>
    /// Мінімальна сума замовлення для дії купона MINUS200.
    /// </summary>
    public const decimal CouponFixedFrom = 1000m;

    /// <summary>
    /// Поріг суми замовлення, нижче якого нараховується вартість доставки.
    /// </summary>
    public const decimal FreeDeliveryFrom = 1000m;

    /// <summary>
    /// Код купона на 10% знижки.
    /// </summary>
    public const string SaleCoupon = "SALE10";

    /// <summary>
    /// Код купона на фіксовану знижку 200.
    /// </summary>
    public const string FixedCoupon = "MINUS200";
}