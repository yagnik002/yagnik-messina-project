IF OBJECT_ID('get_ReviewSubmissionOutput', 'P') IS NOT NULL
    DROP PROCEDURE dbo.get_ReviewSubmissionOutput
GO


CREATE PROCEDURE [dbo].[get_ReviewSubmissionOutput]
(
	@ReviewSubmissionUserIds			NVARCHAR(MAX),
	@ReviewSubmissionStartDate			DATETIME,
	@ReviewSubmissionEndDate			DATETIME
)
AS
BEGIN
SET NOCOUNT ON
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED

	declare @ReviewSubmissionOutput nvarchar(max)


	IF @ReviewSubmissionUserIds IS NULL SET @ReviewSubmissionUserIds='-1' 
	ELSE
	BEGIN
		SELECT [value] AS ReviewSubmissionUserId ,au.name into #tmp_ReviewSubmissionUserIds_table 
			FROM string_split(@ReviewSubmissionUserIds,',') t
				INNER JOIN AdminUser au ON t.value=au.id
	END

	if @ReviewSubmissionUserIds='-1'
	BEGIN
			

			SELECT data.name , FORMAT (dft.StartTime, 'yyyy-MM-dd hh:mm') AS [date]  
				into #tmp_ReviewSubmissionUserIds_output
			FROM AdminUser data 
				LEFT OUTER JOIN DatabaseForm df WITH(NOLOCK)ON df.UserId=data.id
				LEFT OUTER JOIN DatabaseFormReviewTimeManagement dft WITH(NOLOCK) ON df.Id=dft.DatabaseFormId AND dft.StartTime BETWEEN @ReviewSubmissionStartDate AND @ReviewSubmissionEndDate

			SET  @ReviewSubmissionOutput=(
			select t1.name ,(
				select t2.[date] , count(t2.[date]) [count]
				from #tmp_ReviewSubmissionUserIds_output t2
					where t1.name=t2.name
					group by t2.name,t2.[date] FOR JSON PATH
				) AS "data"
			from #tmp_ReviewSubmissionUserIds_output t1
			group by t1.name
			FOR JSON PATH)
			
			DROP TABLE #tmp_ReviewSubmissionUserIds_output
	END
	ELSE
	BEGIN
			SELECT tdt.name, FORMAT (dft.StartTime, 'yyyy-MM-dd hh:mm') AS [date] 
				INTO #tmp_ReviewSubmissionOutput_output
			FROM DatabaseForm df WITH(NOLOCK)
				LEFT OUTER JOIN #tmp_ReviewSubmissionUserIds_table tdt ON tdt.ReviewSubmissionUserId=df.UserId
				LEFT OUTER JOIN DatabaseFormReviewTimeManagement dft WITH(NOLOCK) ON df.Id=dft.DatabaseFormId AND dft.StartTime BETWEEN @ReviewSubmissionStartDate AND @ReviewSubmissionEndDate
				--and df.UserId=@DatabaseSubmissionUserIds			
				
			SET  @ReviewSubmissionOutput=(
			SELECT t1.name ,(
				SELECT t2.[date] , count([date]) [count]
				FROM #tmp_ReviewSubmissionOutput_output t2
					WHERE t1.name=t2.name
					GROUP BY t2.name,t2.[date] FOR JSON PATH
				) AS "data"
			FROM #tmp_ReviewSubmissionOutput_output t1
			GROUP BY t1.name
			FOR JSON PATH)
			
			DROP TABLE #tmp_ReviewSubmissionOutput_output
			DROP TABLE #tmp_ReviewSubmissionUserIds_table
	END

	SELECT 	@ReviewSubmissionOutput AS ReviewSubmissionOutput

END