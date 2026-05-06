IF OBJECT_ID('sp_fetchDataFromStudio', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_fetchDataFromStudio
GO

CREATE Procedure sp_fetchDataFromStudio    
(    
 @loggedInUserId UniqueIdentifier,    
 @isAdministrator Bit    
)    
AS        
   BEGIN        
    DECLARE @CNT INT        
    SELECT @CNT=Count(*)        
    FROM   adminusermappings        
    WHERE  parentuserid=@loggedInUserId create TABLE #tempmappeduser (userid uniqueidentifier)        
    IF(@CNT = 0)        
    BEGIN        
      INSERT INTO #tempmappeduser VALUES        
                  (        
                              @loggedInUserId        
                  )        
    END        
    ELSE        
    BEGIN        
      INSERT INTO #tempmappeduser        
                  (        
                              userid        
                  )        
      SELECT userid        
      FROM   (        
                    SELECT userid        
                    FROM   adminusermappings        
                    WHERE  parentuserid=@loggedInUserId        
                    UNION        
                    SELECT @loggedInUserId AS userid ) AS temp        
    END        
    SELECT *        
    INTO   #tempstudioform        
    FROM   (        
                      SELECT     sf.*,        
                                 lu.brandname,
                                 gender.BrandName AS Gender,
                                 brand.BrandName AS Brand,
                                 material.BrandName AS Material        
                      FROM       studioform as sf        
                      INNER JOIN lookup      AS lu        
                      ON         lu.id=sf.studioid
                      -- Left join with lookup table (gender)
                      LEFT JOIN LookUp AS gender
                      ON gender.Id = sf.GenderId
                      -- Left join with lookup table (brand)
                      LEFT JOIN LookUp AS brand
                      ON brand.Id = sf.BrandId
                      -- Left join with lookup table (material)
                      LEFT JOIN LookUp AS material
                      ON material.Id = sf.MaterialId

                      WHERE      sf.isfetchedindatabaseform = 0        
                      AND        sf.isdelete=0        
                      AND        sf.isarchive = 0        
                      AND        ((        
                                                       @isAdministrator= 0        
                                            AND        sf.createdbyid IN        
                                                       (        
                                                              SELECT userid        
                                                              FROM   #tempmappeduser))        
                                 OR         1=1) ) AS temp        
    DECLARE @cntStudio INT        
    SELECT @cntStudio=Count(*)        
    FROM   #tempstudioform        
    IF(@cntStudio > 0)        
    BEGIN        
      INSERT INTO databaseform        
                  (        
                              studioformid,        
                              userid,        
                              databaseformtitle ,        
                              sku ,        
                              genderid ,        
                              categoryid,        
         BrandId,        
         MaterialId,        
         OtherMaterial,        
            
   DescriptionLabel,      
                              conditionid ,        
                              additionalconditionremark ,        
                              consignmentid ,        
                              upc ,        
                              quantity,        
                              rrp ,        
                              notes,        
                              databaseformstatus ,        
                              createdbyid ,        
                              createdat,        
                               LabelSizeDifferFromMeasurmentAndFit,    
                              vintage,        
                              isreview,        
                              isimporttolinnworks,        
                              isactive,  
         ConditionCommentIds,  
         DescriptionLabelIds,  
         NotesIds ,
		 TagsIds,
		 Tag
                  )        
      SELECT id,        
             userid,
             -- Concatenate the brand, gender, and material for database form title (default), if they are not present use the brand name (studio name)        
             CASE 
                     WHEN COALESCE(Brand, '') = '' AND COALESCE(Gender, '') = '' AND COALESCE(Material, '') = '' 
                     THEN brandName 
                     ELSE TRIM(CONCAT(UPPER(COALESCE(Brand, '')), ' ', COALESCE(Gender, ''), ' ', COALESCE(Material, '')))
              END AS databaseformtitle,        
             sku,        
             genderid,        
             categoryid,        
    BrandId,        
         MaterialId,        
         OtherMaterial,        
             
   DescriptionLabel,      
             conditionid,        
             conditioncomment,        
             consignmentid,        
             upc,        
             quantity,        
             rrp,        
             notes,        
             0,        
             createdbyid,        
             createdat,        
                 
    0,0,0,0,1,  
 ConditionCommentIds,  
         DescriptionLabelIds,  
         NotesIds,
		 TagsIds,
		 Tag
      FROM   #tempstudioform        
      INSERT INTO databaseformcategoryoptiondetail        
                  (        
                              databaseformid,        
   categoryoptionid,        
                              categoryoptionvalue,        
                              createdbyid,        
                              createdat,        
                              updatedat        
                  )        
      SELECT     df.id,        
                 sco.categoryoptionid,        
                 sco.categoryoptionvalue,        
                 @loggedInUserId,        
                 Getdate(),        
                 Getdate()        
      FROM       studioformcategoryoptiondetail AS sco        
      INNER JOIN databaseform                   AS df        
      ON         df.studioformid = sco.studioformid        
      WHERE      sco.studioformid IN        
                 (        
                        SELECT id        
                        FROM   #tempstudioform)        
      ORDER BY   sco.studioformid        
      UPDATE studioform        
      SET    isfetchedindatabaseform=1        
      WHERE  id IN        
             (        
                    SELECT id        
                    FROM   #tempstudioform)        
      SELECT id        
      FROM   databaseform        
      WHERE  studioformid IN        
             (        
                    SELECT id        
                    FROM   #tempstudioform)        
    END        
  END 