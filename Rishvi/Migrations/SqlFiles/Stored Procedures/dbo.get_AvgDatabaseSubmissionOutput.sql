IF OBJECT_ID('get_AvgDatabaseSubmissionOutput', 'P') IS NOT NULL
    DROP PROCEDURE dbo.get_AvgDatabaseSubmissionOutput
GO

CREATE PROCEDURE [dbo].[get_AvgDatabaseSubmissionOutput]
(
	@AvgDatabaseSubmissionUserIds		NVARCHAR(MAX),
	@AvgDatabaseSubmissionStartDate		DATETIME,
	@AvgDatabaseSubmissionEndDate		DATETIME
)
AS
BEGIN
SET NOCOUNT ON
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED

	declare @AvgDatabaseSubmissionOutput nvarchar(max)


	IF @AvgDatabaseSubmissionUserIds IS NULL SET @AvgDatabaseSubmissionUserIds='-1' 
	ELSE
	BEGIN
		SELECT [value] AS AvgDatabaseSubmissionUserId, au.name into #tmp_AvgDatabaseSubmissionUserIds_table 
			FROM string_split(@AvgDatabaseSubmissionUserIds,',') t
				INNER JOIN AdminUser au ON t.value=au.id
	END



	---===========================================================================================================
	-------Database
	---===========================================================================================================
	if @AvgDatabaseSubmissionUserIds='-1'
	BEGIN
			--@AvgDatabaseSubmissionStartDate		DATETIME,
			--@AvgDatabaseSubmissionEndDate		DATETIME,
			--declare @AvgDatabaseSubmissionOutput nvarchar(max)
			SET  @AvgDatabaseSubmissionOutput=(
				SELECT data.name , count(df.UserId) AS [count]
				FROM AdminUser data 
					LEFT OUTER JOIN DatabaseForm df WITH(NOLOCK)ON df.UserId=data.id
					LEFT OUTER JOIN DatabaseFormTimeManagement dft WITH(NOLOCK) ON df.Id=dft.DatabaseFormId AND dft.StartTime BETWEEN @AvgDatabaseSubmissionStartDate and @AvgDatabaseSubmissionEndDate
				group by data.name 
			FOR JSON AUTO)	

	END
	ELSE
	BEGIN
			--@AvgDatabaseSubmissionStartDate		DATETIME,
			--@AvgDatabaseSubmissionEndDate		DATETIME,
			SET  @AvgDatabaseSubmissionOutput=(
				SELECT tat.name,count(df.UserId) AS [count]
				FROM #tmp_AvgDatabaseSubmissionUserIds_table tat 
					LEFT OUTER JOIN DatabaseForm df WITH(NOLOCK) ON tat.AvgDatabaseSubmissionUserId=df.UserId
					LEFT OUTER JOIN DatabaseFormTimeManagement dft WITH(NOLOCK) ON df.Id=dft.DatabaseFormId AND dft.StartTime BETWEEN @AvgDatabaseSubmissionStartDate AND @AvgDatabaseSubmissionEndDate
					--and df.UserId=@DatabaseSubmissionUserIds
				GROUP BY tat.Name
			FOR JSON AUTO)		

			DROP TABLE #tmp_AvgDatabaseSubmissionUserIds_table
	END


	SELECT 	@AvgDatabaseSubmissionOutput AS AvgDatabaseSubmissionOutput

END