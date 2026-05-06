IF OBJECT_ID('getSubmissionDetails', 'P') IS NOT NULL
    DROP PROCEDURE dbo.getSubmissionDetails
GO

CREATE PROCEDURE [dbo].[getSubmissionDetails]
(
	@SubmissionUserIds			NVARCHAR(MAX),
	@SubmissionStartDate		DATETIME,
	@SubmissionEndDate			DATETIME,
	@DashboardFilterType			INT
)
AS

BEGIN

DECLARE @SubmissionOutput NVARCHAR(MAX)

	IF @DashboardFilterType=1
	BEGIN
		SELECT  AU.[name], FORMAT(sf.CreatedAt, 'dd MMM yyyy') AS DateLabel, COUNT(sf.UserId)*1.00 AS StudioSubmissionCount
		INTO #tmp_SubmissionOutput1
		FROM Adminuser AU 
		INNER JOIN  StudioForm sf WITH(NOLOCK) ON sf.UserId = AU.id  AND sf.IsDelete = 0 AND AU.IsActive = 1 AND CAST(sf.CreatedAt AS date) BETWEEN @SubmissionStartDate AND @SubmissionEndDate
		WHERE AU.Id IN (
							SELECT [value]
							FROM string_split(@SubmissionUserIds,',') AS T
						) OR @SubmissionUserIds IS NULL
		GROUP BY AU.[name], FORMAT(sf.CreatedAt, 'dd MMM yyyy')

		SET  @SubmissionOutput=(
						SELECT  [name], JSON_QUERY(CONCAT('[', STRING_AGG(JSON_QUERY(CONCAT('{"x":"', DateLabel, '","y":', StudioSubmissionCount, '}')), ','), ']')) AS 'data'
						FROM (
							SELECT DISTINCT T.[Name], T.DateLabel, ISNULL(AULI.StudioSubmissionCount,0) AS StudioSubmissionCount
							FROM
							(
								SELECT FORMAT(TID.[Date],'dd MMM yyyy') AS DateLabel, AUL.Name
								FROM #tmp_SubmissionOutput1  AUL
								CROSS JOIN [dbo].[TVF_GetDatesBetweenInterval](@SubmissionStartDate,@SubmissionEndDate) TID 
							) AS T
							LEFT JOIN #tmp_SubmissionOutput1 AULI ON AULI.DateLabel= T.DateLabel AND AULI.[Name] = T.[Name]
						) AS subquery
						GROUP BY [name]
						FOR JSON AUTO
					)

		DROP TABLE IF EXISTS #tmp_SubmissionOutput1

	END
	ELSE IF @DashboardFilterType=2
	BEGIN
		SELECT  AU.[name], FORMAT(sft.StartTime, 'dd MMM yyyy') AS DateLabel, SUM(DATEDIFF(SECOND, sft.StartTime, sft.EndTime))/COUNT(sf.UserId)*1.00 AS AvgTimeMin
		INTO #tmp_SubmissionOutput2
		FROM Adminuser AU 
		INNER JOIN  StudioForm sf WITH(NOLOCK) ON sf.UserId = AU.id  AND sf.IsDelete = 0 AND AU.IsActive = 1
		INNER JOIN  StudioManagementTime sft WITH(NOLOCK) ON sf.Id = sft.StudioFormId AND CAST(sft.StartTime AS date) BETWEEN @SubmissionStartDate AND @SubmissionEndDate
		WHERE AU.Id IN (
							SELECT [value]
							FROM string_split(@SubmissionUserIds,',') AS T
						) OR @SubmissionUserIds IS NULL
		GROUP BY AU.[name], FORMAT(sft.StartTime, 'dd MMM yyyy')

		SET  @SubmissionOutput=(
						SELECT  [name], JSON_QUERY(CONCAT('[', STRING_AGG(JSON_QUERY(CONCAT('{"x":"', DateLabel, '","y":', AvgTimeMin, '}')), ','), ']')) AS 'data'
						FROM (
							SELECT DISTINCT T.[Name], T.DateLabel, ISNULL(AULI.AvgTimeMin,0) AS AvgTimeMin
							FROM
							(
								SELECT FORMAT(TID.[Date],'dd MMM yyyy') AS DateLabel, AUL.Name
								FROM #tmp_SubmissionOutput2  AUL
								CROSS JOIN [dbo].[TVF_GetDatesBetweenInterval](@SubmissionStartDate,@SubmissionEndDate) TID 
							) AS T
							LEFT JOIN #tmp_SubmissionOutput2 AULI ON AULI.DateLabel= T.DateLabel AND AULI.[Name] = T.[Name]
						) AS subquery
						GROUP BY [name]
						FOR JSON AUTO
					)
		
		DROP TABLE IF EXISTS #tmp_SubmissionOutput2
	END
	ELSE IF @DashboardFilterType=3
	BEGIN
			SELECT AU.[Name],FORMAT(df.CompletedTime, 'dd MMM yyyy') AS DateLabel, COUNT(df.UserId) AS DatabaseSubmissionCount
				INTO #tmp_SubmissionOutput3
			FROM AdminUser AU
				INNER JOIN DatabaseForm df WITH(NOLOCK)ON df.CompletedById=AU.Id AND df.IsDelete=0 AND CAST(df.CompletedTime AS date) BETWEEN @SubmissionStartDate and @SubmissionEndDate
			WHERE AU.Id IN (
							SELECT [value]
							FROM string_split(@SubmissionUserIds,',') AS T
						) OR @SubmissionUserIds IS NULL
			GROUP BY AU.[name], FORMAT(df.CompletedTime, 'dd MMM yyyy')

			SET  @SubmissionOutput=(
							SELECT  [name], JSON_QUERY(CONCAT('[', STRING_AGG(JSON_QUERY(CONCAT('{"x":"', DateLabel, '","y":', DatabaseSubmissionCount, '}')), ','), ']')) AS 'data'
							FROM (
								SELECT DISTINCT T.[Name], T.DateLabel, ISNULL(AULI.DatabaseSubmissionCount,0) AS DatabaseSubmissionCount
								FROM
								(
									SELECT FORMAT(TID.[Date],'dd MMM yyyy') AS DateLabel, AUL.Name
									FROM #tmp_SubmissionOutput3  AUL
									CROSS JOIN [dbo].[TVF_GetDatesBetweenInterval](@SubmissionStartDate,@SubmissionEndDate) TID 
								) AS T
								LEFT JOIN #tmp_SubmissionOutput3 AULI ON AULI.DateLabel= T.DateLabel AND AULI.[Name] = T.[Name]
							) AS subquery
							GROUP BY [name]
							FOR JSON AUTO
						)
		
			DROP TABLE IF EXISTS #tmp_SubmissionOutput3
	END
	ELSE IF @DashboardFilterType=4
	BEGIN
			SELECT AU.[Name],FORMAT(dft.StartTime, 'dd MMM yyyy') AS DateLabel, SUM(datediff(SECOND,dft.StartTime,dft.EndTime))/COUNT(df.UserId)*1.00 AS AvgTimeMin
				INTO #tmp_SubmissionOutput4
			FROM AdminUser AU
				INNER JOIN DatabaseForm df WITH(NOLOCK)ON df.CompletedById=AU.Id AND df.IsDelete=0
				INNER JOIN DatabaseFormTimeManagement dft WITH(NOLOCK) ON df.Id=dft.DatabaseFormId AND CAST(dft.StartTime AS date) BETWEEN @SubmissionStartDate and @SubmissionEndDate
			WHERE AU.Id IN (
							SELECT [value]
							FROM string_split(@SubmissionUserIds,',') AS T
						) OR @SubmissionUserIds IS NULL
			GROUP BY AU.[name], FORMAT(dft.StartTime, 'dd MMM yyyy')

			SET  @SubmissionOutput=(
							SELECT  [name], JSON_QUERY(CONCAT('[', STRING_AGG(JSON_QUERY(CONCAT('{"x":"', DateLabel, '","y":', AvgTimeMin, '}')), ','), ']')) AS 'data'
							FROM (
								SELECT DISTINCT T.[Name], T.DateLabel, ISNULL(AULI.AvgTimeMin,0) AS AvgTimeMin
								FROM
								(
									SELECT FORMAT(TID.[Date],'dd MMM yyyy') AS DateLabel, AUL.Name
									FROM #tmp_SubmissionOutput4  AUL
									CROSS JOIN [dbo].[TVF_GetDatesBetweenInterval](@SubmissionStartDate,@SubmissionEndDate) TID 
								) AS T
								LEFT JOIN #tmp_SubmissionOutput4 AULI ON AULI.DateLabel= T.DateLabel AND AULI.[Name] = T.[Name]
							) AS subquery
							GROUP BY [name]
							FOR JSON AUTO
						)
		
			DROP TABLE IF EXISTS #tmp_SubmissionOutput4
	END
	ELSE IF @DashboardFilterType=5
	BEGIN
			SELECT AU.[Name],FORMAT(df.ReviewTime, 'dd MMM yyyy') AS DateLabel, COUNT(df.UserId) AS DatabaseReviewCount
				INTO #tmp_SubmissionOutput5
			FROM AdminUser AU
				INNER JOIN DatabaseForm df WITH(NOLOCK) ON AU.Id=df.ReviewById AND df.IsDelete=0 AND CAST(df.ReviewTime AS date) BETWEEN @SubmissionStartDate AND @SubmissionEndDate
			WHERE AU.Id IN (
							SELECT [value]
							FROM string_split(@SubmissionUserIds,',') AS T
						) OR @SubmissionUserIds IS NULL
			GROUP BY AU.[name], FORMAT(df.ReviewTime, 'dd MMM yyyy')

			SET  @SubmissionOutput=(
							SELECT  [name], JSON_QUERY(CONCAT('[', STRING_AGG(JSON_QUERY(CONCAT('{"x":"', DateLabel, '","y":', DatabaseReviewCount, '}')), ','), ']')) AS 'data'
							FROM (
								SELECT DISTINCT T.[Name], T.DateLabel, ISNULL(AULI.DatabaseReviewCount,0) AS DatabaseReviewCount
								FROM
								(
									SELECT FORMAT(TID.[Date],'dd MMM yyyy') AS DateLabel, AUL.Name
									FROM #tmp_SubmissionOutput5  AUL
									CROSS JOIN [dbo].[TVF_GetDatesBetweenInterval](@SubmissionStartDate,@SubmissionEndDate) TID 
								) AS T
								LEFT JOIN #tmp_SubmissionOutput5 AULI ON AULI.DateLabel= T.DateLabel AND AULI.[Name] = T.[Name]
							) AS subquery
							GROUP BY [name]
							FOR JSON AUTO
						)
		
			DROP TABLE IF EXISTS #tmp_SubmissionOutput5
	END
	ELSE IF @DashboardFilterType=6
	BEGIN
			SELECT AU.[Name],FORMAT(dfr.StartTime, 'dd MMM yyyy') AS DateLabel, SUM(datediff(SECOND,dfr.StartTime,dfr.EndTime))/COUNT(df.UserId)*1.00 AS AvgTimeMin
				INTO #tmp_SubmissionOutput6
			FROM AdminUser AU
				INNER JOIN DatabaseForm df WITH(NOLOCK) ON AU.Id=df.ReviewById AND df.IsDelete=0
				INNER JOIN DatabaseFormReviewTimeManagement dfr WITH(NOLOCK) ON df.Id=dfr.DatabaseFormId AND CAST(dfr.StartTime AS date) BETWEEN @SubmissionStartDate AND @SubmissionEndDate
			WHERE AU.Id IN (
							SELECT [value]
							FROM string_split(@SubmissionUserIds,',') AS T
						) OR @SubmissionUserIds IS NULL
			GROUP BY AU.[name], FORMAT(dfr.StartTime, 'dd MMM yyyy')

			SET  @SubmissionOutput=(
							SELECT  [name], JSON_QUERY(CONCAT('[', STRING_AGG(JSON_QUERY(CONCAT('{"x":"', DateLabel, '","y":', AvgTimeMin, '}')), ','), ']')) AS 'data'
							FROM (
								SELECT DISTINCT T.[Name], T.DateLabel, ISNULL(AULI.AvgTimeMin,0) AS AvgTimeMin
								FROM
								(
									SELECT FORMAT(TID.[Date],'dd MMM yyyy') AS DateLabel, AUL.Name
									FROM #tmp_SubmissionOutput6  AUL
									CROSS JOIN [dbo].[TVF_GetDatesBetweenInterval](@SubmissionStartDate,@SubmissionEndDate) TID 
								) AS T
								LEFT JOIN #tmp_SubmissionOutput6 AULI ON AULI.DateLabel= T.DateLabel AND AULI.[Name] = T.[Name]
							) AS subquery
							GROUP BY [name]
							FOR JSON AUTO
						)
		
			DROP TABLE IF EXISTS #tmp_SubmissionOutput6
	END


	SELECT CASE WHEN @SubmissionOutput IS NULL THEN '[]' ELSE  @SubmissionOutput END AS SubmissionOutput

END