IF OBJECT_ID('GetDatabaseFormSet', 'P') IS NOT NULL
    DROP PROCEDURE dbo.GetDatabaseFormSet
GO


/**
EXEC [dbo].[GetDatabaseFormSet] NULL, '917AC9F4-0C70-4C96-9C76-27D98659F4C2', NULL, FALSE, 1, 100, 'CreatedAt', 'desc', '2023-09-01','2023-09-30', NULL,NULL
EXEC [dbo].[get_database_form_DashBoard] NULL, '917AC9F4-0C70-4C96-9C76-27D98659F4C2', NULL, FALSE, 1, 100, 'CreatedAt', 'desc', '2023-09-01','2023-09-30', NULL,NULL
**/
CREATE PROCEDURE [dbo].[GetDatabaseFormSet]        
(
	 @StudioId    UNIQUEIDENTIFIER = NULL,        
	 @loggedin_user_ID  UNIQUEIDENTIFIER ,        
	 @user_id    UNIQUEIDENTIFIER,        
	 @IsArchive    BIT,        
	 @Page     INT,        
	 @Size     INT,        
	 @SortColumn    NVARCHAR(1000),        
	 @SortType    NVARCHAR(100),        
	 @FromCreatedAt   DATE,        
	 @ToCreatedAt   DATE,       
	 @AssignedUserId NVARCHAR(100),    
	 @TagsIds NVARCHAR(100)
)
 AS
BEGIN        
	SET NOCOUNT ON        
	SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED        

	 DECLARE  @start_count BIGINT, @total BIGINT, @is_admin_office_team BIT=0        
	 SET @start_count= (@Page-1)*@Size        
        
	 IF @SortColumn IS NULL
BEGIN        
	  SET @SortColumn='createdAt'
END        
        
	 IF @SortType IS NULL
BEGIN        
	  SET @SortType = 'desc'
END      

	  IF EXISTS
		 (
				SELECT TOP 1 1 
				FROM AdminUsersAdminRoles aUr WITH(NOLOCK)       
				INNER JOIN AdminRole ar WITH(NOLOCK) ON ar.id=aUr.AdminRoleId        
				WHERE ar.systemName IN('administrator','office-team')        
				and aUr.AdminUserId=@loggedin_user_ID        
		)
BEGIN        
		SET @is_admin_office_team=1
END   

	-- Get the count of expected enhanced images per form
	DECLARE @ExpectedEnhancedImagesPerForm INT = 0;
    SELECT @ExpectedEnhancedImagesPerForm = COUNT(*)
    FROM ImageProcessingSettings WITH(NOLOCK)
    WHERE ImageType = 'EnhanceImage'
      AND ShouldEnhance = 1
      AND IsActive = 1;

