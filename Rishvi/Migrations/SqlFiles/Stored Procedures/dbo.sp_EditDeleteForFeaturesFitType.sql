CREATE OR ALTER  PROCEDURE [dbo].[sp_EditDeleteForFeaturesFitType] @id uniqueidentifier, @deleteId uniqueidentifier AS BEGIN       

update DatabaseForm set FabricsFitsTypeId = @id     
where FabricsFitsTypeId = @deleteId   delete from FabricsFitsType where id = @deleteId  END 