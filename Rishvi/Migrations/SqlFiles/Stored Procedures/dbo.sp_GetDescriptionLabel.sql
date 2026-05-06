IF OBJECT_ID('sp_GetDescriptionLabel', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetDescriptionLabel
GO

CREATE PROCEDURE [dbo].[sp_GetDescriptionLabel]
AS
BEGIN
   Select DescriptionLabelName from DescriptionLabel
   Where IsActive = 1
END