using System.Text;
using ParcelDelivery.Domain;

Console.OutputEncoding = Encoding.UTF8;

var doc = new ParcelDocument("PCL-1001", "Іваненко");
doc.AddLine("BOX-1", 3, 250m);
doc.AddLine("BOX-2", 12, 90m);

Console.WriteLine(doc.CalculateTotal(false));
Console.WriteLine(doc.CalculateTotal(true));
Console.WriteLine(doc.IsValid());
Console.WriteLine(doc.TryChangeStatus(1));
Console.Write(doc.BuildReport());

TotalRequest request = BuildRequestFromInput();
TotalResult result = DocumentTotalCalculator.Calculate(request);
string report = DocumentReport.TextOf(request, result);
new DocumentReportPrinter(Console.Out).Print(report);
