IF OBJECT_ID('CategoryOptionData', 'P') IS NOT NULL
    DROP PROCEDURE dbo.CategoryOptionData
GO

Create Procedure CategoryOptionData
AS
BEGIN
DECLARE @cols NVARCHAR(2000)   
SELECT @cols = STUFF(( SELECT DISTINCT TOP 100 PERCENT   
'],[' + t2.CategoryOptionName   
FROM CategoryOption AS t2   
ORDER BY '],[' + t2.CategoryOptionName
FOR XML PATH('')   
), 1, 2, '') + ']'   

DECLARE @SQLQuery NVARCHAR(MAX)
SET @SQLQuery =
'SELECT DatabaseFormId ,'+ @cols +'

FROM
(
SELECT DFC.DatabaseFormId, CO.CategoryOptionName, CAST(DFC.CategoryOptionValue AS INT) as CategoryOptionValue
from DatabaseFormCategoryOptionDetail as DFC
full JOin CategoryOption as CO on CO.Id=DFC.CategoryOptionId
) AS tbl
PIVOT 
( SUM(CategoryOptionValue)
FOR CategoryOptionName IN (' + @cols + ') ) AS pvt'
EXEC sp_executesql @SQLQuery
END
