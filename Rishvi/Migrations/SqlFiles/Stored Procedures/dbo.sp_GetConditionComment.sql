IF OBJECT_ID('sp_GetConditionComment', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetConditionComment
GO

CREATE PROCEDURE [dbo].[sp_GetConditionComment]
AS
BEGIN
   Select ConditionCommentName from ConditionComment
   Where IsActive = 1
END
