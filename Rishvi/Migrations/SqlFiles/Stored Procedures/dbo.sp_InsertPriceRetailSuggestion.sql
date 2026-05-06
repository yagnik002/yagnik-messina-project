IF OBJECT_ID('sp_InsertPriceRetailSuggestion', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_InsertPriceRetailSuggestion
GO

Create PROCEDURE [dbo].[sp_InsertPriceRetailSuggestion]  
@json nvarchar(max)  
AS  
BEGIN  
 SET NOCOUNT ON;  
  
 Declare @temp_PriceRetail TABLE    
(  
 Brand nvarchar(max),  
 EbayCategory nvarchar(max),
 AvgPriceRetail float
)  
  
Insert Into @temp_PriceRetail  
 SELECT  
 Brand,
 EbayCategory,
 AvgPriceRetail
 FROM OPENJSON(@json)  
    WITH (  
 Brand nvarchar(max) '$.Brand',  
 EbayCategory nvarchar(max) '$.EbayCategory',
 AvgPriceRetail float '$.AvgPriceRetail'
 ) AS jsonValues  
  

 update s  
 set  
 AvgPriceRetail = t.AvgPriceRetail
 from @temp_PriceRetail as t  
 inner join [dbo].[PriceSoldSuggestion] as s on s.Brand = t.Brand and s.EbayCategory = t.EbayCategory

  
 insert into [dbo].[PriceSoldSuggestion](  
 Id,
 Brand,
 EbayCategory,
 AvgPriceRetail,
 AvgPriceSold,
 MinPriceSold,
 MaxPriceSold,
 Orders,
 Soldunits,
 TotalSalesValue
 )  
 select  
 NEWID(),
 t.Brand,
 t.EbayCategory,
 t.AvgPriceRetail,
 0, 
 0,
 0,
 0,
 0,
 0
 from @temp_PriceRetail as t  
 left join [dbo].[PriceSoldSuggestion] as s on s.Brand = t.Brand and s.EbayCategory = t.EbayCategory  
 where s.Id is null
   
END 