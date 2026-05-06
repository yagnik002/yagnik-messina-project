IF OBJECT_ID('sp_InsertLookUp', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_InsertLookUp
GO

CREATE PROCEDURE [dbo].[sp_InsertLookUp]  
@json nvarchar(max)  
AS  
BEGIN  
 SET NOCOUNT ON;  
 
 BEGIN TRY
 Declare @temp_Lookup TABLE    
(  
 LookUpMasterId int,  
 BrandName nvarchar(max),
 CreatedById uniqueidentifier
)  
  
Insert Into @temp_Lookup  
 SELECT  
 LookUpMasterId,  
 BrandName,
 CreatedById
 FROM OPENJSON(@json)  
    WITH (  
 LookUpMasterId int '$.LookUpMasterId',  
 BrandName nvarchar(max) '$.BrandName',
 CreatedById uniqueidentifier '$.CreatedById'
 ) AS jsonValues  
  
  
 insert into [dbo].[Lookup](  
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
 L.LookUpMasterId,  
 L.BrandName,
 1,
 L.CreatedById,
 getdate(),
 getdate()
 from @temp_Lookup as L  
 left join [dbo].[Lookup] as s on s.BrandName = L.BrandName and s.LookUpMasterId = L.LookUpMasterId
 where s.Id is null  
 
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