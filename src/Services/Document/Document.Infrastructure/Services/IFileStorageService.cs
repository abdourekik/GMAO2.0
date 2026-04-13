namespace Document.Infrastructure.Services;

public interface IFileStorageService
{
    Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType, string bucketName);
    Task<Stream> DownloadFileAsync(string fileName, string bucketName);
    Task<string> GetPresignedDownloadUrlAsync(string fileName, string bucketName, int expiryMinutes = 60);
    Task DeleteFileAsync(string fileName, string bucketName);
    Task<bool> FileExistsAsync(string fileName, string bucketName);
    Task<long> GetFileSizeAsync(string fileName, string bucketName);
}
