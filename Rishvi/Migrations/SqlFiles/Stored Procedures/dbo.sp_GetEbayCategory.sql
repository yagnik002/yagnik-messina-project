IF OBJECT_ID('sp_GetEbayCategory', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetEbayCategory
GO

CREATE PROCEDURE [dbo].[sp_GetEbayCategory]
AS
BEGIN
   -- EC.Id,
   Select LG.BrandName as Gender, LU.BrandName as Category, EC.EbayCategoryName, EC.EbayCategoryCode from EbayCategory as EC
   Inner Join LookUp as LU on LU.Id=EC.CategoryId
   Inner Join LookUp as LG on LG.Id = EC.GenderId
END