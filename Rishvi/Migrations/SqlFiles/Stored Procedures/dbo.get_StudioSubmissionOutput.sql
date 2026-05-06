IF OBJECT_ID('get_StudioSubmissionOutput', 'P') IS NOT NULL
    DROP PROCEDURE dbo.get_StudioSubmissionOutput
GO

CREATE PROCEDURE [dbo].[get_StudioSubmissionOutput]
(
	@StudioSubmissionUserIds			NVARCHAR(MAX),
	@StudioSubmissionStartDate			DATETIME,
	@StudioSubmissionEndDate			DATETIME
)
AS
BEGIN
SET NOCOUNT ON
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED

	declare @StudioSubmissionOutput  nvarchar(max)

	IF @StudioSubmissionUserIds IS NULL SET @StudioSubmissionUserIds='-1'  
	ELSE
	BEGIN
		SELECT cast(t.value AS uniqueidentifier) AS StudioSubmissionUserId ,au.Name into #tmp_StudioSubmissionUserIds_table 
			FROM string_split(@StudioSubmissionUserIds,',') t
				INNER JOIN AdminUser au ON  t.value=au.id  
	END


	---===========================================================================================================
	-------Studio
	---===========================================================================================================
	if @StudioSubmissionUserIds='-1'
	BEGIN
		
			--@StudioSubmissionStartDate			DATETIME,
			--@StudioSubmissionEndDate			DATETIME,
			--declare @StudioSubmissionOutput  nvarchar(max)

			SELECT data.name , CAST(sft.StartTime AS DATE) AS X
				into #tmp_StudioSubmissionUserIds_output
			FROM AdminUser data 
				LEFT OUTER JOIN StudioForm sf WITH(NOLOCK) ON sf.UserId=data.id
				LEFT OUTER JOIN StudioManagementTime sft WITH(NOLOCK) ON sf.Id=sft.StudioFormId AND sft.StartTime BETWEEN @StudioSubmissionStartDate and @StudioSubmissionEndDate

			SET  @StudioSubmissionOutput=(
			select t1.name ,(
				select t2.X , count(x) Y
				from #tmp_StudioSubmissionUserIds_output t2
					where t1.name=t2.name
					group by t2.name,t2.x FOR JSON PATH
				) AS "data"
			from #tmp_StudioSubmissionUserIds_output t1
			group by t1.name
			FOR JSON PATH)
			
			DROP TABLE #tmp_StudioSubmissionUserIds_output
	END
	ELSE
	BEGIN
			SELECT tst.name , CAST(sft.StartTime AS DATE) AS X
				INTO #tmp_StudioSubmissionOutput_table
			FROM #tmp_StudioSubmissionUserIds_table tst 
				LEFT OUTER JOIN StudioForm sf WITH(NOLOCK) ON tst.StudioSubmissionUserId=sf.UserId
				LEFT OUTER JOIN StudioManagementTime sft WITH(NOLOCK) ON sf.Id=sft.StudioFormId AND sft.StartTime BETWEEN @StudioSubmissionStartDate and @StudioSubmissionEndDate

			--select * from #tmp_StudioSubmissionOutput_table

			SET  @StudioSubmissionOutput=(
					select t1.name ,(
				select t2.X , count(x) Y
				from #tmp_StudioSubmissionOutput_table t2
					where t1.name=t2.name
					group by t2.name,t2.x FOR JSON PATH
				) AS "data"
			from #tmp_StudioSubmissionOutput_table t1
			group by t1.name
			FOR JSON AUTO)

			DROP TABLE #tmp_StudioSubmissionOutput_table
			DROP TABLE #tmp_StudioSubmissionUserIds_table
	END

		SELECT 
		@StudioSubmissionOutput  AS StudioSubmissionOutput 
END