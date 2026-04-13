using System.Text;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Integration.API.Models;
using Integration.Domain.Enums;

namespace Integration.API.Controllers;

[ApiController]
[Route("api/export")]
[Authorize(Roles = "Admin,Manager")]
public class ExportController : ControllerBase
{
    private readonly ILogger<ExportController> _logger;

    private static readonly string[] EquipmentColumns =
        { "Id", "Name", "SerialNumber", "Category", "Location", "Status", "LastMaintenance", "NextMaintenance" };

    private static readonly string[] WorkOrderColumns =
        { "Id", "Title", "Priority", "Status", "AssignedTo", "EquipmentId", "CreatedAt", "DueDate", "CompletedAt" };

    private static readonly string[] InventoryColumns =
        { "Id", "Name", "SKU", "Category", "Quantity", "MinQuantity", "Location", "UnitCost", "LastRestocked" };

    public ExportController(ILogger<ExportController> logger)
    {
        _logger = logger;
    }

    // POST /api/export/equipment
    [HttpPost("equipment")]
    public IActionResult ExportEquipment([FromBody] ExportRequest request) =>
        GenerateExport(request, "Equipment", EquipmentColumns);

    // POST /api/export/workorders
    [HttpPost("workorders")]
    public IActionResult ExportWorkOrders([FromBody] ExportRequest request) =>
        GenerateExport(request, "WorkOrders", WorkOrderColumns);

    // POST /api/export/inventory
    [HttpPost("inventory")]
    public IActionResult ExportInventory([FromBody] ExportRequest request) =>
        GenerateExport(request, "Inventory", InventoryColumns);

    // GET /api/export/health
    [AllowAnonymous]
    [HttpGet("health")]
    public IActionResult Health() =>
        Ok(new { status = "healthy", service = "IntegrationService-Export", timestamp = DateTime.UtcNow });

    // ─── Core export logic ────────────────────────────────────────────────────

    private IActionResult GenerateExport(ExportRequest request, string entityName, string[] defaultColumns)
    {
        var columns = (request.Columns is { Count: > 0 } ? request.Columns.ToArray() : defaultColumns);
        var data = request.Data;
        var timestamp = DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");

        _logger.LogInformation("Exporting {Count} {Entity} records as {Format}",
            data.Count, entityName, request.Format);

        return request.Format == ExportFormat.Excel
            ? GenerateExcel(data, columns, entityName, timestamp)
            : GenerateCsv(data, columns, entityName, timestamp);
    }

    private FileResult GenerateCsv(
        List<Dictionary<string, string>> data, string[] columns,
        string entityName, string timestamp)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", columns.Select(EscapeCsv)));

        foreach (var row in data)
        {
            var values = columns.Select(col =>
                EscapeCsv(row.TryGetValue(col, out var v) ? v : string.Empty));
            sb.AppendLine(string.Join(",", values));
        }

        return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv",
            $"{entityName}-{timestamp}.csv");
    }

    private FileResult GenerateExcel(
        List<Dictionary<string, string>> data, string[] columns,
        string entityName, string timestamp)
    {
        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add(entityName);

        // Header row
        for (var col = 0; col < columns.Length; col++)
        {
            var cell = ws.Cell(1, col + 1);
            cell.Value = columns[col];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
            cell.Style.Font.FontColor = XLColor.FromHtml("#FFFFFF");
        }

        // Data rows
        for (var row = 0; row < data.Count; row++)
            for (var col = 0; col < columns.Length; col++)
                ws.Cell(row + 2, col + 1).Value =
                    data[row].TryGetValue(columns[col], out var v) ? v : string.Empty;

        ws.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return File(stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"{entityName}-{timestamp}.xlsx");
    }

    private static string EscapeCsv(string? value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        return value.Contains(',') || value.Contains('"') || value.Contains('\n')
            ? $"\"{value.Replace("\"", "\"\"")}\""
            : value;
    }
}
