IF OBJECT_ID('GetPendingArchivedRecords', 'P') IS NOT NULL
    DROP PROCEDURE dbo.GetPendingArchivedRecords
GO


CREATE PROCEDURE GetPendingArchivedRecords
AS
BEGIN
	SELECT TOP 2500 TemplateId
	FROM dbo.EbayTemplates EB
	INNER JOIN dbo.ArchivedProducts AP ON EB.InventoryItemId = AP.StockItemId AND AP.IsSynced=0
END