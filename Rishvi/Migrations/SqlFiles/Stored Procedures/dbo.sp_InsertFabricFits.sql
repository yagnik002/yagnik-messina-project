IF OBJECT_ID('sp_InsertFabricFits', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_InsertFabricFits
GO

CREATE PROCEDURE [dbo].[sp_InsertFabricFits]    
@json nvarchar(max)    
AS    
BEGIN    
 SET NOCOUNT ON;    
  
 BEGIN TRY  
    
 Declare @temp_FabricsFitsType TABLE      
(    
 Gender nvarchar(max),    
 Category nvarchar(max),  
 EbayCategory nvarchar(max),  
 TypeName nvarchar(max),  
 CreatedById uniqueidentifier  
)    
    
Insert Into @temp_FabricsFitsType    
 SELECT    
 Gender,    
 Category,  
 EbayCategory,  
 TypeName,  
 CreatedById  
 FROM OPENJSON(@json)    
    WITH (    
 Gender nvarchar(max) '$.Gender',    
 Category nvarchar(max) '$.Category',  
 EbayCategory nvarchar(max) '$.EbayCategory',  
 TypeName nvarchar(max) '$.TypeName',  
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
 Select F.Gender,F.CreatedById 
 from @temp_FabricsFitsType as F   
 left join [LookUp] L on L.BrandName = F.Gender and L.LookUpMasterId = 22  
 where L.Id is null  
 group by F.Gender,F.CreatedById 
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
 Select F.Category,F.CreatedById
 from @temp_FabricsFitsType as F   
 left join [LookUp] L on L.BrandName = F.Category and L.LookUpMasterId = 2  
 where L.Id is null
 Group by F.Category,F.CreatedById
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
 (Select Top 1 Id from [LookUp] L where L.BrandName = temp.Gender and L.LookUpMasterId = 22),    
 (Select Top 1 Id from [LookUp] L where L.BrandName = temp.Category and L.LookUpMasterId = 2),  
 temp.EbayCategory,  
 '',  
 1,  
 temp.CreatedById,  
 getdate(),  
 getdate()  
 from (
 Select F.Gender,F.Category,F.EbayCategory,F.CreatedById
 from @temp_FabricsFitsType as F    
 left join [dbo].[EbayCategory] as EE on EE.GenderId = (Select Top 1 Id from [LookUp] L where L.BrandName = F.Gender and L.LookUpMasterId = 22) And EE.EbayCategoryName = F.EbayCategory  
 And EE.CategoryId = (Select Top 1 Id from [LookUp] L where L.BrandName = F.Category and L.LookUpMasterId = 2)    
 where EE.Id is null   
 group by F.Gender,F.Category,F.EbayCategory,F.CreatedById
 ) as temp
    
    
 insert into [dbo].[FabricsFitsType](    
 Id,  
 GenderId,    
 CategoryId,  
 EbayCategoryId,  
 FabricsFitsName,  
 IsActive,  
 CreatedById,  
 CreatedAt,  
 UpdatedAt  
 )    
 select    
 NEWID(),  
 (Select Top 1 Id from [LookUp] L where L.BrandName = F.Gender and L.LookUpMasterId = 22),    
 (Select Top 1 Id from [LookUp] L where L.BrandName = F.Category and L.LookUpMasterId = 2),  
 (Select Top 1 Id from [EbayCategory] E where E.EbayCategoryName = F.EbayCategory  
        And E.CategoryId = (Select Top 1 Id from [LookUp] L where L.BrandName = F.Category  and L.LookUpMasterId = 2)  
        And E.GenderId = (Select Top 1 Id from [LookUp] L where L.BrandName = F.Gender  and L.LookUpMasterId = 22)),  
 F.TypeName,  
 1,  
 F.CreatedById,  
 getdate(),  
 getdate()  
 from @temp_FabricsFitsType as F    
 left join [dbo].[FabricsFitsType] as FF on FF.GenderId = (Select Top 1 Id from [LookUp] L where L.BrandName = F.Gender  and L.LookUpMasterId = 22) And FF.FabricsFitsName = F.TypeName  
 And FF.CategoryId = (Select Top 1 Id from [LookUp] L where L.BrandName = F.Category and L.LookUpMasterId = 2)    
 And FF.EbayCategoryId = (Select Top 1 Id from [EbayCategory] E where E.EbayCategoryName = F.EbayCategory  
        And E.CategoryId = (Select Top 1 Id from [LookUp] L where L.BrandName = F.Category and L.LookUpMasterId = 2)  
        And E.GenderId = (Select Top 1 Id from [LookUp] L where L.BrandName = F.Gender and L.LookUpMasterId = 22))  
 where FF.Id is null  
  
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
