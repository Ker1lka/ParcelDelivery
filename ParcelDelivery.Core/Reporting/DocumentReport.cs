using System;
using System.Globalization;
using System.Text;
using ParcelDelivery.Core.Documents;
using ParcelDelivery.Core.Legacy;

namespace ParcelDelivery.Core.Reporting;

/// <summary>
/// Формує текстове представлення звіту по документу доставки без побічних ефектів.
/// </summary>
public static class DocumentReport
{
    /// <summary>
    /// Генерує текст звіту на основі запиту та результату розрахунку.
    /// </summary>
    /// <param name="request">Вхідний запит документа доставки.</param>
    /// <param name="result">Результат розрахунку суми та статусу.</param>
    /// <returns>Сформований текст звіту.</returns>
    public static string TextOf(TotalRequest request, TotalResult result)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(result);

        CultureInfo culture = CultureInfo.InvariantCulture;
        StringBuilder text = new();
        text.AppendLine($"Документ No {request.DocumentId}");
        text.AppendLine($"Клієнт: {request.Client.Name}");

        foreach (OrderLine line in request.Lines)
        {
            text.AppendLine($"{line.Sku} x {line.Quantity}");
        }

        text.AppendLine(string.Format(culture, "Разом: {0:F2}", result.Total));
        text.AppendLine($"Стан: {result.Status}");

        return text.ToString();
    }
}