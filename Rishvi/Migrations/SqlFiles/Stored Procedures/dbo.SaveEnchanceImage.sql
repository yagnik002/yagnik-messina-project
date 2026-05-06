IF OBJECT_ID('SaveEnchanceImage', 'P') IS NOT NULL
    DROP PROCEDURE dbo.SaveEnchanceImage
GO

CREATE PROCEDURE [dbo].[SaveEnchanceImage]
	@Image1 AS NVARCHAR(500),
	@ImageName1 AS NVARCHAR(500),
	@DatabaseFormId AS NVARCHAR(100),
	@CreatedById AS NVARCHAR(500),
    @SourceImageName AS NVARCHAR(500) = NULL,
    @SourceImageLink AS NVARCHAR(500) = NULL
AS
BEGIN
	INSERT INTO DatabaseFormImages(DatabaseFormId, ImageLink, DatabaseFormImagesType, CreatedById, CreatedAt,  ImageName, IsSKUReference, SourceImageName, SourceImageLink)
	SELECT @DatabaseFormId, @Image1, 5, @CreatedById, GETUTCDATE(), @ImageName1, 0, @SourceImageName, @SourceImageLink
END