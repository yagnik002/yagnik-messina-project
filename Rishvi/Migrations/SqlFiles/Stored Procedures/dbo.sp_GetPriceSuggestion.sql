IF OBJECT_ID('sp_GetPriceSuggestion', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetPriceSuggestion
GO

CREATE PROCEDURE [dbo].[sp_GetPriceSuggestion]  
AS  
BEGIN  
   -- SI.Id,  
   Select BR.BrandName as BrandName, BLP.Percentage 
   from brandLookupPercentage as BLP
   Inner Join LookUp as BR on BR.Id =BLP.BrandId   
   
END 