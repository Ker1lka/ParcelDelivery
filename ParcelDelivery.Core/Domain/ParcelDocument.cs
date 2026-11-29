namespace ParcelDelivery.Domain;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Представляє документ приймання та доставки відправлення.
/// </summary>
public class ParcelDocument
{
    private readonly List<string[]> _lines = new List<string[]>();

    /// <summary>
    /// Ініціалізує новий документ відправлення для вказаного клієнта.
    /// </summary>
    /// <param name="id">Унікальний ідентифікатор документа.</param>
    /// <param name="customerName">Ім'я або назва клієнта.</param>
    public ParcelDocument(string id, string customerName)
    {
        Id = id;
        CustomerName = customerName;
        CreatedAt = DateTime.Now;
    }

    /// <summary>
    /// Отримує ідентифікатор документа.
    /// </summary>
    public string Id { get; private set; }

    /// <summary>
    /// Отримує ім'я або назву клієнта.
    /// </summary>
    public string CustomerName { get; private set; }

    /// <summary>
    /// Отримує поточний код стану документа (0 — новий, 1 — оплачений,
    /// 2 — відправлений, 3 — скасований).
    /// </summary>
    public int Status { get; private set; } = 0;

    /// <summary>
    /// Отримує дату й час створення документа.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Шукає документ відправлення за ідентифікатором у переданому списку.
    /// </summary>
    /// <param name="documents">Список документів для пошуку.</param>
    /// <param name="documentId">Ідентифікатор шуканого документа.</param>
    /// <returns>Знайдений документ або <see langword="null"/>, якщо збігів немає.</returns>
    public static ParcelDocument FindById(List<ParcelDocument> documents, string documentId)
    {
        for (int i = 0; i < documents.Count; i++)
        {
            if (documents[i].Id == documentId)
            {
                return documents[i];
            }
        }

        return null;
    }

    /// <summary>
    /// Додає позицію відправлення до документа.
    /// </summary>
    /// <param name="sku">Код або артикул позиції.</param>
    /// <param name="quantity">Кількість одиниць позиції.</param>
    /// <param name="unitPrice">Ціна за одиницю позиції.</param>
    public void AddLine(string sku, int quantity, decimal unitPrice)
    {
        string[] row = new string[3];
        row[0] = sku;
        row[1] = quantity.ToString();
        row[2] = unitPrice.ToString();
        _lines.Add(row);
    }

    /// <summary>
    /// Обчислює підсумкову суму документа з урахуванням знижок і ПДВ.
    /// </summary>
    /// <param name="isRegularCustomer">Ознака постійного клієнта.</param>
    /// <returns>Округлена до двох знаків підсумкова сума.</returns>
    public decimal CalculateTotal(bool isRegularCustomer)
    {
        decimal total = 0;
        int lineCount = 0;

        for (int i = 0; i < _lines.Count; i++)
        {
            int itemQuantity = int.Parse(_lines[i][1]);
            decimal itemUnitPrice = decimal.Parse(_lines[i][2]);
            total = total + (itemQuantity * itemUnitPrice);
            lineCount = lineCount + 1;
        }

        // Знижки застосовуються до базової суми до нарахування ПДВ.
        if (isRegularCustomer == true && total > 1000)
        {
            total = total * 0.9m;
        }
        else if (total > 5000)
        {
            total = total * 0.85m;
        }
        else
        {
            total = total;
        }

        if (lineCount > 10)
        {
            total = total - 100;
        }

        if (total < 0)
        {
            total = 0;
        }

        // ПДВ 20% нараховується на суму після знижок і обмеження знизу нулем.
        total = total + (total * 0.2m);
        return Math.Round(total, 2);
    }

    /// <summary>
    /// Намагається перевести документ у новий стан за допустимим маршрутом переходів.
    /// </summary>
    /// <param name="newStatus">Цільовий код стану.</param>
    /// <returns><see langword="true"/>, якщо перехід виконано; інакше — <see langword="false"/>.</returns>
    public bool TryChangeStatus(int newStatus)
    {
        // Дозволені лише прямі переходи життєвого циклу, щоб не пропустити
        // оплату або не змінити вже відправлений документ.
        if (Status == 0 && newStatus == 1)
        {
            Status = 1;
            return true;
        }

        if (Status == 1 && newStatus == 2)
        {
            Status = 2;
            return true;
        }

        if (Status == 0 && newStatus == 3)
        {
            Status = 3;
            return true;
        }

        return false;
    }

    /// <summary>
    /// Перевіряє базову коректність полів і стану документа.
    /// </summary>
    /// <returns><see langword="true"/>, якщо документ валідний; інакше — <see langword="false"/>.</returns>
    public bool IsValid()
    {
        if (Id is not null && Id.Length > 0
            && CustomerName is not null && CustomerName.Length > 2
            && _lines.Count > 0 && _lines.Count < 100
            && Status >= 0 && Status <= 3)
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// Формує текстовий звіт за позиціями документа та підсумковою сумою.
    /// </summary>
    /// <returns>Відформатований рядок звіту.</returns>
    public string BuildReport()
    {
        string report = string.Empty;

        for (int i = 0; i < _lines.Count; i++)
        {
            string sku = _lines[i][0];
            string quantity = _lines[i][1];
            string unitPrice = _lines[i][2];
            decimal lineAmount = int.Parse(quantity) * decimal.Parse(unitPrice);
            report = report + "Позиція: " + sku + "; кількість: " + quantity +
                "; ціна: " + unitPrice + "; сума: " + lineAmount + "\n";
        }

        report = report + "Разом: " + CalculateTotal(false) + "\n";
        return report;
    }
}