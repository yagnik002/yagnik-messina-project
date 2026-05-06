IF OBJECT_ID('sp_InsertExpressionFor', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_InsertExpressionFor
GO

CREATE PROCEDURE [dbo].[sp_InsertExpressionFor]    
@json nvarchar(max)    
AS    
BEGIN    
 SET NOCOUNT ON;    
  
 BEGIN TRY  
    
 Declare @temp_ExpressionFor TABLE      
(    
 ExpressionForName nvarchar(max),    
 CreatedById uniqueidentifier  
)    
    
Insert Into @temp_ExpressionFor   
 SELECT    
 ExpressionForName,    
 CreatedById  
 FROM OPENJSON(@json)    
 WITH (    
	ExpressionForName nvarchar(max) '$.Name',
	CreatedById uniqueidentifier '$.CreatedById'  
 ) AS jsonValues    
  
    
 INSERT INTO [dbo].[ExpressionFor](    
 Id,  
 Name,    
 IsActive,  
 CreatedById,  
 CreatedAt,  
 UpdatedAt  
 )    
 select    
 NEWID(),  
 E.ExpressionForName,  
 1,  
 E.CreatedById,  
 getdate(),  
 getdate()  
 from @temp_ExpressionFor as E    
 left join [dbo].[ExpressionFor] as EF on EF.Name = E.ExpressionForName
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

