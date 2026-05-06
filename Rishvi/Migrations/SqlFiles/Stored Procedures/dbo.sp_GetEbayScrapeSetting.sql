IF OBJECT_ID('sp_GetEbayScrapeSetting', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetEbayScrapeSetting
GO

CREATE PROCEDURE [dbo].[sp_GetEbayScrapeSetting]
AS
BEGIN
   Select ProductSearchText,NoOfRecordsSave from EbayScrapeSetting
   Where IsActive = 1
END