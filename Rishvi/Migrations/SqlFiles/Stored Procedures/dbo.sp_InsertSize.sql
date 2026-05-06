IF OBJECT_ID('sp_InsertSize', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_InsertSize
GO

CREATE PROCEDURE [dbo].[sp_InsertSize]    
@json nvarchar(max)    
AS    
BEGIN    
 SET NOCOUNT ON;    
  
 BEGIN TRY  
    
 Declare @temp_Size TABLE      
(    
 Gender nvarchar(max),    
 Category nvarchar(max),  
 SizeName nvarchar(max),  
 SizeTitle nvarchar(max),  
 CreatedById uniqueidentifier  
)    
    
Insert Into @temp_Size    
 SELECT    
 Gender,    
 Category,  
 SizeName,  
 SizeTitle,  
 CreatedById  
 FROM OPENJSON(@json)    
    WITH (    
 Gender nvarchar(max) '$.Gender',    
 Category nvarchar(max) '$.Category',  
 SizeName nvarchar(max) '$.SizeName',  
 SizeTitle nvarchar(max) '$.SizeTitle',  
 CreatedById uniqueidentifier '$.CreatedById'  
 ) AS jsonValues    
  
 insert into [dbo].[LookUp](  
 Id,  
 LookUpMasterId,  
 BrandName,  
 IsActive,  
 CreatedById,  
 CreatedAt,  
 UpdatedAt  
 )  
 select    
 NEWID(),  
 (Select Top 1 Id from [LookUpMaster] L where L.Name = 'Gender'),  
 Gender,  
 1,  
 CreatedById,  
 getdate(),  
 getdate()  
 from (
 Select S.Gender,S.CreatedById
 from @temp_Size as S   
 left join [LookUp] L on L.BrandName = S.Gender And L.LookUpMasterId = 22  
 where L.Id is null  
 group by S.Gender,S.CreatedById
 )
 as temp
  
  
 insert into [dbo].[LookUp](  
 Id,  
 LookUpMasterId,  
 BrandName,  
 IsActive,  
 CreatedById,  
 CreatedAt,  
 UpdatedAt  
 )  
 select    
 NEWID(),  
 (Select Top 1 Id from [LookUpMaster] L where L.Name = 'Category'),  
 Category,  
 1,  
 CreatedById,  
 getdate(),  
 getdate()  
 from (
 Select S.Category,S.CreatedById
 from @temp_Size as S   
 left join [LookUp] L on L.BrandName = S.Category And L.LookUpMasterId = 2  
 where L.Id is null  
 Group by S.Category,S.CreatedById
 ) as temp
    
    
 insert into [dbo].[Size](    
 Id,  
 GenderId,    
 CategoryId,  
 SizeName,  
 SizeTitle,  
 IsActive,  
 CreatedById,  
 CreatedAt,  
 UpdatedAt  
 )    
 select    
 NEWID(),  
 (Select Top 1 Id from [LookUp] L where L.BrandName = S.Gender And L.LookUpMasterId = 22),    
 (Select Top 1 Id from [LookUp] L where L.BrandName = S.Category And L.LookUpMasterId = 2),  
 S.SizeName,  
 S.SizeTitle,  
 1,  
 S.CreatedById,  
 getdate(),  
 getdate()  
 from @temp_Size as S    
 left join [dbo].[Size] as SS on SS.GenderId = (Select Top 1 Id from [LookUp] L where L.BrandName = S.Gender And L.LookUpMasterId = 22)   
 And SS.SizeName = S.SizeName   
 And SS.SizeTitle = S.SizeTitle  
 And SS.CategoryId = (Select Top 1 Id from [LookUp] L where L.BrandName = S.Category And L.LookUpMasterId = 2)    
 where SS.Id is null    
  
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