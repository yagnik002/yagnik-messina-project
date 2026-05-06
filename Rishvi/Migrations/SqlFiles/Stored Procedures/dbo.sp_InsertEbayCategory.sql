IF OBJECT_ID('sp_InsertEbayCategory', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_InsertEbayCategory
GO


CREATE PROCEDURE [dbo].[sp_InsertEbayCategory]    
@json nvarchar(max)    
AS    
BEGIN    
 SET NOCOUNT ON;    
  
 BEGIN TRY  
    
 Declare @temp_EbayCategory TABLE      
(    
 Gender nvarchar(max),    
 Category nvarchar(max),  
 EbayCategoryName nvarchar(max),  
 EbayCategoryCode nvarchar(max),  
 CreatedById uniqueidentifier  
)    
    
Insert Into @temp_EbayCategory   
 SELECT    
 Gender,    
 Category,  
 EbayCategoryName,  
 EbayCategoryCode,  
 CreatedById  
 FROM OPENJSON(@json)    
    WITH (    
 Gender nvarchar(max) '$.Gender',    
 Category nvarchar(max) '$.Category',  
 EbayCategoryName nvarchar(max) '$.EbayCategoryName',  
 EbayCategoryCode nvarchar(max) '$.EbayCategoryCode',  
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
 Select E.Gender,E.CreatedById 
 from @temp_EbayCategory as E   
 left join [LookUp] L on L.BrandName = E.Gender And L.LookUpMasterId = 22  
 where L.Id is null  
 group by E.Gender,E.CreatedById 
 ) as temp
  
  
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
	Select E.Category,E.CreatedById 
	 from @temp_EbayCategory as E   
	 left join [LookUp] L on L.BrandName = E.Category And L.LookUpMasterId = 2  
	 where L.Id is null  
	 Group by E.Category,E.CreatedById 
) as temp

      
    
 insert into [dbo].[EbayCategory](    
 Id,  
 GenderId,    
 CategoryId,  
 EbayCategoryName,  
 EbayCategoryCode,  
 IsActive,  
 CreatedById,  
 CreatedAt,  
 UpdatedAt  
 )    
 select    
 NEWID(),  
 (Select Top 1 Id from [LookUp] L where L.BrandName = E.Gender And L.LookUpMasterId = 22),    
 (Select Top 1 Id from [LookUp] L where L.BrandName = E.Category And L.LookUpMasterId = 2),  
 E.EbayCategoryName,  
 E.EbayCategoryCode,  
 1,  
 E.CreatedById,  
 getdate(),  
 getdate()  
 from @temp_EbayCategory as E    
 left join [dbo].[EbayCategory] as EE on EE.GenderId = (Select Top 1 Id from [LookUp] L where L.BrandName = E.Gender And L.LookUpMasterId = 22)   
 And EE.EbayCategoryName = E.EbayCategoryName   
 And EE.EbayCategoryCode = E.EbayCategoryCode  
 And EE.CategoryId = (Select Top 1 Id from [LookUp] L where L.BrandName = E.Category And L.LookUpMasterId = 2)    
 where EE.Id is null    
  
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