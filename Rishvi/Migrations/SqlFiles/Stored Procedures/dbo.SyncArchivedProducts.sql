IF OBJECT_ID('SyncArchivedProducts', 'P') IS NOT NULL
    DROP PROCEDURE dbo.SyncArchivedProducts
GO

/*
DECLARE @ArchivedProducts AS NVARCHAR(MAX)
SET @ArchivedProducts = '[{"pkStockItemID":"5bd5660a-b484-4851-98d0-fffff8cfcfd1","ItemNumber":"EN300720001","StockItemIntId":"203383","ItemTitle":"MASSIMO DUTTI Womens Jeans US 10 W32 L29 Blue Cotton Skinny"},{"pkStockItemID":"e430c0bd-b94f-4323-88db-fffff4a16beb","ItemNumber":"FB250522008","StockItemIntId":"396619","ItemTitle":"VINTAGE Mens Leather Jacket IT 48 Medium Black Leather"},{"pkStockItemID":"e8b77ea6-6154-430c-8884-ffffce7c5acd","ItemNumber":"LD240822001","StockItemIntId":"433647","ItemTitle":"HOLLISTER Womens Top Long Sleeve UK 10 Small Khaki Viscose"}]'
EXEC SyncArchivedProducts @ArchivedProducts
*/
CREATE PROCEDURE SyncArchivedProducts
	@ArchivedProducts AS NVARCHAR(MAX)

AS
BEGIN
	UPDATE AP
	SET		AP.ItemTitle = TE.ItemTitle,
			AP.ItemNumber = TE.ItemNumber,
			AP.UpdatedAt = GETDATE()
	FROM (
			SELECT 	pkStockItemID,
					ItemNumber,
					ItemTitle
			FROM OPENJSON(@ArchivedProducts) 
			WITH (
				pkStockItemID nvarchar(100) '$.pkStockItemID',
				ItemNumber nvarchar(100) '$.ItemNumber',
				ItemTitle nvarchar(500) '$.ItemTitle'
			) 
	) AS TE
	INNER JOIN ArchivedProducts AP ON AP.StockItemId= TE.pkStockItemID

	INSERT INTO ArchivedProducts(
				Id,
				[StockItemId],
				[ItemNumber],
				[ItemTitle],
				CreatedAt
			)
	SELECT NEWID(),
			pkStockItemID,
			TE.ItemNumber,
			TE.ItemTitle,
			GETDATE()
		FROM OPENJSON(@ArchivedProducts) 
		WITH (
			pkStockItemID nvarchar(100) '$.pkStockItemID',
			ItemNumber nvarchar(100) '$.ItemNumber',
			ItemTitle nvarchar(500) '$.ItemTitle'
		) AS TE
	LEFT JOIN ArchivedProducts AP ON TE.pkStockItemID = AP.StockItemId 
	WHERE AP.Id IS NULL


	UPDATE ET
	SET [IsDeleted]=1,
		[DeletedAt]=  GETDATE()
	FROM EbayTemplates ET
	INNER JOIN (
			SELECT 	pkStockItemID
			FROM OPENJSON(@ArchivedProducts) 
			WITH (
				pkStockItemID nvarchar(100) '$.pkStockItemID'
			) 
	) AS TE ON ET.InventoryItemId = TE.pkStockItemID


	SELECT [TemplateId]
	FROM EbayTemplates ET
	INNER JOIN (
			SELECT 	pkStockItemID
			FROM OPENJSON(@ArchivedProducts) 
			WITH (
				pkStockItemID nvarchar(100) '$.pkStockItemID'
			) 
	) AS TE ON ET.InventoryItemId = TE.pkStockItemID


END