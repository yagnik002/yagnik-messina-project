namespace Rishvi.Modules.Core.Constants;

public static class HangfireJobConstants
{
    public const string SHOPIFY_PRODUCT_TAGGING_JOB_CODE = "ShopifyProductTagging";
    public const string SHOPIFY_PRODUCT_TAGGING_NAME = "Shopify Product Tagging";

    public const string SHOPIFY_PRODUCT_REPORT_JOB_CODE = "ShopifyProductReport";
    public const string SHOPIFY_PRODUCT_REPORT_NAME = "Shopify Product Report";

    public const string IMPORT_SKU_TO_LINNWORK_JOB_CODE = "ImportSKUtoLinnwork";
    public const string IMPORT_SKU_TO_LINNWORK_JOB_NAME = "Import Scheduled SKUs";
 
    public const string HELLO_WORLD_JOB_CODE = "HelloWorld";
    public const string HELLO_WORLD_JOB_NAME = "Hello World";
    
    public const string FETCH_SKU_BINRACK_JOB_CODE = "FetchSkuBinRack";
    public const string FETCH_SKU_BINRACK_JOB_NAME = "Fetch SKU BinRack";
    
    public const string FETCH_SKU_READY_TO_LIST_JOB_CODE = "FetchSkuReadyToList";
    public const string FETCH_SKU_READY_TO_LIST_JOB_NAME = "Fetch SKU Ready To List";
    
    public const string IMPORT_SKU_TO_LINNWORK_JOB_INTERVAL_IN_HOURS_KEY = "IMPORTSKUTOLINNWORKS_RECURRING_JOB_INTERVAL_IN_HOURS";
    public const int IMPORT_SKU_TO_LINNWORK_JOB_INTERVAL_IN_HOURS_DEFAULT_VALUE = 8;
    
    public const string IMPORT_SKU_TO_LINNWORK_LAST_X_DAYS_TO_FETCH_KEY = "IMPORTSKUTOLINNWORKS_RECURRING_JOB_LAST_DAYS_TO_FETCH";
    
    public const string FETCH_SKU_BINRACK_JOB_INTERVAL_IN_HOURS_KEY = "FETCH_SKU_BINRACK_RECURRING_JOB_INTERVAL_IN_HOURS";
    public const int FETCH_SKU_BINRACK_JOB_INTERVAL_IN_HOURS_DEFAULT_VALUE = 8;
    
    public const string FETCH_SKU_BINRACK_RECURRING_JOB_LAST_X_DAYS_TO_FETCH = "FETCH_SKU_BINRACK_RECURRING_JOB_LAST_DAYS_TO_FETCH";

    public const string FETCH_SKU_READY_TO_LIST_JOB_INTERVAL_IN_HOURS_KEY = "FETCH_SKU_READY_TO_LIST_RECURRING_JOB_INTERVAL_IN_HOURS";
    public const int FETCH_SKU_READY_TO_LIST_JOB_INTERVAL_IN_HOURS_DEFAULT_VALUE = 8;
    
    public const string FETCH_SKU_READY_TO_LIST_RECURRING_JOB_LAST_X_DAYS_TO_FETCH = "FETCH_SKU_READY_TO_LIST_RECURRING_JOB_LAST_DAYS_TO_FETCH";

    public const string HELLO_WORLD_JOB_INTERVAL_IN_HOURS_KEY = "HELLOWORLD_RECURRING_JOB_INTERVAL_IN_HOURS";
    public const int HELLO_WORLD_JOB_INTERVAL_IN_HOURS_DEFAULT_VALUE = 8;
    
    public const string START_IMAGE_ENHANCEMENT_JOB_CODE = "StartImageEnhancementJob";
    public const string START_IMAGE_ENHANCEMENT_JOB_NAME = "Start Image Enhancement Job";

    // GeneralSetting keys
    public const string START_IMAGE_ENHANCEMENT_JOB_INTERVAL_IN_HOURS_KEY = "START_IMAGE_ENHANCEMENT_JOB_INTERVAL_IN_HOURS"; // CRON string, e.g. "*/30 * * * *"
    public const int START_IMAGE_ENHANCEMENT_MIN_PERCENT_INTERVAL_IN_HOURS_DEFAULT_VALUE = 8;   // e.g. "97"
}
