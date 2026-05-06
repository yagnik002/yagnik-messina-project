IF OBJECT_ID('sp_GetLookUps', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetLookUps
GO

CREATE PROCEDURE [dbo].[sp_GetLookUps]
(
   @LookUpMasterId int
)
AS
BEGIN
   -- Id,
   Select BrandName from LookUp where LookUpMasterId=@LookUpMasterId
END
