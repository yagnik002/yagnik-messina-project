Create OR ALTER  PROCEDURE [dbo].[sp_EditDeleteForMeasurementOption]   
  
 @deleteId uniqueidentifier   
  
AS BEGIN     
  
delete from StudioFormCategoryOptionDetail     
where CategoryOptionId = @deleteId    
  
delete from DatabaseFormCategoryOptionDetail    
where CategoryOptionId = @deleteId       
  
delete from CategoryOption where id = @deleteId    
  
END 