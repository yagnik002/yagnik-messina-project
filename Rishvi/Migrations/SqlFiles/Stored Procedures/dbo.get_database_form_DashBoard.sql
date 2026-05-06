IF OBJECT_ID('get_database_form_DashBoard', 'P') IS NOT NULL
    DROP PROCEDURE dbo.get_database_form_DashBoard
GO

/*

EXEC get_database_form_DashBoard NULL, '2C8A59D6-77C9-462C-80FE-6AD278FC573E', NULL, 'FALSE', 1, 50, NULL, NULL, NULL, NULL, NULL
*/

CREATE PROCEDURE [dbo].[get_database_form_DashBoard]        
(        
 @StudioId    UNIQUEIDENTIFIER,        
 @loggedin_user_ID  UNIQUEIDENTIFIER,        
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
  DECLARE @top_count BIGINT, @start_count BIGINT        
  DECLARE @total BIGINT        
  DECLARE @is_admin_office_team BIT=0        
        
  SET @top_count = @Page*@Size        
  SET @start_count= (@Page-1)*@Size        
        
  IF @SortColumn IS NULL        
  BEGIN        
   SET @SortColumn='createdat'        
  END        
        
  IF @SortType IS NULL        
  BEGIN        
   SET @SortType = 'desc'        
  END        
        
  IF EXISTS(SELECT TOP 1 1 FROM AdminUser aU WITH(NOLOCK)        
    INNER JOIN AdminUsersAdminRoles aUr WITH(NOLOCK) ON aU.Id=aur.AdminUserId        
    INNER JOIN AdminRole ar WITH(NOLOCK) ON ar.id=aUr.AdminRoleId        
   WHERE ar.systemName IN('administrator','office-team')        
    and aU.Id=@loggedin_user_ID        
   )        
  BEGIN        
   SET @is_admin_office_team=1        
   PRINT @is_admin_office_team        
  END         
        
  CREATE TABLE #tmp_First(        
   StudioId    UNIQUEIDENTIFIER        
   ,UserId     UNIQUEIDENTIFIER        
   ,createdat    DATE        
   ,ExportTime    DATETIME        
   ,ExportedByName   VARCHAR(500)        
   ,DatabaseFormStatus  INT        
   ,IsReview    INT        
   ,ComplatedByName  VARCHAR(500)        
   ,ReviewByName   VARCHAR(500)        
   ,IsImportToLinnworks BIT      
   ,Tags NVARCHAR(MAX)
   ,NoOfImaginaryImageGenerated INT
   ,NoOfImaginaryImageSent INT 
  )        
          
  IF @is_admin_office_team=1        
  BEGIN        
   INSERT INTO #tmp_First(        
    StudioId            
    ,UserId             
    ,createdat            
    ,ExportTime            
    ,ExportedByName           
    ,DatabaseFormStatus          
    ,IsReview            
    ,ComplatedByName          
    ,ReviewByName           
    ,IsImportToLinnworks
	,Tags   
	,NoOfImaginaryImageGenerated
	,NoOfImaginaryImageSent
   )        
   SELECT s.StudioId        
    ,w.UserId        
    ,CAST(w.createdat AS DATE) AS createdat        
    ,CAST(w.ExportTime AS DATETIME) AS ExportTime        
    ,u.Name AS ExportedByName        
    ,ISNULL(w.DatabaseFormStatus,0) AS DatabaseFormStatus        
    ,isnull(cast(w.IsReview AS INT), 0 ) as IsReview        
    ,uc.Name AS ComplatedByName        
    ,ur.Name AS ReviewByName        
    ,w.IsImportToLinnworks      
 ,ISNULL(STUFF((SELECT ',' + T.[TagsName]      
                    FROM (      
      SELECT  T.TagsName       
      FROM string_split(W.TagsIds, ',') ST      
      INNER JOIN [dbo].[Tags] T ON ST.value = CAST(T.Id AS VARCHAR(100))      
     ) AS T      
                    FOR XML PATH('')), 1, 1, ''),'') AS Tags,
	ISNULL(w.NoOfImaginaryImageGenerated,0),
	ISNULL(w.NoOfImaginaryImageSent,0)
   FROM StudioForm s WITH(NOLOCK)        
    INNER JOIN DatabaseForm w WITH(NOLOCK) ON s.id=w.StudioFormId        
    LEFT OUTER JOIN AdminUser u WITH(NOLOCK) ON u.id=w.ExportedById        
    LEFT OUTER JOIN AdminUser uc WITH(NOLOCK) ON uc.id=w.CompletedById        
    LEFT OUTER JOIN AdminUser uR WITH(NOLOCK) ON ur.id=w.ReviewById        
   WHERE w.IsDelete=0        
    AND (w.IsArchive=@IsArchive OR @IsArchive IS NULL)        
    and (w.CreatedById=@user_id or @user_id IS NULL)        
    AND (s.studioid=@StudioId OR @StudioId IS NULL)        
    AND ((CAST(w.createdat AS DATE) >=@FromCreatedAt AND CAST(w.createdat AS DATE) <=@ToCreatedAt) OR @FromCreatedAt IS NULL)     
  AND (w.TagsIds like '%'+@TagsIds+'%' OR @TagsIds IS NULL)       
  END        
  ELSE        
  BEGIN        
   INSERT INTO #tmp_First(        
    StudioId            
    ,UserId             
    ,createdat            
    ,ExportTime            
    ,ExportedByName           
    ,DatabaseFormStatus          
    ,IsReview            
    ,ComplatedByName          
    ,ReviewByName           
    ,IsImportToLinnworks      
 ,Tags
 ,NoOfImaginaryImageGenerated
 ,NoOfImaginaryImageSent
   )        
   SELECT s.StudioId        
    ,w.UserId        
    ,CAST(w.createdat AS DATE) AS createdat        
    ,CAST(w.ExportTime AS DATETIME) AS ExportTime        
    ,u.Name AS ExportedByName        
    ,ISNULL(w.DatabaseFormStatus,0) AS DatabaseFormStatus        
    ,isnull(cast(w.IsReview AS INT), 0 ) as IsReview        
    ,uc.Name AS ComplatedByName        
    ,ur.Name AS ReviewByName        
    ,w.IsImportToLinnworks       
 ,ISNULL(STUFF((SELECT ',' + T.[TagsName]      
                    FROM (      
      SELECT  T.TagsName       
      FROM string_split(W.TagsIds, ',') ST      
      INNER JOIN [dbo].[Tags] T ON ST.value = CAST(T.Id AS VARCHAR(100))      
     ) AS T      
                    FOR XML PATH('')), 1, 1, ''),'') AS Tags,
	ISNULL(w.NoOfImaginaryImageGenerated,0),
	ISNULL(w.NoOfImaginaryImageSent,0)
 FROM StudioForm s WITH(NOLOCK)        
    INNER JOIN DatabaseForm w WITH(NOLOCK) ON s.id=w.StudioFormId        
    LEFT OUTER JOIN AdminUser u WITH(NOLOCK) ON u.id=w.ExportedById        
    LEFT OUTER JOIN AdminUser uc WITH(NOLOCK) ON uc.id=w.CompletedById        
    LEFT OUTER JOIN AdminUser uR WITH(NOLOCK) ON ur.id=w.ReviewById        
   WHERE w.IsDelete=0        
    AND (w.IsArchive=@IsArchive OR @IsArchive IS NULL)        
    and (w.CreatedById=@user_id or @user_id IS NULL)        
    AND (s.studioid=@StudioId OR @StudioId IS NULL)        
    AND ((CAST(w.createdat AS DATE) >=@FromCreatedAt AND CAST(w.createdat AS DATE) <=@ToCreatedAt) OR @FromCreatedAt IS NULL)     
  AND (w.TagsIds like '%'+@TagsIds+'%' OR @TagsIds IS NULL)    
  END        
        
        
  SELECT StudioId,        
   createdat,        
   UserId,        
   ExportTime,        
   ExportedByName,        
   count(1) AS NoOfItems,        
   sum(DatabaseFormStatus)  AS DatabaseFormStatus,        
   string_AGG(ComplatedByName,',') AS ComplatedByName,        
   string_AGG(ReviewByName,',') AS ReviewByName,        
   sum(IsReview) AS IsReview,        
   MAX(CAST(IsImportToLinnworks AS INT)) AS IsImportToLinnworks,      
   ISNULL(STUFF((SELECT  ',' + AU.[Name]      
            FROM [dbo].[StudioFormAssignedUser] SFAU      
   INNER JOIN [dbo].[AdminUser] AU ON SFAU.AssignedUserId = AU.Id      
   WHERE SFAU.StudioId = #tmp_First.StudioId AND SFAU.StudioCreateDate = #tmp_First.createdat      
       FOR XML PATH('')), 1, 1, ''),'') AS AssignedUsers,      
 string_AGG(#tmp_First.Tags,',') AS Tags,
 SUM(NoOfImaginaryImageGenerated) AS NoOfImaginaryImageGenerated,
 SUM(NoOfImaginaryImageSent) AS NoOfImaginaryImageSent
  INTO #tmp_two        
  FROM #tmp_First      
  WHERE (       
     ( --Admin User      
   @is_admin_office_team = 1 AND (      
         (@AssignedUserId='UNASSIGNED' AND StudioId NOT IN(SELECT DISTINCT StudioId FROM StudioFormAssignedUser WHERE StudioCreateDate =#tmp_First.createdat)) -- UNASSIGNED      
         OR (@AssignedUserId<>'UNASSIGNED' AND StudioId IN(SELECT DISTINCT StudioId FROM StudioFormAssignedUser WHERE AssignedUserId = TRY_CONVERT(uniqueidentifier,@AssignedUserId) AND StudioCreateDate =#tmp_First.createdat )) -- SELECTED USER      
         OR ISNULL(@AssignedUserId,'')='' -- ALL      
       )      
     ) OR      
     (      
    @is_admin_office_team =0 AND StudioId IN(SELECT DISTINCT StudioId FROM StudioFormAssignedUser WHERE AssignedUserId = @loggedin_user_ID AND StudioCreateDate =#tmp_First.createdat) -- Non Admin User      
     )      
  )      
  GROUP BY StudioId,        
   createdat,        
   UserId,        
   ExportTime,        
   ExportedByName        
  ORDER BY 1 DESC        
  select @total=count(1) from #tmp_two        
          
  declare @sql_str nvarchar(max)        
          
  SELECT @sql_str ='        
  SELECT TOP '+CAST(@top_count AS nvarchar)+'         
   identity(bigint,1,1) AS row_seq,        
   lkp.BrandName AS StudioName,        
   t1.StudioId AS StudioId,    
   t1.UserId AS UserId,        
   u.name AS UserName,        
   t1.createdat AS CreatedAt,        
   t1.ExportTime AS ExportTime,        
   t1.NoOfItems,        
   DatabaseFormStatus * 100/t1.NoOfItems AS CompletedPercentage ,        
   DatabaseFormStatus AS CompletedItems,        
   t1.IsReview * 100/t1.NoOfItems AS ReviewedPercentage,         
   t1.IsReview AS ReviewedItems,        
   t1.ExportedByName AS ExportBy,        
   dbo.distinct_scalar_fn(ReviewByName) AS ReviewedBy,        
   dbo.distinct_scalar_fn(ComplatedByName) AS CompletedBy,        
   t1.IsImportToLinnworks AS IsImportToLinnworks,        
   lkp.BrandName+''_''+FORMAT(t1.createdat, ''dd-MM-yyyy'') AS FolderName,      
   AssignedUsers,      
   t1.Tags,
   CASE WHEN t1.NoOfImaginaryImageGenerated >0 THEN  (t1.NoOfImaginaryImageGenerated * 100.0/t1.NoOfImaginaryImageSent) ELSE 0 END AS ImaginaryAdditionProgress
  INTO #tmp_output        
  FROM #tmp_two t1        
   LEFT OUTER JOIN [LookUp] lkp WITH(NOLOCK) ON lkp.lookupmasterid=20 and lkp.id=t1.studioid        
   LEFT OUTER JOIN AdminUser u WITH(NOLOCK) ON u.id=t1.UserId        
  order by ' + @SortColumn + ' ' + @SortType + '        
        
  SELECT        
   tout.row_seq,        
   tout.StudioName,        
   tout.StudioId,        
   tout.UserId,        
   tout.UserName,        
   FORMAT(tout.createdat, ''dd/MM/yyyy'') AS CreatedAt,        
   tout.ExportTime,        
   tout.NoOfItems,        
tout.CompletedPercentage ,        
   tout.CompletedItems,        
   tout.ReviewedPercentage,         
   tout.ReviewedItems,        
   tout.ExportBy,        
   tout.ReviewedBy,        
   tout.CompletedBy,        
   tout.IsImportToLinnworks,        
   tout.FolderName,         
   pb.CompletedPercentage AS CompletedPercentageForImage,        
   tout.createdat AS created_at,      
   AssignedUsers,      
   Tags,
   CASE WHEN tout.ImaginaryAdditionProgress > 100 THEN 100 ELSE ROUND(tout.ImaginaryAdditionProgress, 0) END AS ImaginaryAdditionProgress
  FROM #tmp_output tout        
   LEFT OUTER JOIN ProgressBarDetail pb ON pb.FolderName=tout.FolderName        
  WHERE row_seq>'+CAST(@start_count AS NVARCHAR) +        
  ' order by row_seq '        
        
   EXEC sp_executesql @sql_str           
     
        
  SELECT @total AS total        
   ,@Page AS [page]        
   ,@Size AS [size]        
   ,@SortColumn AS [sortColumn]        
   ,@SortType AS [sortType]        
        
        
  DROP TABLE #tmp_First        
  DROP TABLE #tmp_two        
END