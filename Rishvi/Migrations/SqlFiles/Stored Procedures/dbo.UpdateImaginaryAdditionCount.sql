IF OBJECT_ID('UpdateImaginaryAdditionCount', 'P') IS NOT NULL
    DROP PROCEDURE dbo.UpdateImaginaryAdditionCount
GO

CREATE PROCEDURE UpdateImaginaryAdditionCount 
	@dbFormIds AS XML
AS
BEGIN
	UPDATE DF
	SET [NoOfImaginaryImageSent] = 4
	FROM DatabaseForm DF
	INNER JOIN @dbFormIds.nodes('/DataList')  C(Cou)  ON  C.Cou.value('(dbFormsIds/text())[1]', 'nvarchar(100)') = DF.Id
END
