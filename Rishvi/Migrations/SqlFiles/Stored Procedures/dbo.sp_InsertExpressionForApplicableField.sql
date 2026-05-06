IF OBJECT_ID('sp_InsertExpressionForApplicableField', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_InsertExpressionForApplicableField
GO

CREATE PROCEDURE [dbo].[sp_InsertExpressionForApplicableField]    
@json nvarchar(max)    
AS    
BEGIN    
 SET NOCOUNT ON;    
  
 BEGIN TRY  
    
 Declare @temp_ExpressionForApplicableField TABLE      
(    
 ExpressionForApplicableFieldName nvarchar(max),    
 BaseTable						  nvarchar(MAX),
 IdColumnName                     nvarchar(MAX),
 LookupMasterId                   int,
 NameColumnName                   nvarchar(MAX),
 CreatedById					  uniqueidentifier  
)    
    
Insert Into @temp_ExpressionForApplicableField   
 SELECT    
 ExpressionForName,    
 BaseTable,
 IdColumnName,
 LookupMasterId,
 NameColumnName,
 CreatedById  
 FROM OPENJSON(@json)    
 WITH (    
	ExpressionForName nvarchar(max) '$.Name',
	BaseTable nvarchar(max) '$.BaseTable',
	IdColumnName nvarchar(max) '$.IdColumnName',
	LookupMasterId int '$.LookupMasterId',
	NameColumnName nvarchar(max) '$.NameColumnName',
	CreatedById uniqueidentifier '$.CreatedById'  
 ) AS jsonValues    
  
    
 insert into [dbo].[ExpressionForApplicableField](    
 Id,  
 Name,    
 IsActive,  
 CreatedById,  
 CreatedAt,  
 UpdatedAt,
 BaseTable,
 IdColumnName,
 LookupMasterId,
 NameColumnName
 )    
 select    
 NEWID(),  
 E.ExpressionForApplicableFieldName,  
 1,  
 E.CreatedById,  
 getdate(),  
 getdate(),
 E.BaseTable,
 E.IdColumnName,
 E.LookupMasterId,
 E.NameColumnName
 from @temp_ExpressionForApplicableField as E    
 left join [dbo].[ExpressionForApplicableField] as EF on EF.Name = E.ExpressionForApplicableFieldName
 where EF.Id is null    
  
 END TRY  
 BEGIN CATCH  
 SELECT ERROR_NUMBER() AS ErrorNumber,  
     ERROR_SEVERITY() AS ErrorSeverity,  
     ERROR_STATE() AS ErrorState,  
     ERROR_PROCEDURE() AS ErrorProcedure,  
     ERROR_LINE() AS ErrorLine,  
     ERROR_MESSAGE() AS ErrorMessage;  
 END CATCH  
END 