IF OBJECT_ID('get_DatabaseSubmissionOutput', 'P') IS NOT NULL
    DROP PROCEDURE dbo.get_DatabaseSubmissionOutput
GO


CREATE PROCEDURE [dbo].[get_DatabaseSubmissionOutput]
(

	@DatabaseSubmissionUserIds			NVARCHAR(MAX),
	@DatabaseSubmissionStartDate		DATETIME,
	@DatabaseSubmissionEndDate			DATETIME
)
AS
BEGIN
SET NOCOUNT ON
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED

	declare @DatabaseSubmissionOutput nvarchar(max)

	IF @DatabaseSubmissionUserIds IS NULL SET @DatabaseSubmissionUserIds='-1' 
	ELSE
	BEGIN
		SELECT [value] AS DatabaseSubmissionUserId ,au.name into #tmp_DatabaseSubmissionUserIds_table 
			FROM string_split(@DatabaseSubmissionUserIds,',') t
				INNER JOIN AdminUser au ON t.value=au.id
	END


	if @DatabaseSubmissionUserIds='-1'
	BEGIN

			SELECT data.name , FORMAT (dft.StartTime, 'yyyy-MM-dd hh:mm:ss') AS [date]
				INTO #tmp_DatabaseSubmissionUserIds_output
			FROM AdminUser data 
				LEFT OUTER JOIN DatabaseForm df WITH(NOLOCK)ON df.UserId=data.id
				LEFT OUTER JOIN DatabaseFormTimeManagement dft WITH(NOLOCK) ON df.Id=dft.DatabaseFormId AND dft.StartTime BETWEEN @DatabaseSubmissionStartDate AND @DatabaseSubmissionEndDate

			SET  @DatabaseSubmissionOutput=(
			select t1.name ,(
				select t2.[date] , count(t2.[date]) [count]
				from #tmp_DatabaseSubmissionUserIds_output t2
					where t1.name=t2.name
					group by t2.name,t2.[date] FOR JSON PATH
				) AS "data"
			from #tmp_DatabaseSubmissionUserIds_output t1
			group by t1.name
			FOR JSON PATH)
			
			DROP TABLE #tmp_DatabaseSubmissionUserIds_output

	END
	ELSE
	BEGIN
			SELECT tdt.name, FORMAT (dft.StartTime, 'yyyy-MM-dd hh:mm:ss') AS [date]
				INTO #tmp_DatabaseSubmissionUser_output
			FROM #tmp_DatabaseSubmissionUserIds_table tdt 
				LEFT OUTER join DatabaseForm df WITH(NOLOCK) ON tdt.DatabaseSubmissionUserId=df.UserId
				LEFT OUTER JOIN DatabaseFormTimeManagement dft WITH(NOLOCK) ON df.Id=dft.DatabaseFormId AND dft.StartTime BETWEEN @DatabaseSubmissionStartDate and @DatabaseSubmissionEndDate
				--and df.UserId=@DatabaseSubmissionUserIds			
				
			SET  @DatabaseSubmissionOutput=(
			select t1.name ,(
				select t2.[date] , count([date]) [count]
				from #tmp_DatabaseSubmissionUser_output t2
					where t1.name=t2.name
					group by t2.name,t2.[date] FOR JSON PATH
				) AS "data"
			from #tmp_DatabaseSubmissionUser_output t1
			group by t1.name
			FOR JSON PATH)
			
			DROP TABLE #tmp_DatabaseSubmissionUser_output
			DROP TABLE #tmp_DatabaseSubmissionUserIds_table
	END
	

	SELECT 	@DatabaseSubmissionOutput AS DatabaseSubmissionOutput

END