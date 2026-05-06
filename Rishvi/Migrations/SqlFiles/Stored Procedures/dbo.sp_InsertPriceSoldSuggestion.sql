IF OBJECT_ID('sp_InsertPriceSoldSuggestion', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_InsertPriceSoldSuggestion
GO

CREATE PROCEDURE [dbo].[sp_InsertPriceSoldSuggestion]  
@json nvarchar(max)  
AS  
BEGIN  
 SET NOCOUNT ON;  
  
 Declare @temp_PriceSold TABLE    
(  
 Brand nvarchar(max),  
 EbayCategory nvarchar(max),
 AvgPriceSold float,
 MinPriceSold float,
 MaxPriceSold float,
 Orders int,
 Soldunits int,
 TotalSalesValue float
)  
  
Insert Into @temp_PriceSold  
 SELECT  
 Brand,
 EbayCategory,
 AvgPriceSold,
 MinPriceSold,
 MaxPriceSold,
 Orders,
 Soldunits,
 TotalSalesValue
 FROM OPENJSON(@json)  
    WITH (  
 Brand nvarchar(max) '$.Brand',  
 EbayCategory nvarchar(max) '$.EbayCategory',
 AvgPriceSold float '$.AvgPriceSold',
 MinPriceSold float '$.MinPriceSold',
 MaxPriceSold float '$.MaxPriceSold',
 Orders int '$.Orders',
 Soldunits int '$.Soldunits',
 TotalSalesValue float '$.TotalSalesValue'
 ) AS jsonValues  
  

 update s  
 set  
 AvgPriceSold = t.AvgPriceSold, 
 MinPriceSold = t.MinPriceSold,
 MaxPriceSold = t.MaxPriceSold,
 Orders = t.Orders,
 Soldunits = t.Soldunits,
 TotalSalesValue = t.TotalSalesValue
 from @temp_PriceSold as t  
 inner join [dbo].[PriceSoldSuggestion] as s on s.Brand = t.Brand and s.EbayCategory = t.EbayCategory

  
 insert into [dbo].[PriceSoldSuggestion](  
 Id,
 Brand,
 EbayCategory,
 AvgPriceSold,
 AvgPriceRetail,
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
 t.AvgPriceSold,
 0,
 t.MinPriceSold,
 t.MaxPriceSold,
 t.Orders,
 t.Soldunits,
 t.TotalSalesValue
 from @temp_PriceSold as t  
 left join [dbo].[PriceSoldSuggestion] as s on s.Brand = t.Brand and s.EbayCategory = t.EbayCategory  
 where s.Id is null
   
END 