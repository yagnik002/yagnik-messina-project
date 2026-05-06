IF OBJECT_ID('sp_InsertPriceSuggestion', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_InsertPriceSuggestion
GO

CREATE PROCEDURE [dbo].[sp_InsertPriceSuggestion]      
@json nvarchar(max)      
AS      
BEGIN      
 SET NOCOUNT ON;      
    
 BEGIN TRY    
      
 Declare @temp_Size TABLE        
(      
 BrandName nvarchar(max),      
 Percentage nvarchar(max),
 CreatedById uniqueidentifier    
)      
      
Insert Into @temp_Size      
 SELECT      
 BrandName,      
 Percentage,
 CreatedById    
 FROM OPENJSON(@json)      
    WITH (      
 BrandName nvarchar(max) '$.BrandName',      
 Percentage nvarchar(max) '$.Percentage',      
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
 (Select Top 1 Id from [LookUpMaster] L where L.Name = 'Brands'),    
 BrandName,    
 1,    
 CreatedById,    
 getdate(),    
 getdate()    
 from (  
 Select S.BrandName,S.CreatedById  
 from @temp_Size as S     
 left join [LookUp] L on L.BrandName = S.BrandName And L.LookUpMasterId = 1 
 where L.Id is null    
 group by S.BrandName,S.CreatedById  
 )  
 as temp  
      
 insert into [dbo].[BrandLookupPercentage](      
 Id,    
 BrandId,      
 [Percentage],    
 IsActive,    
 CreatedById,    
 CreatedAt,    
 UpdatedAt    
 )      
 select      
 NEWID(),    
 (Select Top 1 Id from [LookUp] L where L.BrandName = S.BrandName And L.LookUpMasterId = 1),    
 S.Percentage,        
 1,    
 S.CreatedById,    
 getdate(),    
 getdate()    
 from @temp_Size as S      
 left join [dbo].[BrandLookupPercentage] as SS on SS.BrandId = (Select Top 1 Id from [LookUp] L where L.BrandName = S.BrandName And L.LookUpMasterId = 1)     
 --And SS.Percentage = S.Percentage
 where SS.Id is null  
 
 
 Update T
 Set T.[Percentage] = s.[Percentage]
 from [BrandLookupPercentage] as T
 Inner Join LookUp as LK on LK.Id = T.BrandId
 Inner Join @temp_Size as s on s.BrandName = LK.BrandName

    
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