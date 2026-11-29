using System;
using System.Collections.Generic;
using ParcelDelivery.Core.Legacy;
using ParcelDelivery.Domain;

namespace ParcelDelivery.Core.Documents;

/// <summary>
/// Дані клієнта для розрахунку документа доставки.
/// </summary>
/// <param name="Name">Ім'я клієнта.</param>
/// <param name="Email">Електронна пошта клієнта.</param>
/// <param name="IsRegular">Ознака постійного клієнта.</param>
public sealed record ClientInfo(
    string Name,
    string Email,
    bool IsRegular);

/// <summary>
/// Вхідний запит на розрахунок вартості та статусу документа доставки.
/// </summary>
/// <param name="DocumentId">Ідентифікатор документа.</param>
/// <param name="Client">Інформація про клієнта.</param>
/// <param name="Lines">Список позицій замовлення.</param>
/// <param name="CreatedAt">Дата створення документа.</param>
/// <param name="CouponCode">Код купона (необов'язковий).</param>
/// <param name="Status">Поточний стан документа.</param>
/// <param name="DeliveryPrice">Вартість доставки.</param>
public sealed record TotalRequest(
    int DocumentId,
    ClientInfo Client,
    IReadOnlyList<OrderLine> Lines,
    DateOnly CreatedAt,
    string? CouponCode,
    DocumentStatus Status,
    decimal DeliveryPrice);

/// <summary>
/// Результат розрахунку підсумкової суми та нового стану документа.
/// </summary>
/// <param name="Total">Підсумкова сума документа.</param>
/// <param name="Status">Оновлений стан документа.</param>
public sealed record TotalResult(
    decimal Total,
    DocumentStatus Status);