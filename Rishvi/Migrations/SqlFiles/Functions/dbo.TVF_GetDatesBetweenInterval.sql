IF OBJECT_ID('TVF_GetDatesBetweenInterval', 'TF') IS NOT  NULL
	DROP FUNCTION dbo.[TVF_GetDatesBetweenInterval]
GO
CREATE FUNCTION TVF_GetDatesBetweenInterval
(
	@FromDate	datetime,
	@ToDate		datetime
)
RETURNS @dtDate TABLE 
(
	[Date] datetime
)
AS
BEGIN

	WITH DateRange(DateData) AS 
	(
	    SELECT @FromDate as Date
	    UNION ALL
	    SELECT DATEADD(d,1,DateData)
	    FROM DateRange 
	    WHERE DateData < @ToDate
	)
	INSERT INTO @dtDate
	SELECT DateData
	FROM DateRange
	OPTION (MAXRECURSION 0)
	
	RETURN 
END

