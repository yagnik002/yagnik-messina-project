IF OBJECT_ID('GetReviewerAccuracy', 'P') IS NOT NULL
    DROP PROCEDURE dbo.GetReviewerAccuracy
GO

CREATE PROCEDURE dbo.GetReviewerAccuracy 
	@StartDate AS DATETIME, 
	@EndDate AS DATETIME,
    @UserIds AS NVARCHAR(2000)
AS
BEGIN
	SELECT AU.[Name], (T.Images + T.Brand + T.Size + T.Gender + T.[Types] +T.Models + T.FabricType + T.Other) AS ReviewingErrors, 
	 ((T.Images + T.Brand + T.Size + T.Gender + T.[Types] +T.Models + T.FabricType + T.Other) * 1.0/T.TotalReviewed)* 100 AS Accuracy, T.*
	FROM 
	(
		SELECT ReviewById, COUNT(1) AS TotalReviewed, COUNT(CASE WHEN ImageReviewError=1 THEN 1 ELSE NULL END) AS Images, COUNT(CASE WHEN BrandReviewError=1 THEN 1 ELSE NULL END) AS Brand,
			COUNT(CASE WHEN SizeReviewError=1 THEN 1 ELSE NULL END) AS Size,COUNT(CASE WHEN GenderReviewError=1 THEN 1 ELSE NULL END) AS Gender,COUNT(CASE WHEN TypeReviewError=1 THEN 1 ELSE NULL END) AS [Types],
			COUNT(CASE WHEN ModelReviewError=1 THEN 1 ELSE NULL END) AS Models,COUNT(CASE WHEN FabricTypeReviewError=1 THEN 1 ELSE NULL END) AS FabricType,COUNT(CASE WHEN OtherReviewError=1 THEN 1 ELSE NULL END) AS Other
		FROM DatabaseForm
		WHERE IsActive =1 AND ReviewById IS NOT NULL AND ReviewTime IS NOT NULL AND CAST(ReviewTime AS DATE) BETWEEN @StartDate AND @EndDate
		GROUP BY [ReviewById]
	) AS T 
	INNER JOIN AdminUser AU ON T.ReviewById = AU.Id
	WHERE AU.Id IN ( 
					SELECT [value]
					 FROM string_split(@UserIds,',') AS T
					) OR @UserIds IS NULL
	ORDER BY AU.[Name]

END