SELECT
    COUNT(*) OVER() AS TotalRecord,
        lkp.BrandName AS StudioName,
    StudioId,
    P.UserId,
    AU.Name AS UserName,
    FORMAT(P.createdat,'yyyy-MM-dd') AS created_at,
    (
        SELECT STRING_AGG(AU.Name + '_' + FORMAT(EU.ExportTime,'dd/MM/yyyy'),' \n ')
        FROM ExportedbyUsers EU
                 INNER JOIN AdminUser AU ON EU.ExportedById=AU.Id
        WHERE StudioId= P.StudioId AND FORMAT(StudioCreatedAt,'dd/MM/yyyy') = FORMAT(P.createdat,'dd/MM/yyyy')
    ) AS ExportbyList,
    ISNULL(
            (
                SELECT STRING_AGG(ISNULL(AU.Name,'') ,',')
                FROM StudioFormAssignedUser SFAU
                         INNER JOIN [dbo].[AdminUser] AU ON SFAU.AssignedUserId = AU.Id
                WHERE SFAU.StudioId = P.StudioId AND FORMAT(StudioCreateDate,'dd/MM/yyyy') = FORMAT(P.createdat,'dd/MM/yyyy')
        ),'') AS AssignedUsers,
    NoOfItems,
    dbo.distinct_scalar_fn(ComplatedByName) AS CompletedBy,
    dbo.distinct_scalar_fn(ISNULL(ReviewByName,'')) AS ReviewedBy,
    IsImportToLinnworks,
    ISNULL(STUFF((SELECT ',' + T.[TagsName]
                  FROM (
                           SELECT  T.TagsName
                           FROM string_split(P.Tags, ',') ST
                                    INNER JOIN [dbo].[Tags] T ON ST.value = CAST(T.Id AS VARCHAR(100))
                       ) AS T  FOR XML PATH('')), 1, 1, ''),'') AS Tags,
    CASE WHEN NoOfImaginaryImageSent> 0 THEN FORMAT(CEILING(((NoOfImaginaryImageGenerated * 1.0 / NoOfImaginaryImageSent ) * 100.0)),'##') ELSE 0 END AS ImaginaryAdditionProgress,
    CASE WHEN NoOfAiImageGenerated > 0 THEN FORMAT(CEILING(((NoOfAiImageGenerated * 1.0 / NoOfItems ) * 100.0)),'##') ELSE 0 END AS AiImageProgressBar,
    
    -- Image Enhancement Progress calculation
    CASE
        WHEN @ExpectedEnhancedImagesPerForm > 0 AND NoOfItems > 0
            THEN FORMAT(CEILING((P.NoOfEnhancedImages * 1.0 / (@ExpectedEnhancedImagesPerForm * NoOfItems)) * 100.0), '##')
        ELSE 0
    END AS ImageEnhancementProgress,
    CASE
        WHEN NoOfItems > 0
            THEN FORMAT(CEILING((P.NoOfSkuImportedToLinnworks * 1.0 /  NoOfItems) * 100.0), '##')
        ELSE 0
    END AS SkuImportedProgress,
    CASE
        WHEN NoOfItems > 0
            THEN FORMAT(CEILING((P.NoOfSkuBinRack * 1.0 /  NoOfItems) * 100.0), '##')
        ELSE 0
    END AS SkuBinRackProgress,
    CASE
        WHEN NoOfItems > 0
            THEN FORMAT(CEILING((P.SkuReadyToList * 1.0 /  NoOfItems) * 100.0), '##')
        ELSE 0
    END AS SkuReadyToListProgress,
    (DatabaseFormStatus * 100/NoOfItems) AS CompletedPercentageForImage,
    (DatabaseFormStatus * 100/NoOfItems) AS CompletedPercentage,
    DatabaseFormStatus AS CompletedItems,
    (IsReview * 100/NoOfItems) AS ReviewedPercentage,
    IsReview AS ReviewedItems,
    lkp.BrandName+'_'+FORMAT(P.createdat, 'dd-MM-yyyy') AS FolderName,
    ExportedByName AS ExportBy,
    ExportTime
