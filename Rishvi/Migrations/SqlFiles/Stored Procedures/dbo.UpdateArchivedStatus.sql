IF OBJECT_ID('UpdateArchivedStatus', 'P') IS NOT NULL
    DROP PROCEDURE dbo.UpdateArchivedStatus
GO


CREATE PROCEDURE UpdateArchivedStatus
	@ArchivedProducts AS NVARCHAR(MAX)

AS
BEGIN
	UPDATE AP
	SET		AP.[IsSynced] = 1,
			AP.[SyncedAt] = GETDATE()
	FROM (
			SELECT 	TemplateId
			FROM OPENJSON(@ArchivedProducts) 
			WITH (
				TemplateId nvarchar(100) '$.TemplateId'
			) 
	) AS TE
	INNER JOIN ArchivedProducts AP ON AP.StockItemId IN (
		SELECT InventoryItemId
		FROM [dbo].[EbayTemplates] ET
		WHERE TE.TemplateId= ET.[TemplateId]
	)
END