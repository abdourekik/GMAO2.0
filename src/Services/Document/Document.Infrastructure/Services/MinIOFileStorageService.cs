using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Minio;
using Minio.DataModel.Args;

namespace Document.Infrastructure.Services;

public class MinIOFileStorageService : IFileStorageService
{
    private readonly IMinioClient _minioClient;
    private readonly ILogger<MinIOFileStorageService> _logger;

    public MinIOFileStorageService(IConfiguration configuration, ILogger<MinIOFileStorageService> logger)
    {
        _logger = logger;
        
        var endpoint = configuration["MinIO:Endpoint"] ?? "localhost:9000";
        var accessKey = configuration["MinIO:AccessKey"] ?? "minioadmin";
        var secretKey = configuration["MinIO:SecretKey"] ?? "minioadmin";
        var useSSL = bool.Parse(configuration["MinIO:UseSSL"] ?? "false");

        _minioClient = new MinioClient()
            .WithEndpoint(endpoint)
            .WithCredentials(accessKey, secretKey)
            .WithSSL(useSSL)
            .Build();

        _logger.LogInformation("[Document] MinIO client initialized: {Endpoint}", endpoint);
    }

    public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType, string bucketName)
    {
        try
        {
            // Ensure bucket exists
            var bucketExistsArgs = new BucketExistsArgs().WithBucket(bucketName);
            bool found = await _minioClient.BucketExistsAsync(bucketExistsArgs);
            
            if (!found)
            {
                var makeBucketArgs = new MakeBucketArgs().WithBucket(bucketName);
                await _minioClient.MakeBucketAsync(makeBucketArgs);
                _logger.LogInformation("[Document] Created bucket: {BucketName}", bucketName);
            }

            // Upload file
            var putObjectArgs = new PutObjectArgs()
                .WithBucket(bucketName)
                .WithObject(fileName)
                .WithStreamData(fileStream)
                .WithObjectSize(fileStream.Length)
                .WithContentType(contentType);

            await _minioClient.PutObjectAsync(putObjectArgs);
            
            _logger.LogInformation("[Document] File uploaded: {FileName} to bucket {BucketName}", fileName, bucketName);
            
            return fileName;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[Document] Failed to upload file: {FileName}", fileName);
            throw;
        }
    }

    public async Task<Stream> DownloadFileAsync(string fileName, string bucketName)
    {
        try
        {
            var memoryStream = new MemoryStream();
            
            var getObjectArgs = new GetObjectArgs()
                .WithBucket(bucketName)
                .WithObject(fileName)
                .WithCallbackStream(stream => stream.CopyTo(memoryStream));

            await _minioClient.GetObjectAsync(getObjectArgs);
            
            memoryStream.Position = 0;
            _logger.LogInformation("[Document] File downloaded: {FileName}", fileName);
            
            return memoryStream;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[Document] Failed to download file: {FileName}", fileName);
            throw;
        }
    }

    public async Task<string> GetPresignedDownloadUrlAsync(string fileName, string bucketName, int expiryMinutes = 60)
    {
        try
        {
            var args = new PresignedGetObjectArgs()
                .WithBucket(bucketName)
                .WithObject(fileName)
                .WithExpiry(expiryMinutes * 60);

            var url = await _minioClient.PresignedGetObjectAsync(args);
            
            _logger.LogInformation("[Document] Generated presigned URL for: {FileName}", fileName);
            
            return url;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[Document] Failed to generate presigned URL: {FileName}", fileName);
            throw;
        }
    }

    public async Task DeleteFileAsync(string fileName, string bucketName)
    {
        try
        {
            var removeObjectArgs = new RemoveObjectArgs()
                .WithBucket(bucketName)
                .WithObject(fileName);

            await _minioClient.RemoveObjectAsync(removeObjectArgs);
            
            _logger.LogInformation("[Document] File deleted: {FileName}", fileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[Document] Failed to delete file: {FileName}", fileName);
            throw;
        }
    }

    public async Task<bool> FileExistsAsync(string fileName, string bucketName)
    {
        try
        {
            var statObjectArgs = new StatObjectArgs()
                .WithBucket(bucketName)
                .WithObject(fileName);

            await _minioClient.StatObjectAsync(statObjectArgs);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<long> GetFileSizeAsync(string fileName, string bucketName)
    {
        try
        {
            var statObjectArgs = new StatObjectArgs()
                .WithBucket(bucketName)
                .WithObject(fileName);

            var stat = await _minioClient.StatObjectAsync(statObjectArgs);
            return stat.Size;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[Document] Failed to get file size: {FileName}", fileName);
            throw;
        }
    }
}
