using System;
using System.Collections.Generic;
using System.Linq;

namespace ParcelDelivery.Domain
{
// клас
public class ParcelDocument
{
private readonly List<string[]> _lines = new List<string[]>();
// public string prim;
// конструктор
public ParcelDocument(string id, string customerName)
{
Id = id;
CustomerName = customerName;
CreatedAt = DateTime.Now;
}
// ставимо id
// ставимо cl
// ставимо дату
public string Id { get; private set; }
public string CustomerName { get; private set; }
public int Status { get; private set; } = 0; // 0-новий, 1-оплач, 2-відпр, 3-скасов
public DateTime CreatedAt { get; private set; }
// метод додавання
public void AddLine(string sku, int quantity, decimal unitPrice)
{
string[] row = new string[3];
row[0] = sku; row[1] = quantity.ToString(); row[2] = unitPrice.ToString();
_lines.Add(row);
}
// додаємо t у ln
// ProcessData
public decimal CalculateTotal(bool isRegularCustomer)
{
decimal total = 0; int lineCount = 0;
for (int i = 0; i < _lines.Count; i++)
{
int itemQuantity = int.Parse(_lines[i][1]);
decimal itemUnitPrice = decimal.Parse(_lines[i][2]);
total = total + itemQuantity * itemUnitPrice;
lineCount = lineCount + 1;
}
// додаємо до суми
// збільшуємо kolvo на одиницю
// if (sum1 > 500) { sum1 = sum1 - 50; } // стара знижка
if (isRegularCustomer == true && total > 1000) { total = total * 0.9m; } else if (total > 5000) { total = total * 0.85m; } else { total = total; }
if (lineCount > 10) { total = total - 100; }
if (total < 0) { total = 0; }
total = total + total * 0.2m;
return Math.Round(total, 2);
}
// повертаємо sum1
// міняємо статус
public bool TryChangeStatus(int newStatus)
{
if (Status == 0 && newStatus == 1) { Status = 1; return true; }
if (Status == 1 && newStatus == 2) { Status = 2; return true; }
if (Status == 0 && newStatus == 3) { Status = 3; return true; }
return false; // не можна
}
// перевірка
public bool IsValid()
{
if (Id != null && Id != "" && CustomerName != null && CustomerName.Length > 2 && _lines.Count > 0 && _lines.Count < 100 && Status >= 0 && Status <= 3)
return true;
else
return false;
}
// звіт
public string BuildReport()
{
string report = "";
for (int i = 0; i < _lines.Count; i++)
{
report = report + "Позиція: " + _lines[i][0] + "; кількість: " + _lines[i][1] + "; ціна: " + _lines[i][2] + "; сума: " + (int.Parse(_lines[i][1]) * decimal.Parse(_lines[i][2])) + "\n";
}
report = report + "Разом: " + CalculateTotal(false) + "\n";
return report;
}
// повертаємо s
// пошук
public static ParcelDocument FindById(List<ParcelDocument> documents, string documentId)
{
for (int i = 0; i < documents.Count; i++)
{
if (documents[i].Id == documentId) { return documents[i]; }
}
return null;
}
}
}