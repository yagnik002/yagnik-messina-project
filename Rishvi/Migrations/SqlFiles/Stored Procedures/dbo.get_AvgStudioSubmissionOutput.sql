IF OBJECT_ID('get_AvgStudioSubmissionOutput', 'P') IS NOT NULL
    DROP PROCEDURE dbo.get_AvgStudioSubmissionOutput
GO

CREATE PROCEDURE [dbo].[get_AvgStudioSubmissionOutput]
(
	@AvgStudioSubmissionUserIds			NVARCHAR(MAX),
	@AvgStudioSubmissionStartDate		DATETIME,
	@AvgStudioSubmissionEndDate			DATETIME
)
AS
BEGIN
SET NOCOUNT ON
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED


	declare @AvgStudioSubmissionOutput nvarchar(max)

	IF @AvgStudioSubmissionUserIds IS NULL SET @AvgStudioSubmissionUserIds='-1' 
	ELSE
	BEGIN
		SELECT [value] AS AvgStudioSubmissionUserId , au.Name into #tmp_AvgStudioSubmissionUserIds_table 
			FROM string_split(@AvgStudioSubmissionUserIds,',') t
				INNER JOIN AdminUser au ON t.value=au.id
	END
	if @AvgStudioSubmissionUserIds='-1'
	BEGIN
			--@AvgStudioSubmissionStartDate		DATETIME,
			--@AvgStudioSubmissionEndDate			DATETIME,
			SET  @AvgStudioSubmissionOutput=(
			SELECT data.name , count(sf.UserId) AS [count]
			FROM AdminUser data 
				LEFT OUTER JOIN StudioForm sf WITH(NOLOCK)ON sf.UserId=data.id
				LEFT OUTER JOIN StudioManagementTime sft WITH(NOLOCK) ON sf.Id=sft.StudioFormId AND sft.StartTime BETWEEN @AvgStudioSubmissionStartDate and @AvgStudioSubmissionEndDate
			GROUP BY data.name
			FOR JSON AUTO)	
	END
	ELSE
	BEGIN
			--@AvgStudioSubmissionStartDate		DATETIME,
			--@AvgStudioSubmissionEndDate			DATETIME,
			SET  @AvgStudioSubmissionOutput=(SELECT tat.name,count(sf.UserId) AS [count]
			FROM #tmp_AvgStudioSubmissionUserIds_table tat 
				LEFT OUTER JOIN StudioForm sf WITH(NOLOCK) ON tat.AvgStudioSubmissionUserId=sf.UserId
				LEFT OUTER JOIN StudioManagementTime sft WITH(NOLOCK) ON sf.Id=sft.StudioFormId AND sft.StartTime BETWEEN @AvgStudioSubmissionStartDate and @AvgStudioSubmissionEndDate
				--and sf.UserId=@StudioSubmissionUserIds
			group by tat.name
			FOR JSON AUTO)

			DROP TABLE #tmp_AvgStudioSubmissionUserIds_table
	END

	SELECT 	@AvgStudioSubmissionOutput AS AvgStudioSubmissionOutput

END