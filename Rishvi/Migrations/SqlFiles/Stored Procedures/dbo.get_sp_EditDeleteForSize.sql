CREATE OR ALTER   PROCEDURE [dbo].[sp_EditDeleteForSize] @id uniqueidentifier, @deleteId uniqueidentifier AS BEGIN       
update DatabaseForm set SizeId = @id     
where SizeId = @deleteId     
delete from Size where id = @deleteId  END 