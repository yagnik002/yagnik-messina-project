IF OBJECT_ID('get_AvgReviewSubmissionOutput', 'P') IS NOT NULL
    DROP PROCEDURE dbo.get_AvgReviewSubmissionOutput
GO

CREATE PROCEDURE [dbo].[get_AvgReviewSubmissionOutput]
(
	@AvgReviewSubmissionUserIds			NVARCHAR(MAX),
	@AvgReviewSubmissionStartDate		DATETIME,
	@AvgReviewSubmissionEndDate			DATETIME
)
AS
BEGIN
SET NOCOUNT ON
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED


	declare @AvgReviewSubmissionOutput nvarchar(max)


	
	IF @AvgReviewSubmissionUserIds IS NULL SET @AvgReviewSubmissionUserIds='-1' 
	ELSE
	BEGIN
		SELECT [value] AS AvgReviewSubmissionUserId ,au.name into #tmp_AvgReviewSubmissionUserIds_table 
			FROM string_split(@AvgReviewSubmissionUserIds,',') t
				INNER JOIN AdminUser au ON t.value=au.id
	END

	---===========================================================================================================
	-------Review
	---===========================================================================================================

	if @AvgReviewSubmissionUserIds='-1'
	BEGIN
			--@AvgReviewSubmissionStartDate		DATETIME,
			--@AvgReviewSubmissionEndDate			DATETIME
			--declare @AvgReviewSubmissionOutput nvarchar(max)		
			--SELECT @AvgReviewSubmissionOutput=''
			SET  @AvgReviewSubmissionOutput=(
				SELECT data.name , count(df.UserId) AS [count]
				FROM AdminUser data 
					LEFT OUTER JOIN DatabaseForm df WITH(NOLOCK) ON df.UserId=data.id
					LEFT OUTER JOIN DatabaseFormReviewTimeManagement dft WITH(NOLOCK) ON df.Id=dft.DatabaseFormId AND dft.StartTime BETWEEN @AvgReviewSubmissionStartDate AND @AvgReviewSubmissionEndDate
				GROUP BY data.name 
			FOR JSON AUTO)	
	END
	ELSE
	BEGIN
			--@AvgReviewSubmissionStartDate		DATETIME,
			--@AvgReviewSubmissionEndDate			DATETIME
			SELECT @AvgReviewSubmissionOutput=''
			SET  @AvgReviewSubmissionOutput=(
				SELECT tat.name,count(df.UserId) AS [count]
				FROM #tmp_AvgReviewSubmissionUserIds_table tat 
					LEFT OUTER join DatabaseForm df WITH(NOLOCK) ON tat.AvgReviewSubmissionUserId=df.UserId
					LEFT OUTER JOIN DatabaseFormReviewTimeManagement dft WITH(NOLOCK) ON df.Id=dft.DatabaseFormId AND dft.StartTime BETWEEN @AvgReviewSubmissionStartDate and @AvgReviewSubmissionEndDate
					--and df.UserId=@DatabaseSubmissionUserIds
				group by tat.Name
			FOR JSON AUTO)	

			DROP TABLE #tmp_AvgReviewSubmissionUserIds_table
	END

	SELECT 	@AvgReviewSubmissionOutput AS AvgReviewSubmissionOutput

END