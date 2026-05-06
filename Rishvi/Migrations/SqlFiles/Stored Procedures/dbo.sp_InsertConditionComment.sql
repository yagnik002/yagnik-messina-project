IF OBJECT_ID('sp_InsertConditionComment', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_InsertConditionComment
GO

CREATE PROCEDURE [dbo].[sp_InsertConditionComment]    
@json nvarchar(max)    
AS    
BEGIN    
 SET NOCOUNT ON;    
  
 BEGIN TRY  
    
 Declare @temp_ConditionComment TABLE      
(    
 ConditionCommentName nvarchar(max),    
 CreatedById uniqueidentifier  
)    
    
Insert Into @temp_ConditionComment   
 SELECT    
 ConditionCommentName,    
 CreatedById  
 FROM OPENJSON(@json)    
 WITH (    
	ConditionCommentName nvarchar(max) '$.ConditionCommentName',
	CreatedById uniqueidentifier '$.CreatedById'  
 ) AS jsonValues    
  
    
 insert into [dbo].[ConditionComment](    
 Id,  
 ConditionCommentName,    
 IsActive,  
 CreatedById,  
 CreatedAt,  
 UpdatedAt  
 )    
 select    
 NEWID(),  
 E.ConditionCommentName,  
 1,  
 E.CreatedById,  
 getdate(),  
 getdate()  
 from @temp_ConditionComment as E    
 left join [dbo].[ConditionComment] as EF on EF.ConditionCommentName = E.ConditionCommentName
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

