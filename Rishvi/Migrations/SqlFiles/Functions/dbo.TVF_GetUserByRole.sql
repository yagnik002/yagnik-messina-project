IF OBJECT_ID('TVF_GetUserByRole', 'TF') IS NOT  NULL
	DROP FUNCTION dbo.[TVF_GetUserByRole]
GO
	CREATE FUNCTION [dbo].[TVF_GetUserByRole]
	(
		@RoleSystemSytemName nvarchar(50)
	)
	RETURNS @dtUser TABLE 
	(
		UserID	uniqueidentifier
	)
	AS
	BEGIN
		-- Fill the table variable with the rows for your result set
	
		INSERT INTO @dtUser
		SELECT	DISTINCT
				[dbo].[AdminUsersAdminRoles].[AdminUserId]
		FROM	[dbo].[AdminRole]
		
		INNER JOIN [dbo].[AdminUsersAdminRoles]
		ON		[dbo].[AdminUsersAdminRoles].[AdminRoleId] = [dbo].[AdminRole].[Id]
		AND		[dbo].[AdminRole].[SystemName] = @RoleSystemSytemName
		
		RETURN 
	END
