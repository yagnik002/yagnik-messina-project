using Amazon.S3;
using Amazon.S3.Model;

using Rishvi.Modules.DatabaseForms.Models.DTOs.RemoveS3EditedImages;

namespace Rishvi.Modules.DatabaseForms.Services;

/// <summary>
/// Service for Database Forms (New)
/// </summary>
public partial class DatabaseFormService
{
    /// <summary>
    /// Remove S3 Edited Images, also update the IsBackgroundRemoveImageProcessed flag to false in StudioForm table
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public async Task<Result> RemoveS3EditedImagesAsync(RemoveS3EditedImagesRequest request)
    {
        // Validate the request
        var resultOfValidation = await _removeS3EditedImagesRequestValidator.ValidateResultAsync(request);
        
        if (!resultOfValidation.Success)
        {
            return resultOfValidation;
        }
        
        try
        {
            var studioFormDetails = _databaseFormRepository
                .AsNoTracking()
                .Include(i => i.StudioForm)
                .FirstOrDefault(w => w.UserId == request.UserId 
                    && w.StudioForm.StudioId == request.StudioId
                    && w.CreatedAt.Date == request.CreatedAt.Date);

            if (studioFormDetails?.StudioForm is null)
            {
                _logger.LogWarning("No database form found for UserId: {UserId}, StudioId: {StudioId} on Date: {Date}", 
                    request.UserId, request.StudioId, request.CreatedAt.Date);
                
                return new Result
                {
                    Success = false,
                    Message = "No database form found for the provided details."
                };
            }

            var studioDetails = _lookUpRepository
                .AsNoTracking()
                .FirstOrDefault(w => w.Id == studioFormDetails.StudioForm.StudioId);

            if (studioDetails is null)
            {
                _logger.LogWarning("No studio found with StudioId: {StudioId}", request.StudioId);
                
                return new Result
                {
                    Success = false,
                    Message = "No studio found for the provided StudioId."
                };
            }

            var studioName = studioDetails.BrandName;
            var folderName = studioName + "_" + studioFormDetails.CreatedAt.ToString("dd-MM-yyyy");
            var prefix = "EditedFiles/" + folderName;
            
            var keys = new List<string>();
            string continuationToken = null;
            do
            {
                var listRequest = new ListObjectsV2Request
                {
                    BucketName = _awsSettings.AwsBucketName,
                    Prefix = prefix,
                    ContinuationToken = continuationToken,
                    MaxKeys = 1000
                };

                var listResponse = await _s3Client.ListObjectsV2Async(listRequest);
                
                keys.AddRange(listResponse.S3Objects.Select(o => o.Key));

                continuationToken = listResponse.IsTruncated ? listResponse.NextContinuationToken : null;
            } while (!string.IsNullOrEmpty(continuationToken));

            if (keys.Count == 0)
            {
                _logger.LogInformation("No objects found in S3 for prefix {Prefix}", prefix);
                
                return new Result 
                { 
                    Success = false,
                    Message = "No files found to delete." 
                };
            }

            #region Remove EditedFiles from S3

            const int batchSize = 1000;
            for (int i = 0; i < keys.Count; i += batchSize)
            {
                var batch = keys.Skip(i).Take(batchSize).ToList();

                var deleteRequest = new DeleteObjectsRequest
                {
                    BucketName = _awsSettings.AwsBucketName,
                    Objects = batch.Select(k => new KeyVersion { Key = k }).ToList(),
                    Quiet = true
                };

                var deleteResponse = await _s3Client.DeleteObjectsAsync(deleteRequest);

                if (deleteResponse.DeleteErrors is { Count: > 0 })
                {
                    foreach (var err in deleteResponse.DeleteErrors)
                    {
                        _logger.LogWarning("Failed to delete key {Key}. Code: {Code}, Message: {Message}", 
                            err.Key, err.Code, err.Message);
                    }
                }
            }

            #endregion

            #region Mark IsBackgroundRemoveImageProcessed = false in StudioForm table

            var studioForms = _studioFormRepository
                .AsNoTracking()
                .Where(w => w.StudioId == request.StudioId && w.CreatedAt.Date == request.CreatedAt.Date)
                .ToList();
            
            foreach (var studioForm in studioForms)
            {
                studioForm.IsBackgroundRemoveImageProcessed = false;
                await _studioFormRepository.UpdateAsync(studioForm);
            }
            
            await _unitOfWork.CommitAsync();

            #endregion
            
            // Clear memory cache of get progress for edited images
            // TODO: Later on we will use redis cache and implement proper keys so we dont need to remember keys
            
            var cacheKey = $"PROGRESS_{request.UserId}_{request.StudioId}_{request.CreatedAt:yyyy-MM-dd}";
            _memoryCache.Remove(cacheKey);
            
            return new Result
            {
                Success = true,
                Message = "S3 edited images removed successfully, and assignment status has been reset."
            };
        }
        catch (AmazonS3Exception s3Ex)
        {
            _logger.LogError(s3Ex, "S3 error while deleting objects: {Message}", s3Ex.Message);
            return new Result
            {
                Success = false,
                Message = "S3 error occurred while deleting files."
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred in removing s3 edited images with Message: {Message}", ex.Message);
            return new Result
            {
                Success = false,
                Message = "An error occurred while removing s3 edited images."
            };
        }
    }
}
