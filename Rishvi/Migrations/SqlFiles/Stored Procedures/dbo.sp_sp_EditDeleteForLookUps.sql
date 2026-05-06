CREATE OR ALTER  PROCEDURE [dbo].[sp_EditDeleteForLookUps] @id uniqueidentifier, @deleteId uniqueidentifier AS BEGIN       
    
  UPDATE ebaycategory  
   SET    categoryid = @id  
   WHERE  categoryid = @deleteId  
   UPDATE ebaycategory  
   SET    genderid = @id  
   WHERE  genderid = @deleteId  
   UPDATE featurestype  
   SET    categoryid = @id  
   WHERE  categoryid = @deleteId  
   UPDATE featurestype  
   SET    genderid = @id  
   WHERE  genderid = @deleteId  
   UPDATE fabricsfitstype  
   SET    categoryid = @id  
   WHERE  categoryid = @deleteId update fabricsfitstype  
   SET    genderid = @id  
   WHERE  genderid = @deleteId  
   UPDATE itemtype  
   SET    categoryid = @id  
   WHERE  categoryid = @deleteId  
   UPDATE itemtype  
   SET    genderid = @id  
   WHERE  genderid = @deleteId  
   UPDATE size  
   SET    categoryid = @id  
   WHERE  categoryid = @deleteId  
   UPDATE size  
   SET    genderid = @id  
   WHERE  genderid = @deleteId  
   UPDATE brandlookuppercentage  
   SET    brandid = @id  
   WHERE  brandid = @deleteId  
   UPDATE categorywisecategoryoption  
   SET    categoryid = @id  
   WHERE  categoryid = @deleteId  
   UPDATE studioform  
   SET    categoryid = @id  
   WHERE  categoryid = @deleteId  
   UPDATE studioform  
   SET    genderid = @id  
   WHERE  genderid = @deleteId  
   UPDATE studioform  
   SET    studioid = @id  
   WHERE  studioid = @deleteId  
   UPDATE studioForm  
   SET    conditionid = @id  
   WHERE  conditionid = @deleteId  
   UPDATE studioForm  
   SET    brandid = @id  
   WHERE  brandid = @deleteId  

    UPDATE studioForm  
    SET    MaterialId = @id  
    WHERE  MaterialId = @deleteId 

	 UPDATE StudioFormAssignedUser  
    SET    StudioId = @id  
    WHERE  StudioId = @deleteId 
	
	
    
   UPDATE databaseform  
   SET    categoryid = @id  
   WHERE  categoryid = @deleteId  
   UPDATE databaseform  
   SET    genderid = @id  
   WHERE  genderid = @deleteId  
   UPDATE databaseform  
   SET    brandid = @id  
   WHERE  brandid = @deleteId  
   UPDATE databaseform  
   SET    conditionid = @id  
   WHERE  conditionid = @deleteId  
   UPDATE databaseform  
   SET    styleid = @id  
   WHERE  styleid = @deleteId  
   UPDATE databaseform  
   SET    modelid = @id  
   WHERE  modelid = @deleteId  
   UPDATE databaseform  
   SET    colourid = @id  
   WHERE  colourid = @deleteId  
   UPDATE databaseform  
   SET    patternid = @id  
   WHERE  patternid = @deleteId  
   UPDATE databaseform  
   SET    materialid = @id  
   WHERE  materialid = @deleteId  
   UPDATE databaseform  
   SET    clouserid = @id  
   WHERE  clouserid = @deleteId  
   UPDATE databaseform  
   SET    fitid = @id  
   WHERE  fitid = @deleteId  
   UPDATE databaseform  
   SET    fabrictypeid = @id  
   WHERE  fabrictypeid = @deleteId  
   UPDATE databaseform  
   SET    necklineid = @id  
   WHERE  necklineid = @deleteId  
   UPDATE databaseform  
   SET    sleevelengthid = @id  
   WHERE  sleevelengthid = @deleteId  

   UPDATE DatabaseForm
	SET AccentsIds = REPLACE(AccentsIds, CAST(@deleteId AS NVARCHAR(36)), CAST(@id AS NVARCHAR(36)))
	WHERE AccentsIds LIKE '%'+ CAST(@deleteId AS NVARCHAR(36)) + '%' 

   DELETE  
   FROM   lookup  
   WHERE  id = @deleteId  
  END 