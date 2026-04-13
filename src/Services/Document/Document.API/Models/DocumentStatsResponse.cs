namespace Document.API.Models;

public class DocumentStatsResponse
{
    public int TotalDocuments { get; set; }
    public long TotalSizeBytes { get; set; }
    public string TotalSizeFormatted { get; set; } = string.Empty;
    public int UploadedToday { get; set; }
    public int TotalDownloads { get; set; }
    public Dictionary<string, int> CountByCategory { get; set; } = new();
    public Dictionary<string, long> SizeByCategory { get; set; } = new();
}
