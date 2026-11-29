namespace ParcelDelivery.Domain;

/// <summary>
/// Представляє документ приймання та доставки відправлення.
/// </summary>
public class ParcelDocument
{
    private const int StatusNew = 0;
    private const int StatusPaid = 1;
    private const int StatusShipped = 2;
    private const int StatusCancelled = 3;
    private const int MinCustomerNameLength = 3;
    private const int MaxLineCount = 100;
    private const int BulkLineCount = 10;
    private const int AmountDecimals = 2;
    private const decimal RegularDiscountThreshold = 1000m;
    private const decimal RegularDiscountRate = 0.10m;
    private const decimal LargeOrderThreshold = 5000m;
    private const decimal LargeOrderDiscountRate = 0.15m;
    private const decimal BulkDiscountAmount = 100m;
    private const decimal VatRate = 0.2m;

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
    public int Status { get; private set; } = StatusNew;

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
    public static ParcelDocument? FindById(
        List<ParcelDocument> documents,
        string documentId)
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

        if (isRegularCustomer && total > RegularDiscountThreshold)
        {
            total *= 1m - RegularDiscountRate;
        }
        else if (total > LargeOrderThreshold)
        {
            total *= 1m - LargeOrderDiscountRate;
        }

        if (lineCount > BulkLineCount)
        {
            total -= BulkDiscountAmount;
        }

        if (total < 0)
        {
            total = 0;
        }

        // ПДВ нараховується на суму вже після всіх знижок.
        total += total * VatRate;
        return Math.Round(total, AmountDecimals);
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
        if (Status == StatusNew && newStatus == StatusPaid)
        {
            Status = StatusPaid;
            return true;
        }

        if (Status == StatusPaid && newStatus == StatusShipped)
        {
            Status = StatusShipped;
            return true;
        }

        if (Status == StatusNew && newStatus == StatusCancelled)
        {
            Status = StatusCancelled;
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
            && CustomerName is not null
            && CustomerName.Length >= MinCustomerNameLength
            && _lines.Count > 0
            && _lines.Count < MaxLineCount
            && Status >= StatusNew
            && Status <= StatusCancelled)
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
