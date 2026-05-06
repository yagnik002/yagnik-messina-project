using Microsoft.Data.SqlClient;

using Rishvi.Modules.Core.Aws;
using Rishvi.Modules.DatabaseForms.Services;
using Rishvi.Modules.ErrorLogs.Models;
using Rishvi.Modules.ErrorLogs.Services;

namespace Rishvi.BackgroundHostedServices;

/// <summary>
/// Service that listens for messages from an AWS SQS queue and processes them to create imaginary additions.
/// </summary>
public class ImaginaryAdditionListenerService : BackgroundService
{
    private readonly AwsSettings _awsSettings;
    private readonly RemoveBackgroundSettings _removeBackgroundSettings;
    private readonly ConnectionStringSettings _connectionStringSettings;

    private readonly ILogger<ImaginaryAdditionListenerService> _logger;

    private readonly IErrorLogService _errorLogService;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IDatabaseFormService _databaseFormService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ImaginaryAdditionListenerService"/> class.
    /// </summary>
    /// <param name="errorLogService">The error log service.</param>
    /// <param name="httpClientFactory">The HTTP client factory.</param>
    /// <param name="logger"></param>
    /// <param name="awsSettings">The AWS configuration options.</param>
    /// <param name="removeBackgroundSettings">The remove background configuration options.</param>
    /// <param name="connectionStringSettings">The connection strings options.</param>
    /// <param name="databaseFormService">The connection strings options.</param>
    public ImaginaryAdditionListenerService(
        IErrorLogService errorLogService,
        IHttpClientFactory httpClientFactory,
        ILogger<ImaginaryAdditionListenerService> logger,
        IOptions<AwsSettings> awsSettings,
        IOptions<RemoveBackgroundSettings> removeBackgroundSettings,
        IOptions<ConnectionStringSettings> connectionStringSettings,
        IDatabaseFormService databaseFormService
)
    {
        _errorLogService = errorLogService;
        _httpClientFactory = httpClientFactory;

        _logger = logger;

        _awsSettings = awsSettings.Value;
        _removeBackgroundSettings = removeBackgroundSettings.Value;
        _connectionStringSettings = connectionStringSettings.Value;
        _databaseFormService = databaseFormService;
    }

    /// <summary>
    /// Executes the background service.
    /// </summary>
    /// <param name="stoppingToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await ProcessRecords(stoppingToken);
    }

    /// <summary>
    /// Processes the records from the AWS SQS queue.
    /// </summary>
    /// <param name="stoppingToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    private async Task ProcessRecords(CancellationToken stoppingToken)
    {
        _logger.LogInformation("ImaginaryAdditionListenerService: Service is starting.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                List<Message> messages = await new AwsSqsHelper()
                    .ReceiveMessageAsync(
                        _awsSettings,
                        _awsSettings.ImaginaryGenerationSqsUrl,
                        1,
                        2);

                if (messages.Count != 0)
                {
                    _logger.LogInformation(
                        "ImaginaryAdditionListenerService: Processing {MessagesCount} messages.",
                        messages.Count);

                    foreach (var item in messages)
                    {
                        JObject requestObject = JObject.Parse(item.Body);

                        JObject responseJsonObject = await
                            CreateImageryAdditionAPI(requestObject["imageUrl"].ToString());

                        if (responseJsonObject != null && responseJsonObject["image1"] != null)
                        {
                            _logger.LogInformation(
                                "ImaginaryAdditionListenerService: Imaginary addition created with response: {Response}",
                                responseJsonObject);

                            using (SqlConnection conn = new(_connectionStringSettings.Connection))
                            {
                                string query = "dbo.SaveImaginaryAddition";

                                SqlCommand cmd1 = new(query, conn)
                                {
                                    CommandType = CommandType.StoredProcedure
                                };

                                cmd1.Parameters.AddWithValue("@Image1", "/" + Convert.ToString(responseJsonObject["image1"]));
                                cmd1.Parameters.AddWithValue("@ImageName1", Path.GetFileName(Convert.ToString(responseJsonObject["image1"])));
                                cmd1.Parameters.AddWithValue("@Image2", "/" + Convert.ToString(responseJsonObject["image2"]));
                                cmd1.Parameters.AddWithValue("@ImageName2", Path.GetFileName(Convert.ToString(responseJsonObject["image2"])));
                                cmd1.Parameters.AddWithValue("@DatabaseFormId", requestObject["databaseFormId"]?.ToString());
                                cmd1.Parameters.AddWithValue("@CreatedById", requestObject["createdBy"]?.ToString());

                                conn.Open();
                                cmd1.ExecuteNonQuery();
                                conn.Close();
                            }

                            _logger.LogInformation(
                                "ImaginaryAdditionListenerService: Imaginary addition saved to the database.");

                            await new AwsSqsHelper()
                                .DeleteMessageAsync(
                                    item.ReceiptHandle,
                                     _awsSettings.ImaginaryGenerationSqsUrl,
                                     _awsSettings);

                            _logger.LogInformation(
                                "ImaginaryAdditionListenerService: Message: {MessageId} deleted from the queue.",
                                item.ReceiptHandle);

                            await this._databaseFormService.ProcessAnnotatedImage(Guid.Parse(requestObject["databaseFormId"].ToString()));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "ImaginaryAdditionListenerService: An error occurred: {Message}.",
                    ex.Message);

                ErrorLog obj = new()
                {
                    Name = "ImaginaryAdditionListenerService",
                    Description = ex.Message
                };

                _errorLogService.CreateBySP(obj);
            }

            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }


    /// <summary>
    /// Creates an imagery addition using the Imagery Addition API.
    /// </summary>
    /// <param name="imageUrl">The URL of the image to process.</param>
    /// <returns>A task that represents the asynchronous operation, containing the response JSON object.</returns>
    private async Task<JObject> CreateImageryAdditionAPI(string imageUrl)
    {
        _logger.LogInformation(
            "ImaginaryAdditionListenerService: Processing image {ImageUrl}.",
            imageUrl);

        try
        {
            var httpClient = _httpClientFactory
                .CreateClient("ImageryAdditionHttpClient");

            var cutImageObj = new
            {
                url = _awsSettings.CloudfrontImageUrl + imageUrl,
                width = _removeBackgroundSettings.Width,
                height = _removeBackgroundSettings.Height,
                bucketName = _awsSettings.AwsBucketName,
                extension = Path.GetExtension(imageUrl).Replace(".", ""),
                maxsize = _removeBackgroundSettings.Maxsize
            };

            var cropObj = JsonConvert.SerializeObject(cutImageObj);
            var requestContent = new StringContent(cropObj, Encoding.UTF8, "application/json");

            var response = await httpClient
                .PostAsync(_removeBackgroundSettings.ImageryAdditionEndpoint, requestContent);

            var responseJson = await response.Content.ReadAsStringAsync();
            var responseJsonObject = JsonConvert.DeserializeObject<JObject>(responseJson);

            return responseJsonObject;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "ImaginaryAdditionListenerService: An error occurred while processing image {ImageUrl}.",
                imageUrl);

            ErrorLog obj = new()
            {
                Name = $"ImaginaryAdditionListenerService-{imageUrl}",
                Description = $"Error:{ex.Message}"
            };

            _errorLogService.CreateBySP(obj);

            return null;
        }
    }
}
