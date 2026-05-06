IF OBJECT_ID('sp_GetDatabaseForm', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetDatabaseForm
GO


/****** Object:  StoredProcedure [dbo].[sp_GetDatabaseForm]    Script Date: 07-06-2025 20:02:37 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--exec sp_GetDatabaseForm '987a8608-0b96-451f-86f4-36e8bb65cf55','627bcec8-5d3c-4acf-bd28-d7c0a144bb58','2025-5-22','917ac9f4-0c70-4c96-9c76-27d98659f4c2'                              
--exec sp_GetDatabaseForm '917ac9f4-0c70-4c96-9c76-27d98659f4c2','237fb254-027a-45a9-9da4-28c19d87680d','2022-12-14'                              
--exec sp_GetDatabaseForm '7e2b18c0-2844-4158-af19-900ef202c080','cf15bfad-373b-4b43-8466-812fe6185d22','2023-1-11'                               
--exec sp_GetDatabaseForm '5337b738-7e49-49b9-a2d5-9f66ecdbd477','87a89a87-65d0-4d30-a995-139fb7f69bec','2023-1-28','917ac9f4-0c70-4c96-9c76-27d98659f4c2'                               
--exec sp_GetDatabaseForm 'a91780d7-9eb4-4813-9f0c-891371a70d47','237fb254-027a-45a9-9da4-28c19d87680d','2023-3-23','a91780d7-9eb4-4813-9f0c-891371a70d47'                                                                                  
CREATE PROCEDURE [dbo].[sp_GetDatabaseForm]                                                
(                                              
@userId uniqueidentifier,                                              
@studioId uniqueidentifier,                                              
@date VarChar(100),                        
@exportedByUserId uniqueidentifier                          
)                                              
AS                                                
BEGIN                                                
        BEGIN TRY                                      
   DECLARE @cols NVARCHAR(2000)                                                 
 SELECT @cols = STUFF(( SELECT DISTINCT TOP 100 PERCENT                                                 
 '],[' + t2.CategoryOptionName                                                 
 FROM CategoryOption AS t2                                                 
 ORDER BY '],[' + t2.CategoryOptionName                                              
 FOR XML PATH('')                                                 
 ), 1, 2, '') + ']'                                           
--Select @cols                                        
DECLARE @SQLQuery NVARCHAR(MAX)                                              
                                         
IF(ISNULL(@cols,'')='')                                        
BEGIN                                         
 SET @SQLQuery = 'Select * into temp_CategoryOption from (SELECT ''00000000-0000-0000-0000-000000000000'' as databaseFormId ) as t'        
 EXEC sp_executesql @SQLQuery                                           
END                           
ELSE                                        
BEGIN            
                 
 SET @SQLQuery =                                              
 'Select * into temp_CategoryOption from (SELECT databaseFormId ,'+ @cols +'                                              
                                   
 FROM                                              
 (                                              
 SELECT DFC.databaseFormId, CO.CategoryOptionName, DFC.CategoryOptionValue as CategoryOptionValue                                              
 from DatabaseFormCategoryOptionDetail as DFC                                        
 full JOin CategoryOption as CO on CO.Id=DFC.CategoryOptionId                                              
 ) AS tbl                                              
 PIVOT                                               
 ( MAX(CategoryOptionValue)                                              
 FOR CategoryOptionName IN (' + @cols + ') ) AS pvt) as temp'                                              
 EXEC sp_executesql @SQLQuery                                                    
 --Select @SQLQuery                                                    
 END                                        
 --Select  * from temp_CategoryOption                                        
 --drop table  temp_CategoryOption                                             
                                               
-------------------------Database Form Image-----------------------------                                        
                                        
Select * into #tempDataImage from (                            
Select 1 as SrNo,'Image1' as ImageColumn                            
Union Select 2 as SrNo,'Image2' as ImageColumn                            
Union Select 3 as SrNo,'Image3' as ImageColumn                            
Union Select 4 as SrNo,'Image4' as ImageColumn                            
Union Select 5 as SrNo,'Image5' as ImageColumn                            
Union Select 6 as SrNo,'Image6' as ImageColumn                            
Union Select 7 as SrNo,'Image7' as ImageColumn                            
Union Select 8 as SrNo,'Image8' as ImageColumn                            
Union Select 9 as SrNo,'Image9' as ImageColumn                            
Union Select 10 as SrNo,'Image10'  as ImageColumn) as temp                            
                            
Select * into #tempTenImages from(                            
Select t2.*,DF.Id from DatabaseForm as DF                            
Inner Join StudioForm as SF on SF.Id=DF.StudioFormId                              
cross Join #tempDataImage as t2                            
Where DF.UserId=@userId And SF.StudioId=@studioId                                              
And Convert(date,DF.CreatedAt)=Convert(date,@date) And DF.IsDelete=0  
-- Exclude Moved to collect items  
AND DF.IsMovedToCollectItems = 0  
)as tempImage                            
                            
Select * into #tempImages from (                            
 Select t1.SrNo,t1.ImageColumn,t1.Id as databaseFormId,t2.ImageLink                             
 from #tempTenImages as t1                            
 left Join (                            
  Select TOP 1000000 'Image' + Convert(varchar(20),SrNo) as ImageColumn,SrNo,databaseFormId,ImageLink,    
 CASE WHEN SrNo < 7 AND ImageLink NOT LIKE '%_Part_%' THEN 1  WHEN ImageLink  LIKE '%_Part_%' THEN 3 ELSE SrNo END AS OrderCol   
  from (                                        
   Select * from ( SELECT ROW_NUMBER()                                         
   OVER (Partition by databaseFormId Order by
    CASE WHEN ImageName LIKE '%[_]enhance%' THEN 0 ELSE 1 END,
    ImageName) SrNo,                                        
   databaseFormId,ImageLink                                         
   from DatabaseFormImages as DFI                                        
   Inner Join DatabaseForm as DF on DF.Id=DFI.databaseFormId                                        
   Inner Join StudioForm as SF on SF.Id=DF.StudioFormId                                        
   Where DF.UserId=@userId And SF.StudioId=@studioId And DFI.IsSKUReference=0                                            
    And Convert(date,DF.CreatedAt)=Convert(date,@date) And DF.IsDelete=0        
    AND DF.IsMovedToCollectItems = 0  
    ) as t             
    where SrNO<=10                                      
  ) as temp                                 
 ) as t2 on t2.SrNo=t1.SrNo AND  t2.ImageColumn=t1.ImageColumn AND t2.databaseFormId=t1.Id                            
) as t3                            
                                        
 DECLARE @ImageCols AS NVARCHAR(MAX)           
 Declare @imageQuery  AS NVARCHAR(MAX)                                    
                                        
 select @ImageCols = STUFF((SELECT ',' + QUOTENAME(ImageColumn)                                         
      from #tempImages                                        
    group by ImageColumn,SrNo                                        
      order by SrNo                                        
    FOR XML PATH(''), TYPE                                        
    ).value('.', 'NVARCHAR(MAX)')                                         
  ,1,1,'')                                        
                                        
 IF(ISNULL(@ImageCols,'')='')                                        
 BEGIN                                         
  SET @imageQuery = 'Select * into temp_DatabaseFormImage from (SELECT ''00000000-0000-0000-0000-000000000000'' as databaseFormId_1 ) as t'                                        
  EXEC sp_executesql @imageQuery                                           
 END                                        
 ELSE                                        
 BEGIN                                        
 set @imageQuery = N'Select * into temp_DatabaseFormImage from (SELECT databaseFormId as databaseFormId_1,' + @ImageCols + N' from                                         
     (                                        
     select ImageLink, ImageColumn,databaseFormId                                        
     from #tempImages                                        
     GROUP BY databaseFormId,ImageColumn,ImageLink                                        
    ) x                                       
    pivot                                         
    (                                        
     max(ImageLink)                         
     for ImageColumn in (' + @ImageCols + N')                                        
    ) p ) as temp'                                        
                                        
 exec sp_executesql @imageQuery;                                        
 END                                        
     --SELECT * FROM temp_DatabaseFormImage                                   
----------------------------------------------------------------------------------                                        
                                        
       -------------------ACCENTS--------------                                              
 Select * into #tempAccents from(                                              
 Select temp.databaseFormId,Lu.BrandName from (                                              
  SELECT DF.ID AS databaseFormId,value                                               
  FROM DatabaseForm as DF                                   
  Inner JOin StudioForm as SF on SF.Id = DF.StudioFormId                                               
  CROSS APPLY STRING_SPLIT(case When DF.AccentsIds= '' then null else DF.AccentsIds end, ',')                                              
  where DF.UserId=@userId And SF.StudioId=@studioId                                              
  And Convert(date,DF.CreatedAt)=Convert(date,@date)                                              
 ) as temp                              
 Inner Join LookUp as LU on LU.Id=temp.value                                              
 ) as tempAccents                                              
          --SELECT * FROM #tempAccents                                   
     -------------------ACCENTS--------------                                              
                                              
     -------------------Features--------------                         
 Select * into #tempFeatures from(                                              
 Select temp.databaseFormId,Lu.BrandName from (                                              
  SELECT DF.ID AS databaseFormId,value                                               
  FROM DatabaseForm as DF                                              
  Inner JOin StudioForm as SF on SF.Id = DF.StudioFormId                                               
  CROSS APPLY STRING_SPLIT(case When DF.FeaturesIds= '' then null else DF.FeaturesIds end, ',')              
  where DF.UserId=@userId And SF.StudioId=@studioId                                             
  And Convert(date,DF.CreatedAt)=Convert(date,@date)                                              
 ) as temp                                              
 Inner Join LookUp as LU on LU.Id=temp.value                     
 ) as tempAccents                                              
        --SELECT * FROM #tempFeatures                                      
     -------------------Features--------------              
        
   -------------------Notes--------------                                              
 Select * into #tempNotes from(                                              
 Select temp.databaseFormId,Lu.NoteName from (                                              
  SELECT DF.ID AS databaseFormId        
  ,TRY_CAST(value AS UNIQUEIDENTIFIER) AS value                                               
  FROM DatabaseForm as DF                                              
  Inner JOin StudioForm as SF on SF.Id = DF.StudioFormId                                               
  CROSS APPLY STRING_SPLIT(case When DF.NotesIds= '' then null else DF.NotesIds end, ',')                                              
  where DF.UserId=@userId And SF.StudioId=@studioId                                              
  And Convert(date,DF.CreatedAt)=Convert(date,@date)                                              
 ) as temp                                              
 Inner Join Notes as LU on LU.Id=temp.value                     
 ) as tempnote                                              
                 --SELECT * FROM #tempNotes                            
     -------------------Notes--------------          
        
     -------------------Tags--------------                                              
 Select * into #tempTags from(                                              
 Select temp.databaseFormId,Lu.tagsname from (                                              
  SELECT DF.ID AS databaseFormId        
  ,TRY_CAST(value AS UNIQUEIDENTIFIER) AS value                                                
  FROM DatabaseForm as DF                                              
  Inner JOin StudioForm as SF on SF.Id = DF.StudioFormId                                               
  CROSS APPLY STRING_SPLIT(case When DF.tagsids= '' then null else DF.tagsids end, ',')                                              
  where DF.UserId=@userId And SF.StudioId=@studioId                                              
  And Convert(date,DF.CreatedAt)=Convert(date,@date)                                              
 ) as temp                                              
 Inner Join tags as LU on LU.Id=temp.value                     
 ) as temptags                                              
                     --SELECT * FROM #tempTags                         
     -------------------Tags--------------         
        
     -------------------Label--------------                                              
 Select * into #tempdescLabel from(                                              
 Select temp.databaseFormId,Lu.DescriptionLabelName from (                       
  SELECT DF.ID AS databaseFormId,TRY_CAST(value AS UNIQUEIDENTIFIER) AS value                                                
  FROM DatabaseForm as DF                                              
  Inner JOin StudioForm as SF on SF.Id = DF.StudioFormId                                               
  CROSS APPLY STRING_SPLIT(case When DF.DescriptionLabelIds= '' then null else DF.DescriptionLabelIds end, ',')                                              
  where DF.UserId=@userId And SF.StudioId=@studioId                
  And Convert(date,DF.CreatedAt)=Convert(date,@date)                                              
 ) as temp                                              
 Inner Join DescriptionLabel as LU on LU.Id=temp.value                     
 ) as templabel                                              
         --SELECT * FROM #tempdescLabel                         
     -------------------Label--------------         
        
       -------------------comment--------------                                              
 Select * into #tempConditionComment from(                                              
 Select temp.databaseFormId,REPLACE(Lu.ConditionCommentName, ',', ' ') AS ConditionCommentName from (                                              
  SELECT DF.ID AS databaseFormId,TRY_CAST(value AS UNIQUEIDENTIFIER) AS value                                                
  FROM DatabaseForm as DF                                              
  Inner JOin StudioForm as SF on SF.Id = DF.StudioFormId                                               
  CROSS APPLY STRING_SPLIT(case When DF.ConditionCommentIds= '' then null else DF.ConditionCommentIds end, ',')                                              
  where DF.UserId=@userId And SF.StudioId=@studioId                                              
  And Convert(date,DF.CreatedAt)=Convert(date,@date)                                              
 ) as temp                                              
 Inner Join ConditionComment as LU on LU.Id=temp.value                     
 ) as tempConditionComment                                          
                           --SELECT * FROM #tempConditionComment                   
     -------------------comment--------------         
         
        
      Select * into #tempDatabaseForm from (                                        
 Select DF.SKU,                                      
 DF.DatabaseFormTitle as 'Title',                                       
 BR.BrandName as 'Brand',                                        
 CON.BrandName as 'Condition',                                              
 LU1.BrandName as 'Gender',                                          
 LU2.BrandName as 'Category',                                          
 EBC.EbayCategoryName as 'Ebay Category',                                      
 EBC.EbayCategoryCode as 'Ebay Category Code',                                      
 DF.ConsignmentId,                                      
 DF.UPC,                                      
 DF.RRP,                                      
 '' as BuyItNowPrice,                                               
 DF.Quantity,                                              
 SZ.SizeName as 'Size',                                       
 SZ.SizeTitle as 'Title Size',                                         
 CASE WHEN ISNULL(tempdescLabel.DescriptionLabelName,'') <> '' THEN CONCAT (tempdescLabel.DescriptionLabelName, case when DF.DescriptionLabel = '' then '' else '. ' end, REPLACE(DF.DescriptionLabel, '|', '. ')) ELSE REPLACE(DF.DescriptionLabel, '|', '. ') END as 'Description Label',          
        
   CASE WHEN ISNULL(tempNotes.NoteName,'') <> '' THEN CONCAT (tempNotes.NoteName, case when DF.Notes = '' then '' else ' , ' end,REPLACE(DF.Notes, '|', ' , ')) ELSE REPLACE(DF.Notes, '|', ' , ') END as Notes,          
  CASE WHEN ISNULL(temptags.tagsname,'') <> '' THEN CONCAT (temptags.tagsname, REPLACE(DF.Tag, '|', ' , ')) ELSE REPLACE(DF.Tag, '|', ' , ') END as Tags,   
        
 TRIM(
    REPLACE(
        CASE WHEN ISNULL(tempConditionComment.ConditionCommentName,'') <> '' THEN CONCAT (REPLACE(REPLACE(tempConditionComment.ConditionCommentName, '|', ' '), ',', ' '), case when DF.AdditionalConditionRemark = '' then '' else ' ' end, REPLACE(REPLACE(DF.AdditionalConditionRemark, '|', ' '), ',',' ')) ELSE REPLACE(REPLACE(DF.AdditionalConditionRemark, '|', ' '), ',', ' ') END,
        '  ', ' '
    )
  ) as 'Additional Condition Remark',  
         
 DF.Price as 'Price',                                              
 CASE WHEN DF.LabelSizeDifferFromMeasurmentAndFit=1 THEN 'YES' ELSE 'NO' END as 'Label size different from the mesaurment and fit',                                           
 FET.FeatureName as 'FeatureType',                                          
 FFT.FabricsFitsName as 'Fabric Fit Type',                                          
 ITT.ItemName as 'Item Type',                                       
 STY.BrandName as 'Style',                                           
  LTRIM(PARSENAME(REPLACE((tempFeatures.BrandName),',','.'),1)) as Feature1,                                      
 LTRIM(PARSENAME(REPLACE((tempFeatures.BrandName),',','.'),2)) as Feature2,                     
 LTRIM(PARSENAME(REPLACE((tempFeatures.BrandName),',','.'),3)) as Feature3,                                      
   LTRIM(PARSENAME(REPLACE((tempFeatures.BrandName),',','.'),4)) as Feature4,                                      
 LTRIM(PARSENAME(REPLACE((tempFeatures.BrandName),',','.'),5)) as Feature5,           
        
                                    
                             
 TDFI.*,                                         
   LTRIM(PARSENAME(REPLACE((tempAccents.BrandName),',','.'),1)) as Accent1,                                      
 LTRIM(PARSENAME(REPLACE((tempAccents.BrandName),',','.'),2)) as Accent2,                                      
 LTRIM(PARSENAME(REPLACE((tempAccents.BrandName),',','.'),3)) as Accent3,                                      
   LTRIM(PARSENAME(REPLACE((tempAccents.BrandName),',','.'),4)) as Accent4,                                      
 LTRIM(PARSENAME(REPLACE((tempAccents.BrandName),',','.'),5)) as Accent5,                                      
 CO.BrandName as 'Colour',                       
 MO.BrandName as Model,                                       
 PA.BrandName as 'Pattern',                 
 MA.BrandName as 'Material',                                              
 LTRIM(concat(FET.FeatureName,' ',FFT.FabricsFitsName,' ',ITT.ItemName)) as 'Type',                                      
 CL.BrandName as 'Closure',FT.BrandName as 'Fit',                                              
 OM.BrandName as 'Other Material',FA.BrandName as 'Fabric Type',NE.BrandName as 'Neckline',                                              
 SL.BrandName as 'Sleeve Length',
 ShoeShaftStyle.BrandName as 'Shoe Shaft Style',
 toeShape.BrandName as 'Toe Shape',                                               
 TC.*,                                              
 DF.CreatedAt,
 CASE WHEN DF.IncludeAiDescriptionInExport = 1 THEN
     LTRIM(RTRIM(
         REPLACE(
            REPLACE( -- Step 5: Replace literal text '\n' with a ''
                    REPLACE( -- Step 4: Replace literal text '\r' with a ''
                            REPLACE( -- Step 3: Replace tab with a ''
                                    REPLACE( -- Step 2: Replace carriage return with a ''
                                            REPLACE( -- Step 1: Replace newline with a ''
                                                    REPLACE(
                                                            COALESCE(DF.AiDescription, ''), CHAR(10), ''
                                                    ), CHAR(8), ''
                                            ), CHAR(13), ''
                                    ), CHAR(9), ''
                            ), '\r', ''
                    ), '\n', ''
            ), '\b', ''
        )
    ))
 ELSE '' END AS 'AI Description',
 CASE 
     -- Both flags enabled: show both AiCondition and DefectText with separator if both have values
     WHEN DF.IncludeAiConditionInExport = 1 AND DF.IncludeAiDefectsInExport = 1 THEN
         LTRIM(RTRIM(
             REPLACE(
                 REPLACE(
                         REPLACE(
                                 REPLACE(
                                         REPLACE(
                                                 REPLACE(
                                                         REPLACE(
                                                                 COALESCE(DF.AiCondition, '') +
                                                                 CASE
                                                                     WHEN COALESCE(D.DefectText, '') != ''
                                                                     AND COALESCE(DF.AiCondition, '') != '' 
                                            THEN ' | ' 
                                        ELSE '' 
                                    END +
                                    COALESCE(D.DefectText, ''), CHAR(10), ''
                                                         ), CHAR(13), ''
                                                 ), CHAR(8), ''
                                         ), CHAR(9), ''
                                 ), '\r', ''
                         ), '\n', ''
                 ), '\b', ''
             )
        ))
     -- Only AiCondition flag enabled: show only AiCondition
     WHEN DF.IncludeAiConditionInExport = 1 AND DF.IncludeAiDefectsInExport = 0 THEN
         LTRIM(RTRIM(
             REPLACE(
                 REPLACE(
                         REPLACE(
                                 REPLACE(
                                         REPLACE(
                                                 REPLACE(
                                                         REPLACE(
                                                                 COALESCE(DF.AiCondition, ''), CHAR(10), ''
                                                         ), CHAR(13), ''
                                                 ), CHAR(8), ''
                                         ), CHAR(9), ''
                                 ), '\r', ''
                         ), '\n', ''
                 ), '\b', ''
             )
        ))
     -- Only AiDefects flag enabled: show only DefectText
     WHEN DF.IncludeAiConditionInExport = 0 AND DF.IncludeAiDefectsInExport = 1 THEN
         LTRIM(RTRIM(
             REPLACE(
                 REPLACE(
                         REPLACE(
                                 REPLACE(
                                         REPLACE(
                                                 REPLACE(
                                                         REPLACE(
                                                                 COALESCE(D.DefectText, ''), CHAR(10), ''
                                                         ), CHAR(13), ''
                                                 ), CHAR(8), ''
                                         ), CHAR(9), ''
                                 ), '\r', ''
                         ), '\n', ''
                 ), '\b', ''
             )
        ))
     -- Both flags disabled: return empty string
     ELSE '' 
 END AS 'AI Condition',
CASE WHEN DF.IncludeAiCountryOfManufactureInExport = 1 THEN
LTRIM(RTRIM(
     REPLACE(
             REPLACE(
                     REPLACE(
                             REPLACE(
                                     REPLACE(
                                             REPLACE(
                                                     REPLACE(
                                                             COALESCE(DF.AiCountryOfManufacture, ''), CHAR(10), ''
                                                     ), CHAR(8), ''
                                             ), CHAR(13), ''
                                     ), CHAR(9), ''
                             ), '\r', ''
                     ), '\n', ''
             ), '\b', ''
     )
 )) ELSE '' END AS 'Country of Manufacture',
 CASE WHEN DF.IncludeAiWashingInstructionsInExport = 1 THEN
 LTRIM(RTRIM(
     REPLACE(
         REPLACE(
                 REPLACE(
                         REPLACE(
                                 REPLACE(
                                         REPLACE(
                                                 REPLACE(
                                                         COALESCE(DF.AiWashingInstructions, ''), CHAR(10), ''
                                                 ), CHAR(8), ''
                                         ), CHAR(13), ''
                                 ), CHAR(9), ''
                         ), '\r', ''
                 ), '\n', ''
         ), '\b', ''
     )
   )) ELSE '' END AS 'Washing Instructions',
   CASE WHEN DF.IncludeAiExactMaterialCompositionInExport = 1 THEN
   LTRIM(RTRIM(
         REPLACE(
                 REPLACE(
                         REPLACE(
                                 REPLACE(
                                         REPLACE(
                                                 REPLACE(
                                                         REPLACE(
                                                                 COALESCE(DF.AiExactMaterialComposition, ''), CHAR(10), ''
                                                         ), CHAR(8), ''
                                                 ), CHAR(13), ''
                                         ), CHAR(9), ''
                                 ), '\r', ''
                         ), '\n', ''
                 ), '\b', ''
         )
   )) ELSE '' END AS 'Exact Material Composition'
 
 from DatabaseForm as DF                                              
 Inner JOin StudioForm as SF on SF.Id = DF.StudioFormId                                       
 Inner Join LookUp as LU on LU.Id=SF.StudioId                                               
 LEFT Join LookUp as BR on BR.Id=DF.BrandId                                              
 LEFT Join Size as SZ on SZ.Id=DF.SizeId                                              
 LEFT Join LookUp as CON on CON.Id=DF.ConditionId                                          
 LEFT Join LookUp as CO on CO.Id=DF.ColourId                                              
 LEFT Join LookUp as MA on MA.Id=DF.MaterialId                                              
 LEFT Join LookUp as PA on PA.Id=DF.PatternId                                              
 LEFT Join LookUp as LU1 on LU1.Id=DF.GenderId                             
 LEFT Join LookUp as LU2 on LU2.Id=DF.CategoryId                 
 LEFT Join EbayCategory as EBC on EBC.Id=DF.EbayCategoryId                                      
 Left Join LookUp as CL on CL.Id= DF.ClouserId                                               
 Left Join LookUp as FT on FT.Id= DF.FitId                                              
 Left Join LookUp as MO on MO.Id=DF.ModelId                                              
 Left Join LookUp as FA on FA.Id=DF.FabricTypeId                                              
 Left Join LookUp as NE on NE.Id=DF.NecklineId                                              
 Left Join LookUp as SL on SL.Id=DF.SleeveLengthId                                              
 Left Join LookUp as OM on CAST(OM.Id AS nvarchar(100))=DF.OtherMaterial                                       
 Left Join LookUp as STY on STY.Id=DF.StyleId
 LEFT JOIN LookUp as ShoeShaftStyle on ShoeShaftStyle.Id = DF.ShoeShaftStyleId
 LEFT JOIN LookUp as toeShape on toeShape.Id = DF.ToeShapeId    
 Left Join FeaturesType as FET on FET.Id = DF.FeaturesTypeId                                          
 Left Join FabricsFitsType as FFT on FFT.Id = DF.FabricsFitsTypeId                                          
 Left Join ItemType as ITT on ITT.Id = DF.ItemTypeId                                          
                                          
 Left join temp_CategoryOption as TC on TC.databaseFormId=DF.Id                                              
 Left Join (                                              
  SELECT  databaseFormId,STUFF((SELECT ', ' + CAST(BrandName AS VARCHAR(100)) [text()]                
  FROM #tempAccents                                               
  WHERE databaseFormId = t.databaseFormId                                              
  FOR XML PATH(''), TYPE)                                              
  .value('.','NVARCHAR(MAX)'),1,2,' ') BrandName                                              
  FROM #tempAccents t                                               
  Group by databaseFormId                                              
 )  as tempAccents on tempAccents.databaseFormId = DF.Id                                              
 Left Join (                                              
  SELECT  databaseFormId,STUFF((SELECT ', ' + CAST(BrandName AS VARCHAR(100)) [text()]                                              
  FROM #tempFeatures                                              
  WHERE databaseFormId = t.databaseFormId                                              
  FOR XML PATH(''), TYPE)                                              
  .value('.','NVARCHAR(MAX)'),1,2,' ') BrandName                                              
  FROM #tempFeatures t             Group by databaseFormId                                              
 ) as tempFeatures on tempFeatures.databaseFormId = DF.Id            
 --------note-----        
 Left Join (                                              
  SELECT  databaseFormId,STUFF((SELECT ', ' + CAST(NoteName AS VARCHAR(100)) [text()]                                              
  FROM #tempNotes                                              
  WHERE databaseFormId = t.databaseFormId                                              
  FOR XML PATH(''), TYPE)                                              
  .value('.','NVARCHAR(MAX)'),1,2,' ') NoteName                                              
  FROM #tempNotes t             Group by databaseFormId                                              
 ) as tempNotes on tempNotes.databaseFormId = DF.Id                          
 --------note-----        
      
  --------tags-----        
 Left Join (                                              
  SELECT  databaseFormId,STUFF((SELECT ', ' + CAST(tagsname AS VARCHAR(100)) [text()]                                              
  FROM #tempTags                                              
  WHERE databaseFormId = t.databaseFormId                                              
  FOR XML PATH(''), TYPE)                                              
  .value('.','NVARCHAR(MAX)'),1,2,' ') tagsname                                              
  FROM #tempTags t             Group by databaseFormId                                              
 ) as temptags on temptags.databaseFormId = DF.Id                          
 --------tags-----        
        
  --------label-----        
 Left Join (                                              
  SELECT  databaseFormId,STUFF((SELECT '. ' + CAST(DescriptionLabelName AS VARCHAR(100)) [text()]                                              
  FROM #tempdescLabel                                              
  WHERE databaseFormId = t.databaseFormId                                              
  FOR XML PATH(''), TYPE)                                              
  .value('.','NVARCHAR(MAX)'),1,2,'') DescriptionLabelName                                              
  FROM #tempdescLabel t             Group by databaseFormId                                              
 ) as tempdescLabel on tempdescLabel.databaseFormId = DF.Id                          
--------label-----        
        
   --------comment-----        
 Left Join (                                              
  SELECT  databaseFormId,STUFF((SELECT ', ' + CAST(ConditionCommentName AS VARCHAR(100)) [text()]                                              
  FROM #tempConditionComment            
  WHERE databaseFormId = t.databaseFormId                                              
  FOR XML PATH(''), TYPE)                                              
  .value('.','NVARCHAR(MAX)'),1,2,' ') ConditionCommentName                                              
  FROM #tempConditionComment t             Group by databaseFormId                                              
 ) as tempConditionComment on tempConditionComment.databaseFormId = DF.Id                          
 --------comment-----        
        
 Left Join temp_DatabaseFormImage as TDFI on TDFI.databaseFormId_1=DF.Id                                        
 Left Join brandLookupPercentage as BLP on BLP.BrandId = DF.BrandId                                          
 Inner Join AdminUser as AU on AU.Id=DF.UserId 
 OUTER APPLY (
     SELECT STRING_AGG(
     'grade: ' + ISNULL(DJSON.[grade], '') +
     ' | location: ' + ISNULL(DJSON.[location], '') +
     ' | type: ' + ISNULL(DJSON.[type], ''),
     ' | '
     ) AS DefectText
     FROM OPENJSON(CASE WHEN ISJSON(DF.AiDefects) = 1 THEN DF.AiDefects ELSE NULL END)
     WITH (
         grade NVARCHAR(100),
         location NVARCHAR(200),
         type NVARCHAR(200)
         ) AS DJSON
 ) AS D
 where DF.UserId=@userId And SF.StudioId=@studioId                                 
 And Convert(date,DF.CreatedAt)=Convert(date,@date) And DF.IsDelete=0  
 AND DF.IsMovedToCollectItems = 0  
 And LU.LookUpMasterId = 20                                              
                                         
 ) as tem                                        
                                         
 ALTER TABLE #tempDatabaseForm DROP COLUMN databaseFormId_1                      
 ALTER TABLE #tempDatabaseForm DROP COLUMN databaseFormId                    
 Select * from #tempDatabaseForm Order by CreatedAt asc                                            
 Declare @CurrDate DateTime                     
 SET @CurrDate=GetDate()                                    
                        
IF(@exportedByUserId IS NOT NULL)                  
BEGIN                                       
 Update DF                                     
 Set                                    
 DF.ExportTime = @CurrDate,                        
 DF.ExportedById = @exportedByUserId                                    
 From DatabaseForm as DF                                    
 Inner Join StudioForm as SF on SF.Id=DF.StudioFormId                                    
 where DF.UserId=@userId And SF.StudioId=@studioId                                              
And Convert(date,DF.CreatedAt)=Convert(date,@date) And DF.IsDelete=0  
 AND DF.IsMovedToCollectItems = 0   
   
  INSERT INTO ExportedbyUsers     
(Id,StudioId,ExportTime,ExportedById,StudioCreatedAt)    
VALUES     
(NEWID(),@studioId,@CurrDate,@exportedByUserId,@date)    
END                  
                        
                                                  
 drop table temp_CategoryOption                                              
 drop table temp_DatabaseFormImage                                        
        END TRY                                      
  BEGIN CATCH  
   drop table temp_CategoryOption                                              
 drop table temp_DatabaseFormImage                               
  END CATCH                                      
END
