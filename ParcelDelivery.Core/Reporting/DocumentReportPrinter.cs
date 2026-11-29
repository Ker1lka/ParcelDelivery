using System;
using System.IO;

namespace ParcelDelivery.Core.Reporting;

/// <summary>
/// Виводить сформований текст звіту у переданий текстовий потік.
/// </summary>
public sealed class DocumentReportPrinter
{
    private readonly TextWriter _output;

    /// <summary>
    /// Ініціалізує новий екземпляр <see cref="DocumentReportPrinter"/>.
    /// </summary>
    /// <param name="output">Потік виводу, куди записується звіт.</param>
    public DocumentReportPrinter(TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(output);
        _output = output;
    }

    /// <summary>
    /// Записує текст звіту у потік виводу.
    /// </summary>
    /// <param name="report">Текст звіту.</param>
    public void Print(string report)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(report);
        _output.Write(report);
    }
}