FROM (
         SELECT StudioId,
                createdat,
                UserId,
                COUNT(1) AS NoOfItems,
                SUM(DatabaseFormStatus)  AS DatabaseFormStatus,
                STRING_AGG(ComplatedByName,',') AS ComplatedByName,
                STRING_AGG(ReviewByName,',') AS ReviewByName,
                SUM(IsReview) AS IsReview,
                MAX(CAST(IsImportToLinnworks AS INT)) AS IsImportToLinnworks,
                dbo.distinct_scalar_fn(STRING_AGG(NULLIF(TRIM(Tags), ''), ',')) AS Tags,
                SUM(NoOfImaginaryImageGenerated) AS NoOfImaginaryImageGenerated,
                SUM(NoOfImaginaryImageSent) AS NoOfImaginaryImageSent,
                SUM(AIImageGenerated) AS NoOfAiImageGenerated,
                SUM(NoOfEnhancedImages) AS NoOfEnhancedImages,
                ExportedByName,
                ExportTime,
				SUM(SkuImportedToLinnworks) AS NoOfSkuImportedToLinnworks,
				SUM(SkuBinRack) AS NoOfSkuBinRack,
				SUM(SkuReadyToList) AS SkuReadyToList
         FROM
             (
                 SELECT s.StudioId ,w.UserId  ,CAST(w.createdat AS DATE) AS createdat,ISNULL(CAST(w.IsReview AS INT), 0 ) as IsReview ,uc.Name AS ComplatedByName ,ur.Name AS ReviewByName ,
                        w.IsImportToLinnworks , W.TagsIds AS Tags,ISNULL(w.NoOfImaginaryImageGenerated,0) AS NoOfImaginaryImageGenerated, ISNULL(w.NoOfImaginaryImageSent,0) AS NoOfImaginaryImageSent,
                        CASE WHEN AD.DatabaseFormId IS NOT NULL THEN 1 ELSE 0 END AS AIImageGenerated,
                        DatabaseFormStatus,
                        CAST(w.ExportTime AS DATETIME) AS ExportTime ,
                        u.Name AS ExportedByName,
                        
                        -- Count enhanced images for this database form
                        ISNULL(
                            (SELECT COUNT(*)
                             FROM DatabaseFormImages DFI WITH(NOLOCK)
                                WHERE DFI.DatabaseFormId = w.Id
                                AND DFI.DatabaseFormImagesType = 5), 0
						) AS NoOfEnhancedImages,
						CASE WHEN s.IsSkuImportedToLinnworks = 1 THEN 1 ELSE 0 END AS SkuImportedToLinnworks,
						CASE WHEN ISNULL(s.SkuBinRack,'') <> '' THEN 1 ELSE 0 END AS SkuBinRack,
						CASE WHEN w.IsSkuReadyToList =1 THEN 1 ELSE 0 END AS SkuReadyToList
                 FROM StudioForm s WITH(NOLOCK)        
				INNER JOIN DatabaseForm w WITH(NOLOCK) ON s.id=w.StudioFormId
                     LEFT OUTER JOIN AdminUser uc WITH(NOLOCK) ON uc.id=w.CompletedById
                     LEFT OUTER JOIN AdminUser uR WITH(NOLOCK) ON ur.id=w.ReviewById
                     LEFT OUTER JOIN AdminUser u WITH(NOLOCK) ON u.id=w.ExportedById
                     LEFT OUTER JOIN
                     (
                     SELECT DISTINCT DatabaseFormId
                     FROM AisteticData
                     WHERE AisteticId IS NOT NULL AND ISNULL(AnnotatedImg,'') <> ''
                     ) AS AD ON AD.DatabaseFormId = w.Id
                 WHERE w.IsDelete=0
                   AND (w.IsArchive=@IsArchive OR @IsArchive IS NULL)
                   and (w.CreatedById=@user_id or @user_id IS NULL)
                   AND (s.studioid=@StudioId OR @StudioId IS NULL)
                   AND ((CAST(w.createdat AS DATE) >=@FromCreatedAt AND CAST(w.createdat AS DATE) <=@ToCreatedAt) OR @FromCreatedAt IS NULL)
                   AND (w.TagsIds like '%'+@TagsIds+'%' OR @TagsIds IS NULL)
             ) AS R
         WHERE (
                   ( --Admin User      
                       @is_admin_office_team = 1 AND (
                           (@AssignedUserId='UNASSIGNED' AND StudioId NOT IN(SELECT DISTINCT StudioId FROM StudioFormAssignedUser WHERE StudioCreateDate =R.createdat)) -- UNASSIGNED      
                               OR (@AssignedUserId<>'UNASSIGNED' AND StudioId IN(SELECT DISTINCT StudioId FROM StudioFormAssignedUser WHERE AssignedUserId = TRY_CONVERT(uniqueidentifier,@AssignedUserId) AND StudioCreateDate =R.createdat )) -- SELECTED USER      
                               OR ISNULL(@AssignedUserId,'')='' -- ALL      
                           )
                       )
                       OR
                   (
                       @is_admin_office_team =0 AND StudioId IN(SELECT DISTINCT StudioId FROM StudioFormAssignedUser WHERE AssignedUserId = @loggedin_user_ID AND StudioCreateDate =R.createdat) -- Non Admin User      
                       )
                   )
         GROUP BY StudioId,
                  createdat,
                  UserId,
                  ExportTime,
                  ExportedByName
     )AS P
         INNER JOIN AdminUser AU ON AU.Id= P.UserId
         INNER JOIN [LookUp] lkp WITH(NOLOCK) ON lkp.lookupmasterid=20 and lkp.id=P.StudioId
