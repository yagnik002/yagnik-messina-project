CREATE OR ALTER  PROCEDURE [dbo].[sp_EditDeleteForItemType] @id uniqueidentifier, @deleteId uniqueidentifier AS BEGIN       

update DatabaseForm set ItemTypeId = @id     
where ItemTypeId = @deleteId   delete from ItemType where id = @deleteId  END 