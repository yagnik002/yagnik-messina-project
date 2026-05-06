IF OBJECT_ID('sp_InsertDescriptionLabel', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_InsertDescriptionLabel
GO

CREATE PROCEDURE [dbo].[sp_InsertDescriptionLabel]    
@json nvarchar(max)    
AS    
BEGIN    
 SET NOCOUNT ON;    
  
 BEGIN TRY  
    
Declare @temp_DescriptionLabel TABLE      
(    
 DescriptionLabelName nvarchar(max),
 Size nvarchar(max),
 SizeId uniqueidentifier NULL,
 CreatedById uniqueidentifier  
)    
    
Insert Into @temp_DescriptionLabel(
 DescriptionLabelName,
 Size,
 CreatedById      
)   
 SELECT    
 DescriptionLabelName,
 Size,
 CreatedById  
 FROM OPENJSON(@json)    
 WITH (    
	DescriptionLabelName nvarchar(max) '$.DescriptionLabelName',
    Size nvarchar(max) '$.Size',
	CreatedById uniqueidentifier '$.CreatedById'  
 ) AS jsonValues

-- Update the temp table with matching SizeId (if found)
 UPDATE t
 SET SizeId = s.Id
    FROM @temp_DescriptionLabel t
    INNER JOIN [dbo].[Size] s ON s.SizeName = t.Size
 WHERE t.Size IS NOT NULL AND LTRIM(RTRIM(t.Size)) <> '';
    
 insert into [dbo].[DescriptionLabel](    
 Id,  
 DescriptionLabelName,
 SizeId,
 IsActive,  
 CreatedById,  
 CreatedAt,  
 UpdatedAt  
 )    
 select    
 NEWID(),  
 E.DescriptionLabelName,
 E.SizeId,
 1,  
 E.CreatedById,  
 getdate(),  
 getdate()  
 from @temp_DescriptionLabel as E    
 left join [dbo].[DescriptionLabel] as EF on EF.DescriptionLabelName = E.DescriptionLabelName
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