namespace DocANAI.Api.Infrastructure.Storage;

public interface IMinioService
{
    Task<string> UploadFileAsync(IFormFile file, string? objectName = null);
    Task<DownloadedFile> DownloadFileAsync(string objectName);
    Task<bool> DeleteFileAsync(string objectName);
    Task<string> GetPresignedUrlAsync(string objectName, int expiryMinutes = 5);
}