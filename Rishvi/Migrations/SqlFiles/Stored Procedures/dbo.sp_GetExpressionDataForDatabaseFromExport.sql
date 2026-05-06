IF OBJECT_ID('sp_GetExpressionDataForDatabaseFromExport', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetExpressionDataForDatabaseFromExport
GO

CREATE PROCEDURE [dbo].[sp_GetExpressionDataForDatabaseFromExport]                                      
(                                    
	@UserId uniqueidentifier,                                    
	@StudioId uniqueidentifier,										
	@Date VarChar(100)          
)                                    
AS                                      
BEGIN                                      
BEGIN TRY                            
DECLARE @sql NVARCHAR(MAX);
	SET @sql = N'
    DROP TABLE IF EXISTS #tempExpressionBuilder;
    SELECT  
        DatabaseForm.Id,
        DatabaseForm.SKU,
        DatabaseForm.DatabaseFormTitle,
        PivotData.*
    INTO #tempExpressionBuilder
    FROM
    (
        SELECT 
            ef.Name AS ExpressionForName,
            ea.Name, 
            ExpressionForApplicableFieldValue, 
            eb.ExpressionResult,
			eb.[Sequence]
        FROM 
            ExpressionBuilder eb
            INNER JOIN ExpressionBuilderTran et ON et.ExpressionBuilderId = eb.Id
            INNER JOIN ExpressionForApplicableField ea ON ea.Id = et.ExpressionForApplicableFieldId
            INNER JOIN ExpressionFor ef ON ef.Id = eb.ExpressionForId
    ) AS Source
    PIVOT
    (
        MAX(ExpressionForApplicableFieldValue) 
        FOR Name IN (' + 
            STUFF((
                SELECT DISTINCT ', ' + QUOTENAME(ea.Name) 
                FROM ExpressionForApplicableField AS ea
                INNER JOIN ExpressionBuilderTran et ON et.ExpressionForApplicableFieldId = ea.Id
                INNER JOIN ExpressionBuilder eb ON eb.Id = et.ExpressionBuilderId
                FOR XML PATH('')), 1, 2, '') + ')
    ) AS PivotData
	INNER JOIN StudioForm AS SF ON SF.StudioId= '''+ CONVERT(NVARCHAR(MAX), @StudioId) + '''
	INNER JOIN DatabaseForm  ON DatabaseForm.StudioFormId = SF.Id 
	AND DatabaseForm.UserId = '''+ CONVERT(NVARCHAR(MAX), @UserId) + '''
	AND CONVERT(DATE,DatabaseForm.CreatedAt)=CONVERT(DATE,'''+@Date +''') 
	AND DatabaseForm.IsDelete= 0   
    ' + STUFF((
            SELECT DISTINCT 
                ' LEFT JOIN ' + ea.BaseTable + ' AS ' + ea.BaseTable + '_' + ea.Name +
                ' ON ' + ea.BaseTable + '_' + ea.Name + '.' + ea.IdColumnName + '=' +
                'DatabaseForm.' + ea.Name
            FROM 
                ExpressionForApplicableField AS ea
                INNER JOIN ExpressionBuilderTran et ON et.ExpressionForApplicableFieldId = ea.Id
                INNER JOIN ExpressionBuilder eb ON eb.Id = et.ExpressionBuilderId
                INNER JOIN information_schema.columns AS inform ON inform.TABLE_NAME = 'DatabaseForm'
                    AND inform.COLUMN_NAME = ea.Name 
                INNER JOIN StudioForm AS SF ON SF.StudioId=@StudioId
				INNER JOIN DatabaseForm  ON DatabaseForm.StudioFormId = SF.Id 
				AND DatabaseForm.UserId= @UserId
				AND CONVERT(DATE,DatabaseForm.CreatedAt)=CONVERT(DATE,@Date) 
				AND DatabaseForm.IsDelete= 0   
            FOR XML PATH('')), 1, 1, ''
        ) + ' WHERE ' +
    STUFF(
        (
            SELECT DISTINCT 
                ' AND (' +
                STRING_AGG(
							 CASE WHEN LOWER(et.OptionValue) ='contains'
								 THEN
								    'PATINDEX(''%''+ PivotData.'+ea.Name +'+''%'','+ea.BaseTable + '_' + ea.Name + '.' + ea.NameColumnName +') > 0'
								 ELSE
									CASE WHEN ea.NameColumnName Like '%id%' 
							 THEN ' CASE WHEN TRY_CAST(PivotData.'+ea.Name +' AS UNIQUEIDENTIFIER) IS NOT NULL THEN PivotData.'+ea.Name +' ELSE NULL END'
							 ELSE 'PivotData.' + ea.Name 
							 END  +						 
							 et.OptionValue
							 + ea.BaseTable + '_' + ea.Name + '.' + ea.NameColumnName
								 END
							
						, ' AND ')
                WITHIN GROUP (ORDER BY ea.Name) +
                ')'
            FROM 
                ExpressionForApplicableField AS ea
                INNER JOIN ExpressionBuilderTran et ON et.ExpressionForApplicableFieldId = ea.Id
                INNER JOIN ExpressionBuilder eb ON eb.Id = et.ExpressionBuilderId
            GROUP BY et.ExpressionBuilderId
            FOR XML PATH('')), 1, 4, '');

SET @sql += N'
    SELECT *
    FROM (
        SELECT 
            Id,
            SKU,
            DatabaseFormTitle,
            ExpressionForName,
            ExpressionResult
        FROM 
            #tempExpressionBuilder
    ) AS SourceTable
    PIVOT (
        MAX(ExpressionResult) 
        FOR ExpressionForName IN (' + 
            STUFF((
                SELECT DISTINCT ', ' + QUOTENAME(ef.Name) 
                FROM ExpressionFor AS ef
                INNER JOIN ExpressionBuilder eb ON eb.ExpressionForId = eb.ExpressionForId
                FOR XML PATH('')), 1, 2, ''
            ) + ')
    ) AS PivotTable';

SET @sql += N' DROP TABLE IF EXISTS #tempExpressionBuilder;';
set @sql = REPLACE(@sql,'&gt;','>');
set @sql = REPLACE(@sql,'&lt;','<');
--PRINT @sql;
EXEC sp_executesql @sql;
END TRY                            
BEGIN CATCH  
	DROP TABLE IF EXISTS #tempExpressionBuilder
END CATCH                            
END 
