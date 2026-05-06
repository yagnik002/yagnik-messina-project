using System.ComponentModel.DataAnnotations;

namespace Rishvi.Modules.Core.Settings;

/// <summary>
/// Represents the AWS configuration details.
/// </summary>
public class AwsSettings
{
    // Section
    public const string Key = "AWS";

    // BucketName
    public const string AwsBucketNameKey = "AWS/AwsBucketName";
    
    [Required]
    public string AwsBucketName { get; set; }
    
    // AccessKey
    public const string AwsAccessKeyKey = "AWS/AwsAccessKey";
    
    [Required]
    public string AwsAccessKey { get; set; }
    
    // SecretKey
    public const string AwsSecretKeyKey = "AWS/AwsSecretKey";
    
    [Required]
    public string AwsSecretKey { get; set; }
    
    // BucketUrl
    public const string AwsS3BucketUrlKey = "AWS/AWSS3BuckerURL";
    
    [Required]
    public string AwsS3BucketUrl { get; set; }

    // CloudFrontImageUrl
    public const string CloudfrontImageUrlKey = "AWS/CloudfrontImageUrl";
    
    [Required]
    public string CloudfrontImageUrl { get; set; }
    
    // SqsUrl
    public const string AwsSqsUrlKey = "AWS/AwsSQSUrl";
    
    [Required]
    public string AwsSqsUrl { get; set; }
    
    // ImaginaryGenerationSQSUrl
    public const string ImaginaryGenerationSqsUrlKey = "AWS/ImaginaryGenerationSQSUrl";
    
    [Required]
    public string ImaginaryGenerationSqsUrl { get; set;}
}
