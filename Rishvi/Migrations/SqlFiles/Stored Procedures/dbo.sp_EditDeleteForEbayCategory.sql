CREATE OR ALTER  PROCEDURE [dbo].[sp_EditDeleteForEbayCategory] @id uniqueidentifier, @deleteId uniqueidentifier AS BEGIN     

update DatabaseForm set EbayCategoryId = @id   
where EbayCategoryId = @deleteId  update FeaturesType set EbayCategoryId = @id   
where EbayCategoryId = @deleteId  update FabricsFitsType set EbayCategoryId = @id   
where EbayCategoryId = @deleteId  update ItemType set EbayCategoryId = @id   
where EbayCategoryId = @deleteId   delete from EbayCategory where id = @deleteId  END 