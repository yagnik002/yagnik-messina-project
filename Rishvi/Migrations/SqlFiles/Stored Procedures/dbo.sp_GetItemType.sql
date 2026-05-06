IF OBJECT_ID('sp_GetItemType', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetItemType
GO


CREATE PROCEDURE [dbo].[sp_GetItemType]
AS
BEGIN
    -- FT.Id,
    Select LG.BrandName as Gender, LU.BrandName as Category,EC.EbayCategoryName EbayCategory,ItemName from ItemType as FT
      Inner Join LookUp as LU on LU.Id = FT.CategoryId
	  Inner Join LookUp as LG on LG.Id = FT.GenderId
	  Inner Join EbayCategory as EC on EC.Id = FT.EbayCategoryId
END