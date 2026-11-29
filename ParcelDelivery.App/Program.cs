using System.Text;
using ParcelDelivery.Domain;

Console.OutputEncoding = Encoding.UTF8;

var doc = new parcelDoc("PCL-1001", "Іваненко");
doc.Add("BOX-1", 3, 250m);
doc.Add("BOX-2", 12, 90m);

Console.WriteLine(doc.ProcessData(false));
Console.WriteLine(doc.ProcessData(true));
Console.WriteLine(doc.Ck());
Console.WriteLine(doc.Chg(1));
Console.Write(doc.Rep());