ORDER BY
    CASE WHEN @SortColumn = 'CreatedAt' AND @SortType ='desc' THEN P.createdat END DESC,
			 CASE WHEN @SortColumn = 'CreatedAt' AND @SortType ='asc' THEN P.createdat END ASC,
			 CASE WHEN @SortColumn = 'userName' AND @SortType ='desc' THEN AU.[Name] END DESC,
			 CASE WHEN @SortColumn = 'userName' AND @SortType ='asc' THEN AU.[Name] END ASC,
			 CASE WHEN @SortColumn = 'studioName' AND @SortType ='desc' THEN lkp.BrandName END DESC,
			 CASE WHEN @SortColumn = 'studioName' AND @SortType ='asc' THEN lkp.BrandName END ASC,
			 CASE WHEN @SortColumn = 'tags' AND @SortType ='desc' THEN P.Tags END DESC,
			 CASE WHEN @SortColumn = 'tags' AND @SortType ='asc' THEN P.Tags END ASC,
			 CASE WHEN @SortColumn = 'noOfItems' AND @SortType ='desc' THEN P.NoOfItems END DESC,
			 CASE WHEN @SortColumn = 'noOfItems' AND @SortType ='asc' THEN P.NoOfItems END ASC,
			 CASE WHEN @SortColumn = 'completedPercentage' AND @SortType ='desc' THEN P.DatabaseFormStatus END DESC,
			 CASE WHEN @SortColumn = 'completedPercentage' AND @SortType ='asc' THEN P.DatabaseFormStatus END ASC,
			 CASE WHEN @SortColumn = 'completedBy' AND @SortType ='desc' THEN P.ComplatedByName END DESC,
			 CASE WHEN @SortColumn = 'completedBy' AND @SortType ='asc' THEN P.ComplatedByName END ASC,
			 CASE WHEN @SortColumn = 'reviewedPercentage' AND @SortType ='desc' THEN P.IsReview END DESC,
			 CASE WHEN @SortColumn = 'reviewedPercentage' AND @SortType ='asc' THEN P.IsReview END ASC,
			 CASE WHEN @SortColumn = 'reviewedBy' AND @SortType ='desc' THEN P.ReviewByName END DESC,
			 CASE WHEN @SortColumn = 'reviewedBy' AND @SortType ='asc' THEN P.ReviewByName END ASC,
			 CASE WHEN @SortColumn = 'isImport' AND @SortType ='desc' THEN P.IsImportToLinnworks END DESC,
			 CASE WHEN @SortColumn = 'isImport' AND @SortType ='asc' THEN P.IsImportToLinnworks END ASC,
			 CASE WHEN @SortColumn = 'imageEnhancementProgress' AND @SortType ='desc' THEN P.NoOfEnhancedImages END DESC,
			 CASE WHEN @SortColumn = 'imageEnhancementProgress' AND @SortType ='asc' THEN P.NoOfEnhancedImages END ASC
	OFFSET @start_count ROWS FETCH NEXT @Size ROWS ONLY;
END
GO


