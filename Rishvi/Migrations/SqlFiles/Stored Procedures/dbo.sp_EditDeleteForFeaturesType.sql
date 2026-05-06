CREATE  OR ALTER PROCEDURE [dbo].[sp_EditDeleteForFeaturesType] @id uniqueidentifier, @deleteId uniqueidentifier AS BEGIN     

update DatabaseForm set FeaturesTypeId = @id   
where FeaturesTypeId = @deleteId   delete from FeaturesType where id = @deleteId  END 