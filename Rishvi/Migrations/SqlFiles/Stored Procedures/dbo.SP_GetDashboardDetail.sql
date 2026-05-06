IF OBJECT_ID('SP_GetDashboardDetail', 'P') IS NOT NULL
    DROP PROCEDURE dbo.SP_GetDashboardDetail
GO

--exec SP_GetDashboardDetail '2023-07-02','2023-07-02','917AC9F4-0C70-4C96-9C76-27D98659F4C2','917AC9F4-0C70-4C96-9C76-27D98659F4C2' -- admin-admin      
--exec SP_GetDashboardDetail '2021-07-01','2023-07-02','917AC9F4-0C70-4C96-9C76-27D98659F4C2','254F5C90-2396-4F8F-8D13-0203F1507701,A91780D7-9EB4-4813-9F0C-891371A70D47' -- admin-dhaval    
--exec SP_GetDashboardDetail '01-01-2021','01-01-2024','A91780D7-9EB4-4813-9F0C-891371A70D47','00000000-0000-0000-0000-000000000000' -- dhaval-all      
--exec SP_GetDashboardDetail '01-01-2021','01-01-2024','A91780D7-9EB4-4813-9F0C-891371A70D47','AA8D6D55-EB8A-465D-9A43-C34B0A635EAD' -- dhaval-manoj      
CREATE PROCEDURE SP_GetDashboardDetail      
(      
 @FROMDate DateTime,      
 @ToDate DateTime,      
 --@LoggedInUserId UniqueIdentifier,      
 @UserId NVarchar(max)      
      
)      
AS      
BEGIN      
      
 ---- Check User is Administrator      
 --Declare @IsAdministrator BIT     
 --SELECT @IsAdministrator=CASE WHEN count(*) > 0 THEN 1 ELSE 0 END       
 --FROM AdminUsersAdminRoles as AA      
 --INNER JOIN AdminRole as AR on AR.Id=AA.AdminRoleId      
 --WHERE AdminUserid=@LoggedInUserId AND AR.SystemName = 'Administrator'      
      
 -- Get Mapped User      
 CREATE TABLE #tempMappedUser (UserId UniqueIdentifier)          
           
 --IF(@IsAdministrator=1 AND @LoggedInUserId=@UserId)      
 --BEGIN      
 -- INSERT INTO #tempMappedUser (UserId)      
 -- SELECT Id FROM AdminUser       
 --END     
 --ELSE IF(@IsAdministrator=1 AND @LoggedInUserId !=@UserId)      
 --BEGIN    
 -- INSERT INTO #tempMappedUser (UserId)      
 -- Select value as tuple from string_split(@userId,',')    
 --END     
 --ELSE      
 --BEGIN      
 -- INSERT INTO #tempMappedUser (UserId)          
 -- SELECT UserId           
 -- FROM (           
 --  SELECT UserId FROM AdminUserMappings           
 --  where ParentUserId=@loggedInUserId          
 --  UNION           
 --  SELECT @loggedInUserId as UserId           
 -- ) as temp       
 --END      
 IF(@UserId IS NULL)
	BEGIN
		INSERT INTO #tempMappedUser (UserId)      
		SELECT Id FROM AdminUser  
	END
 ELSE
	BEGIN
		INSERT INTO #tempMappedUser (UserId)      
		Select value as tuple from string_split(@userId,',')    
	END
        
 DECLARE @StudioSubmissionCount INT      
 SELECT @StudioSubmissionCount=COUNT(*) FROM StudioForm as SF      
 Where CONVERT(DATE,CreatedAt) BETWEEN CONVERT(DATE,@FROMDate) AND CONVERT(DATE,@ToDate)      
 AND UserId in (SELECT UserId FROM #tempMappedUser)    
       
 DECLARE @DatabaseFormCreatedCount INT      
 SELECT @DatabaseFormCreatedCount=COUNT(*) FROM DatabaseForm as DF      
 Where CONVERT(DATE,CreatedAt) BETWEEN CONVERT(DATE,@FROMDate) AND CONVERT(DATE,@ToDate)      
 AND UserId in (SELECT UserId FROM #tempMappedUser)    
      
      
 DECLARE @DatabaseFormSubmissionCount INT      
 SELECT @DatabaseFormSubmissionCount=COUNT(*) FROM DatabaseForm as DF      
 Where CONVERT(DATE,CompletedTime) BETWEEN CONVERT(DATE,@FROMDate) AND CONVERT(DATE,@ToDate)      
 AND UserId in (SELECT UserId FROM #tempMappedUser)    
      
 DECLARE @DatabaseFormReviewCount INT      
 SELECT @DatabaseFormReviewCount=COUNT(*) FROM DatabaseForm as DF      
 Where CONVERT(DATE,ReviewTime) BETWEEN CONVERT(DATE,@FROMDate) AND CONVERT(DATE,@ToDate)      
 AND UserId in (SELECT UserId FROM #tempMappedUser)     
       
 SELECT @StudioSubmissionCount as StudioSubmissionCount,@DatabaseFormCreatedCount as DatabaseFormCreatedCount,@DatabaseFormSubmissionCount as DatabaseFormSubmissionCount,@DatabaseFormReviewCount as DatabaseFormReviewCount      
     
END 