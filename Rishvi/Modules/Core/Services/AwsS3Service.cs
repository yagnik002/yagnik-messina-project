using Amazon.S3;
using Amazon.S3.Model;

namespace Rishvi.Modules.Core.Services;

public class AwsS3Service : IAwsS3Service
{
    private readonly AwsSettings _awsSettings;
    private readonly IAmazonS3 _s3Client;

    public AwsS3Service(IOptions<AwsSettings> options)
    {
        _awsSettings = options.Value;
        
        var config = new AmazonS3Config
        {
            RegionEndpoint = Amazon.RegionEndpoint.EUWest2,
        };

        _s3Client = new AmazonS3Client(
            _awsSettings.AwsAccessKey,
            _awsSettings.AwsSecretKey,
            config);
    }

    public async Task UploadJsonAsync<T>(string key, T data)
    {
        string content;

        if (data is string stringData)
        {
            try
            {
                var parsedJson = JToken.Parse(stringData);
                content = JsonConvert.SerializeObject(parsedJson, Formatting.Indented);
            }
            catch (JsonReaderException)
            {
                content = JsonConvert.SerializeObject(stringData);
            }
        }
        else
        {
            content = JsonConvert.SerializeObject(data, Formatting.Indented);
        }

        var request = new PutObjectRequest
        {
            BucketName = _awsSettings.AwsBucketName,
            Key = key,
            ContentBody = content,
            ContentType = "application/json"
        };

        await _s3Client.PutObjectAsync(request);
    }
    
    public async Task UploadTextAsync(string key, string textContent)
    {
        var request = new PutObjectRequest
        {
            BucketName = _awsSettings.AwsBucketName,
            Key = key,
            ContentBody = textContent,
            ContentType = "text/plain"
        };

        await _s3Client.PutObjectAsync(request);
    }

    public async Task DeleteFileAsync(string key)
    {
        var request = new DeleteObjectRequest
        {
            BucketName = _awsSettings.AwsBucketName,
            Key = key
        };

        await _s3Client.DeleteObjectAsync(request);
    }
}
