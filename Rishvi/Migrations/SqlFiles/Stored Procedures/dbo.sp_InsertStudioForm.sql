IF OBJECT_ID('sp_InsertStudioForm', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_InsertStudioForm
GO

CREATE PROCEDURE [dbo].[sp_InsertStudioForm]  
@json nvarchar(max)  
AS  
BEGIN  
 SET NOCOUNT ON;  

 BEGIN TRY
  
 Declare @temp_StudioForm TABLE    
(  
 StudioName nvarchar(max),
 SKU nvarchar(max),
 ConsignmentId nvarchar(max),
 UPC nvarchar(max),
 Quantity int,
 Gender nvarchar(max),  
 CategoryName nvarchar(max),
 ConditionName nvarchar(max),
 ConditionComment nvarchar(max),
 CreatedById uniqueidentifier
)  
  
Insert Into @temp_StudioForm  
 SELECT  
 StudioName,
 SKU,
 ConsignmentId,
 UPC,
 Quantity,
 Gender,  
 CategoryName,
 ConditionName,
 ConditionComment,
 CreatedById
 FROM OPENJSON(@json)  
    WITH (  
 StudioName nvarchar(max) '$.StudioName', 
 SKU nvarchar(max) '$.SKU',
 ConsignmentId nvarchar(max) '$.ConsignmentId',
 UPC nvarchar(max) '$.UPC', 
 Quantity int '$.Quantity', 
 Gender nvarchar(max) '$.Gender',  
 CategoryName nvarchar(max) '$.CategoryName',
 ConditionName nvarchar(max) '$.ConditionName',
 ConditionComment nvarchar(max) '$.ConditionComment',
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
 (Select Top 1 Id from [LookUpMaster] L where L.Name = 'Studio'),
 S.StudioName,
 1,
 S.CreatedById,
 getdate(),
 getdate()
 from @temp_StudioForm as S 
 left join [LookUp] L on L.BrandName = S.StudioName And L.LookUpMasterId = 20
 where L.Id is null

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
 S.Gender,
 1,
 S.CreatedById,
 getdate(),
 getdate()
 from @temp_StudioForm as S 
 left join [LookUp] L on L.BrandName = S.Gender And L.LookUpMasterId = 22
 where L.Id is null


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
 S.CategoryName,
 1,
 S.CreatedById,
 getdate(),
 getdate()
 from @temp_StudioForm as S 
 left join [LookUp] L on L.BrandName = S.CategoryName And L.LookUpMasterId = 2
 where L.Id is null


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
 (Select Top 1 Id from [LookUpMaster] L where L.Name = 'Condition'),
 S.ConditionName,
 1,
 S.CreatedById,
 getdate(),
 getdate()
 from @temp_StudioForm as S 
 left join [LookUp] L on L.BrandName = S.ConditionName And L.LookUpMasterId = 21
 where L.Id is null


 insert into [dbo].[StudioForm](  
  Id,
  StudioId,
  UserId,
  SKU,
  ConsignmentId,
  UPC,
  Quantity,
  GenderId,
  CategoryId,
  ConditionId,
  ConditionComment,
  IsActive,
  CreatedById,
  CreatedAt,
  UpdatedAt,
  IsFetchedInDatabaseForm
 )  
 select  
 NEWID(),
 (Select Top 1 Id from [LookUp] L where L.BrandName = S.StudioName And L.LookUpMasterId = 20),
 S.CreatedById,
 S.SKU,
 S.ConsignmentId,
 S.UPC,
 S.Quantity,
 (Select Top 1 Id from [LookUp] L where L.BrandName = S.Gender And L.LookUpMasterId = 22),  
 (Select Top 1 Id from [LookUp] L where L.BrandName = S.CategoryName And L.LookUpMasterId = 2),
 (Select Top 1 Id from [LookUp] L where L.BrandName = S.ConditionName And L.LookUpMasterId = 21),
 S.ConditionComment,
 1,
 S.CreatedById,
 getdate(),
 getdate(),
 0
 from @temp_StudioForm as S  
 left join [dbo].[StudioForm] as SS on 
 SS.StudioId = (Select Top 1 Id from [LookUp] L where L.BrandName = S.StudioName And L.LookUpMasterId = 20) And
 SS.GenderId = (Select Top 1 Id from [LookUp] L where L.BrandName = S.Gender And L.LookUpMasterId = 22) And
 SS.CategoryId = (Select Top 1 Id from [LookUp] L where L.BrandName = S.CategoryName And L.LookUpMasterId = 2) And
 SS.ConditionId = (Select Top 1 Id from [LookUp] L where L.BrandName = S.ConditionName And L.LookUpMasterId = 21) And 
 SS.SKU = S.SKU And SS.ConsignmentId = S.ConsignmentId And SS.UPC = S.UPC And SS.Quantity = S.Quantity
 And SS.ConditionComment = S.ConditionComment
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