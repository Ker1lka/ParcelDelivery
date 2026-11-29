using System;
using System.Collections.Generic;
using ParcelDelivery.Core.Legacy;
using ParcelDelivery.Core.Validation;
using ParcelDelivery.Domain;

namespace ParcelDelivery.Core.Documents;

/// <summary>
/// Містить виділені підпрограми розрахунку сум, знижок, доставки та переходу стану документа.
/// </summary>
public static class DocumentTotalCalculator
{
    /// <summary>
    /// Обчислює проміжну суму позицій із урахуванням гуртової знижки за кожною позицією.
    /// </summary>
    /// <param name="lines">Список позицій замовлення.</param>
    /// <returns>Проміжна сума позицій.</returns>
    public static decimal SubtotalOf(IReadOnlyList<OrderLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);

        decimal subtotal = 0m;
        foreach (OrderLine line in lines)
        {
            DocumentGuards.ValidateLine(line);

            decimal sum = line.Quantity * line.UnitPrice;
            if (line.Quantity >= PricingRules.BulkQuantity)
            {
                sum -= sum * PricingRules.BulkRate;
            }

            subtotal += sum;
        }

        return subtotal;
    }
public static TotalResult Calculate(TotalRequest request)
{
    DocumentGuards.EnsureRequestValid(request);

    decimal total = SubtotalOf(request.Lines);
    total -= ClientDiscountOf(total, request.Client.IsRegular);
    total -= VolumeDiscountOf(total);
    total -= CouponDiscountOf(total, request.CouponCode);
    total -= WeekendDiscountOf(total, request.CreatedAt);
    total += DeliveryFeeOf(total, request.DeliveryPrice);
    total = request.Status == DocumentStatus.Cancelled
        ? 0m
        : Math.Round(Math.Max(total, 0m), 2);

    return new TotalResult(total, NextStatusOf(request.Status, total));
}

    /// <summary>
    /// Обчислює знижку постійного клієнта від поточної суми.
    /// </summary>
    /// <param name="amount">Поточна сума.</param>
    /// <param name="isRegularClient">Ознака постійного клієнта.</param>
    /// <returns>Розмір знижки постійного клієнта.</returns>
    public static decimal ClientDiscountOf(decimal amount, bool isRegularClient)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);

        return isRegularClient
            ? amount * PricingRules.RegularClientRate
            : 0m;
    }

    /// <summary>
    /// Обчислює знижку за обсягом замовлення залежно від порогових значень суми.
    /// </summary>
    /// <param name="amount">Поточна сума.</param>
    /// <returns>Розмір знижки за обсяг.</returns>
    public static decimal VolumeDiscountOf(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);

        if (amount > PricingRules.LargeOrderFrom)
        {
            return amount * PricingRules.LargeOrderRate;
        }

        if (amount > PricingRules.MediumOrderFrom)
        {
            return amount * PricingRules.MediumOrderRate;
        }

        return 0m;
    }

    /// <summary>
    /// Обчислює знижку за кодом купона з урахуванням обмеження суми.
    /// </summary>
    /// <param name="amount">Поточна сума.</param>
    /// <param name="couponCode">Код купона.</param>
    /// <returns>Розмір знижки за купоном.</returns>
    public static decimal CouponDiscountOf(decimal amount, string? couponCode)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);

        return couponCode switch
        {
            PricingRules.SaleCoupon => amount * PricingRules.CouponSaleRate,
            PricingRules.FixedCoupon when amount > PricingRules.CouponFixedFrom => PricingRules.CouponFixed,
            _ => 0m,
        };
    }

    /// <summary>
    /// Обчислює знижку вихідного дня, якщо документ створено в неділю.
    /// </summary>
    /// <param name="amount">Поточна сума.</param>
    /// <param name="createdAt">Дата створення документа.</param>
    /// <returns>Розмір знижки вихідного дня.</returns>
    public static decimal WeekendDiscountOf(decimal amount, DateOnly createdAt)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);

        return createdAt.DayOfWeek == DayOfWeek.Sunday
            ? amount * PricingRules.WeekendRate
            : 0m;
    }

    /// <summary>
    /// Обчислює вартість доставки, якщо сума менша за поріг безкоштовної доставки.
    /// </summary>
    /// <param name="amount">Поточна сума.</param>
    /// <param name="deliveryPrice">Базова вартість доставки.</param>
    /// <returns>Нарахована плата за доставку.</returns>
    public static decimal DeliveryFeeOf(decimal amount, decimal deliveryPrice)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(deliveryPrice);

        return amount < PricingRules.FreeDeliveryFrom
            ? deliveryPrice
            : 0m;
    }

    /// <summary>
    /// Визначає наступний стан документа без побічних ефектів.
    /// </summary>
    /// <param name="current">Поточний стан документа.</param>
    /// <param name="total">Підсумкова сума документа.</param>
    /// <returns>Новий стан документа.</returns>
    public static DocumentStatus NextStatusOf(DocumentStatus current, decimal total)
        => current switch
        {
            DocumentStatus.New when total > 0m => DocumentStatus.Paid,
            DocumentStatus.Paid => DocumentStatus.Shipped,
            _ => current,
        };
}