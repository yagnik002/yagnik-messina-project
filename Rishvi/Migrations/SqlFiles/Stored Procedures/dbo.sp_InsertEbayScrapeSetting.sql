IF OBJECT_ID('sp_InsertEbayScrapeSetting', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_InsertEbayScrapeSetting
GO

CREATE PROCEDURE [dbo].[sp_InsertEbayScrapeSetting]    
@json nvarchar(max)    
AS    
BEGIN    
 SET NOCOUNT ON;    
  
 BEGIN TRY  
    
 Declare @temp_EbayScrapeSetting TABLE      
(    
 ProductSearchText nvarchar(max),
 NoOfRecordsSave   int,
 CreatedById uniqueidentifier  
)    
    
Insert Into @temp_EbayScrapeSetting   
 SELECT    
 ProductSearchText,    
 NoOfRecordsSave,
 CreatedById  
 FROM OPENJSON(@json)    
 WITH (    
	ProductSearchText nvarchar(max) '$.ProductSearchText',
	NoOfRecordsSave int '$.NoOfRecordsSave',
	CreatedById uniqueidentifier '$.CreatedById'  
 ) AS jsonValues    
  
    
 insert into [dbo].[EbayScrapeSetting](    
 Id,  
 ProductSearchText,
 NoOfRecordsSave,
 IsActive,  
 CreatedById,  
 CreatedAt,  
 UpdatedAt  
 )    
 select    
 NEWID(),  
 E.ProductSearchText,  
 E.NoOfRecordsSave,
 1,  
 E.CreatedById,  
 getdate(),  
 getdate()  
 from @temp_EbayScrapeSetting as E    
 left join [dbo].[EbayScrapeSetting] as EF on EF.ProductSearchText = E.ProductSearchText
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
