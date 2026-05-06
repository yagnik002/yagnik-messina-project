IF OBJECT_ID('sp_TVScreen', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TVScreen
GO

CREATE PROCEDURE [dbo].[sp_TVScreen] 
	@SubmissionUserIds			NVARCHAR(MAX),
	@SubmissionStartDate		DATETIME,
	@SubmissionEndDate			DATETIME
AS BEGIN     
	SELECT TOP 5 COUNT(DF.userid) IsReviewUsers, AU.[Name]
	FROM DatabaseForm AS DF
	INNER JOIN AdminUser AU ON DF.ReviewById = AU.id
	WHERE DF.IsReview = 1 and DF.IsActive = 1 AND CAST(DF.ReviewTime AS DATE) BETWEEN @SubmissionStartDate AND @SubmissionEndDate AND
		 (AU.Id IN ( SELECT [value]
					 FROM string_split(@SubmissionUserIds,',') AS T
				   ) OR @SubmissionUserIds IS NULL)	
	GROUP BY AU.[Name] 
	ORDER BY IsReviewUsers DESC

	SELECT TOP 5 COUNT(DF.userid) DatabaseFormSubmissionUsersCount, AU.[Name]
	FROM DatabaseForm AS DF
	inner join AdminUser AU ON DF.CompletedById = AU.id
	WHERE CAST(DF.CompletedTime AS DATE) BETWEEN @SubmissionStartDate AND @SubmissionEndDate AND DF.IsActive = 1  AND DF.CompletedById IS NOT NULL AND
		 (AU.Id IN ( SELECT [value]
					 FROM string_split(@SubmissionUserIds,',') AS T
				   ) OR @SubmissionUserIds IS NULL)	
	GROUP BY AU.[Name] 
	ORDER BY DatabaseFormSubmissionUsersCount DESC

	SELECT TOP 5 COUNT(SF.userid) StudioFormSubmissionUsersCount, AU.[Name]
	FROM StudioForm AS SF
	INNER JOIN AdminUser AU ON SF.CreatedById = AU.id
	WHERE CAST(SF.CreatedAt AS DATE) BETWEEN @SubmissionStartDate AND @SubmissionEndDate AND SF.IsActive = 1 AND
			(AU.Id IN ( SELECT [value]
					 FROM string_split(@SubmissionUserIds,',') AS T
				   ) OR @SubmissionUserIds IS NULL)	
	GROUP BY AU.[Name] 
	ORDER BY StudioFormSubmissionUsersCount DESC
END 
 