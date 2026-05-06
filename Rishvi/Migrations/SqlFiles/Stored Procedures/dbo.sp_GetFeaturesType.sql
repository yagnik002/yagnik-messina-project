IF OBJECT_ID('sp_GetFeaturesType', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetFeaturesType
GO


CREATE PROCEDURE [dbo].[sp_GetFeaturesType]
AS
BEGIN
   --FT.Id,
   Select LG.BrandName as Gender, LU.BrandName as Category,EC.EbayCategoryName as EbayCategory,FeatureName as FeaturesName from FeaturesType as FT
      Inner Join LookUp as LU on LU.Id=FT.CategoryId
	  Inner Join LookUp as LG on LG.Id=FT.GenderId
	  Inner Join EbayCategory as EC on EC.Id=FT.EbayCategoryId

END
