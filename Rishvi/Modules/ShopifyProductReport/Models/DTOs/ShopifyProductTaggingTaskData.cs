namespace Rishvi.Modules.ShopifyProductReport.Models.DTOs;

public class ShopifyProductBaseData
{
    public ShopifyConfig ShopifyConfig { get; set; }

    public bool ShouldUpdateData { get; set; }

    public S3Config S3Config { get; set; }
}

public class ShopifyProductReportTaskData : ShopifyProductBaseData
{
    public DateTime CreatedAfterForMissingImage { get; set; }

    public DateTime OutOfStockStartDate { get; set; }

    public DateTime OutOfStockEndEndDate { get; set; }

    public DateTime DuplicateSkuCheckStartDate { get; set; }

    public DateTime DuplicateSkuCheckEndDate { get; set; }
}

public class ShopifyProductTaggingTaskData : ShopifyProductBaseData
{
    public List<ShopifyProductTaggingRule> ShopifyTaggingRules { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }
}

public class ShopifyConfig
{
    public string StoreUrl { get; set; }
    public string AccessToken { get; set; }
}

public class S3Config
{
    public string AwsBucketName { get; set; }
    public string AwsAccessKey { get; set; }
    public string AwsSecretKey { get; set; }
}
