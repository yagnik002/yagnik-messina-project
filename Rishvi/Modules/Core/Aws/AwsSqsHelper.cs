using System.Collections.Generic;
using Amazon;

namespace Rishvi.Modules.Core.Aws;

/// <summary>
/// AWS SQS Helper
/// </summary>
public class AwsSqsHelper
{
    /// <summary>
    /// Send Message Async
    /// </summary>
    /// <param name="requestBody"></param>
    /// <param name="awsSettings"></param>
    /// <param name="sqsUrl"></param>
    /// <returns></returns>
    public async Task<bool> SendMessageAsync(string requestBody, AwsSettings awsSettings, string sqsUrl)
    {
        try
        {
            // Specify the AWS region
            var region = RegionEndpoint.EUWest2; // Replace with your desired region

            // Create an SQS client
            var sqsClient = new AmazonSQSClient(awsSettings.AwsAccessKey, awsSettings.AwsSecretKey, region);

            // Create the request message
            var request = new SendMessageRequest
            {
                QueueUrl = sqsUrl,
                MessageBody = requestBody
            };

            // Send the message to the queue
            var response = await sqsClient.SendMessageAsync(request);

            return response.HttpStatusCode == System.Net.HttpStatusCode.OK;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    /// <summary>
    /// Receive Message Async
    /// </summary>
    /// <param name="awsSettings"></param>
    /// <param name="sqsUrl"></param>
    /// <param name="noOfMessage"></param>
    /// <param name="waitTimeInSecond"></param>
    /// <returns></returns>
    public async Task<List<Message>> ReceiveMessageAsync(AwsSettings awsSettings, string sqsUrl, int noOfMessage, int waitTimeInSecond)
    {
        var region = RegionEndpoint.EUWest2; // Replace with your desired region
        var sqsClient = new AmazonSQSClient(awsSettings.AwsAccessKey, awsSettings.AwsSecretKey, region);

        //Create New instance  
        var request = new ReceiveMessageRequest
        {
            QueueUrl = sqsUrl,
            MaxNumberOfMessages = noOfMessage,
            WaitTimeSeconds = waitTimeInSecond
        };

        //CheckIs there any new message available to process  
        var result = await sqsClient.ReceiveMessageAsync(request);

        return result.Messages.Count > 0 ? result.Messages : new List<Message>();
    }

    /// <summary>
    /// Delete Message Async
    /// </summary>
    /// <param name="messageReceiptHandle"></param>
    /// <param name="sqsUrl"></param>
    /// <param name="awsSettings"></param>
    /// <returns></returns>
    public async Task<bool> DeleteMessageAsync(string messageReceiptHandle, string sqsUrl, AwsSettings awsSettings)
    {
        var region = RegionEndpoint.EUWest2; // Replace with your desired region
        var sqsClient = new AmazonSQSClient(awsSettings.AwsAccessKey, awsSettings.AwsSecretKey, region);

        //Deletes the specified message from the specified queue  
        var deleteResult = await sqsClient.DeleteMessageAsync(sqsUrl, messageReceiptHandle);
        return deleteResult.HttpStatusCode == System.Net.HttpStatusCode.OK;
    }
}
