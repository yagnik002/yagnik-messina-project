namespace Rishvi.Modules.Core.Services;

public interface IAwsS3Service
{
    Task UploadJsonAsync<T>(string key, T data);
    Task UploadTextAsync(string key, string textContent);
    Task DeleteFileAsync(string key);
}
