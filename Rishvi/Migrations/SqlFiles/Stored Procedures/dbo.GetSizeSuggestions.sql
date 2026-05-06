

IF OBJECT_ID('GetSizeSuggestions', 'P') IS NOT NULL
    DROP PROCEDURE dbo.GetSizeSuggestions
GO


CREATE PROCEDURE [dbo].[GetSizeSuggestions]
	@Gender AS NVARCHAR(100), 
	@EbayCategoryId AS NVARCHAR(100),
	@ArmpitToArmpit AS NVARCHAR(100),
	@Length AS NVARCHAR(100),
	@CollarToHem AS NVARCHAR(100),
	@UKShoeSize AS NVARCHAR(100),
	@Rise AS NVARCHAR(100),
	@UsShoeSize AS NVARCHAR(100),
	@SoleLength AS NVARCHAR(100),
	@Height AS NVARCHAR(100),
	@Width AS NVARCHAR(100),
	@ChestSize AS NVARCHAR(100),
	@Waist AS NVARCHAR(100),
	@ArmpitToCuff AS NVARCHAR(100),
	@EUShoeSize AS NVARCHAR(100),
	@Circumference AS NVARCHAR(100),
	@HeelHight AS NVARCHAR(100)
AS
BEGIN
	;WITH MainQuery AS (
		SELECT Size,
			TotalRecord,
			SumOfAllRecords,
			(TotalRecord * 100.0 / SumOfAllRecords) AS AccuracyPercentage
		FROM (
			SELECT
				Size,
				COUNT(*) AS TotalRecord,
				SUM(COUNT(*)) OVER () AS SumOfAllRecords
			FROM ExtendedProperties
			WHERE Gender = @Gender
					  AND EbayCategoryId = @EbayCategoryId
					  AND (ArmpitToArmpit=@ArmpitToArmpit OR ISNULL(@ArmpitToArmpit,'') = '')
					  AND ([Length]=@Length OR ISNULL(@Length,'') = '')
					  AND (CollarToHem=@CollarToHem OR ISNULL(@CollarToHem,'') = '')
					  AND (UKShoeSize=@UKShoeSize OR ISNULL(@UKShoeSize,'') = '')
					  AND (UsShoeSize=@UsShoeSize OR ISNULL(@UsShoeSize,'') = '')
					  AND (SoleLength=@SoleLength OR ISNULL(@SoleLength,'') = '')
					  AND (Height=@Height OR ISNULL(@Height,'') = '')
					  AND (Width=@Width OR ISNULL(@Width,'') = '')
					  AND (ChestSize=@ChestSize OR ISNULL(@ChestSize,'') = '')
					  AND (Waist=@Waist OR ISNULL(@Waist,'') = '')
					  AND (ArmpitToCuff=@ArmpitToCuff OR ISNULL(@ArmpitToCuff,'') = '')
					  AND (EUShoeSize=@EUShoeSize OR ISNULL(@EUShoeSize,'') = '')
					  AND (Circumference=@Circumference OR ISNULL(@Circumference,'') = '')
					  AND (HeelHight=@HeelHight OR ISNULL(@HeelHight,'') = '')
			GROUP BY Size
		) AS subquery
	 ) 

	 SELECT * FROM
	 (
		SELECT * FROM MainQuery
		WHERE (SELECT COUNT(*) FROM MainQuery) > 0
		UNION ALL
		SELECT Size,
			TotalRecord,
			SumOfAllRecords,
			(TotalRecord * 100.0 / SumOfAllRecords) AS AccuracyPercentage
		FROM (
			SELECT
				Size,
				COUNT(*) AS TotalRecord,
				SUM(COUNT(*)) OVER () AS SumOfAllRecords
			FROM ExtendedProperties
			WHERE Gender = @Gender
					  AND EbayCategoryId = @EbayCategoryId
			GROUP BY Size
		) AS T
		WHERE (SELECT COUNT(*) FROM MainQuery) = 0
	 ) AS T1
	 ORDER BY TotalRecord DESC
END
