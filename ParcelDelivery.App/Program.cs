using System.Globalization;
using ParcelDelivery.Core.Domain;

Delivery delivery = new()
{
    Id = 1,
    CustomerId = 10,
    CreatedAt = DateTimeOffset.Now,
};

delivery.AddLine(new DeliveryLine
{
    Code = "PCL-001",
    Quantity = 2,
    UnitPrice = 149.50m,
});

delivery.AddLine(new DeliveryLine
{
    Code = "PCL-002",
    Quantity = 1,
    UnitPrice = 89.90m,
});

string total = delivery.Total().ToString("F2", CultureInfo.InvariantCulture);

Console.WriteLine($"Доставка #{delivery.Id}");
Console.WriteLine($"Стан: {delivery.Status}");
Console.WriteLine($"Позицій: {delivery.Lines.Count}");
Console.WriteLine($"Сума: {total}");
