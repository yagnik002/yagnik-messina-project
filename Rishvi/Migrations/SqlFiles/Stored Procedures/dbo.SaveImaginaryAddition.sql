IF OBJECT_ID('SaveImaginaryAddition', 'P') IS NOT NULL
    DROP PROCEDURE dbo.SaveImaginaryAddition
GO

CREATE PROCEDURE SaveImaginaryAddition
	@Image1 AS NVARCHAR(500),
	@ImageName1 AS NVARCHAR(500),
	@Image2 AS NVARCHAR(500),
	@ImageName2 AS NVARCHAR(500),
	@DatabaseFormId AS NVARCHAR(100),
	@CreatedById AS NVARCHAR(500)
AS
BEGIN
	INSERT INTO DatabaseFormImages(DatabaseFormId, ImageLink, DatabaseFormImagesType, CreatedById, CreatedAt,  ImageName, IsSKUReference)
	SELECT @DatabaseFormId, @Image1, 3, @CreatedById, GETUTCDATE(), @ImageName1, 'FALSE'

	INSERT INTO DatabaseFormImages(DatabaseFormId, ImageLink, DatabaseFormImagesType, CreatedById, CreatedAt,  ImageName, IsSKUReference)
	SELECT @DatabaseFormId, @Image2, 3, @CreatedById, GETUTCDATE(), @ImageName2, 'FALSE'

	UPDATE DatabaseForm
	SET [NoOfImaginaryImageGenerated] = [NoOfImaginaryImageGenerated] + 2
	WHERE Id=@DatabaseFormId
END
