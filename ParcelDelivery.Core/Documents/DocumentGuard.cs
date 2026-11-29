using ParcelDelivery.Core.Legacy;
using ParcelDelivery.Domain;

namespace ParcelDelivery.Core.Validation;

/// <summary>
/// Захисні перевірки передумов для документа доставки та його позицій.
/// </summary>
public static class DocumentGuards
{
    /// <summary>
    /// Перевіряє коректність параметрів документа та списку позицій.
    /// </summary>
    /// <param name="docId">Ідентифікатор документа (має бути &gt; 0).</param>
    /// <param name="clientName">Ім'я клієнта (не може бути порожнім або пробільним).</param>
    /// <param name="clientEmail">Електронна пошта клієнта (має містити '@').</param>
    /// <param name="lines">Список позицій (не може бути null або порожнім).</param>
    /// <param name="status">Стан документа (має бути коректним значенням <see cref="DeliveryStatus"/>).</param>
    /// <param name="deliveryPrice">Вартість доставки (не може бути від'ємною).</param>
    public static void ValidateDocumentInput(
        int docId,
        string? clientName,
        string? clientEmail,
        IReadOnlyCollection<OrderLine>? lines,
        DeliveryStatus status,
        decimal deliveryPrice)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(docId);

        if (string.IsNullOrWhiteSpace(clientName))
        {
            throw new ArgumentException("Client name must not be empty.", nameof(clientName));
        }

        if (string.IsNullOrWhiteSpace(clientEmail) || !clientEmail.Contains('@'))
        {
            throw new ArgumentException("Client email must contain '@'.", nameof(clientEmail));
        }

        ArgumentNullException.ThrowIfNull(lines);
        if (lines.Count == 0)
        {
            throw new ArgumentException("Document must contain at least one line.", nameof(lines));
        }

        if (!Enum.IsDefined(status))
        {
            throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown document status.");
        }

        if (deliveryPrice < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(deliveryPrice), deliveryPrice, "Delivery price cannot be negative.");
        }
    }
    /// <summary>
/// Перевіряє коректність повного запиту на розрахунок документа.
/// </summary>
/// <param name="request">Вхідний запит на розрахунок.</param>
public static void EnsureRequestValid(TotalRequest request)
{
    ArgumentNullException.ThrowIfNull(request);
    ArgumentNullException.ThrowIfNull(request.Client);

    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.DocumentId);

    if (string.IsNullOrWhiteSpace(request.Client.Name))
    {
        throw new ArgumentException("Client name must not be empty.", nameof(request));
    }

    if (string.IsNullOrWhiteSpace(request.Client.Email) || !request.Client.Email.Contains('@'))
    {
        throw new ArgumentException("Client email must contain '@'.", nameof(request));
    }

    ArgumentNullException.ThrowIfNull(request.Lines);
    if (request.Lines.Count == 0)
    {
        throw new ArgumentException("Document must contain at least one line.", nameof(request));
    }

    if (!Enum.IsDefined(request.Status))
    {
        throw new ArgumentOutOfRangeException(nameof(request), request.Status, "Unknown document status.");
    }

    ArgumentOutOfRangeException.ThrowIfNegative(request.DeliveryPrice);
}

    /// <summary>
    /// Перевіряє коректність окремої позиції документа.
    /// </summary>
    /// <param name="line">Позиція документа.</param>
    public static void ValidateLine(OrderLine? line)
    {
        ArgumentNullException.ThrowIfNull(line);

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(line.Quantity);

        if (line.UnitPrice < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(line), line.UnitPrice, "Unit price cannot be negative.");
        }
    }
}