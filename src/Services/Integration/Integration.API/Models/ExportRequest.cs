using Integration.Domain.Enums;

namespace Integration.API.Models;

public class ExportRequest
{
    public ExportFormat Format { get; set; } = ExportFormat.CSV;

    /// <summary>Specific columns to include. Leave null for default columns.</summary>
    public List<string>? Columns { get; set; }

    public DateTime? From { get; set; }
    public DateTime? To { get; set; }

    /// <summary>
    /// The rows to export. Each row is a dictionary of column → value.
    /// The client fetches data from the relevant service and passes it here for formatting.
    /// </summary>
    public List<Dictionary<string, string>> Data { get; set; } = new();
}
