IF OBJECT_ID('sp_GetSizes', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetSizes
GO

CREATE PROCEDURE [dbo].[sp_GetSizes]
AS
BEGIN
   -- SI.Id,
   Select LG.BrandName as Gender, LU.BrandName as Category, SI.SizeName, SI.SizeTitle from Size as SI
   Inner Join LookUp as LU on LU.Id = SI.CategoryId
   Inner Join LookUp as LG on LG.Id = SI.GenderId
END