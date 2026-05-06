
IF OBJECT_ID('GetSureSizing', 'P') IS NOT NULL
    DROP PROCEDURE dbo.GetSureSizing
GO

CREATE PROCEDURE GetSureSizing 
	@Gender AS NVARCHAR(100), 
	@Size AS NVARCHAR(100), 
	@EbayCategoryId AS NVARCHAR(100)
AS
BEGIN
		;WITH ExtendedFilterValue AS (
			SELECT 
				Id, 
				Gender, 
				Size, 
				EbayCategoryId, 
				TRY_CAST(ArmpitToArmpit AS FLOAT) AS ArmpitToArmpit,
				TRY_CAST([Length] AS FLOAT) AS [Length],
				TRY_CAST(CollarToHem AS FLOAT) AS CollarToHem,
				TRY_CAST(UKShoeSize AS FLOAT) AS UKShoeSize,
				TRY_CAST(Rise AS FLOAT) AS Rise,
				TRY_CAST(UsShoeSize AS FLOAT) AS UsShoeSize,
				TRY_CAST(SoleLength AS FLOAT) AS SoleLength,
				TRY_CAST(Height AS FLOAT) AS Height,
				TRY_CAST(Width AS FLOAT) AS Width,
				TRY_CAST(ChestSize AS FLOAT) AS ChestSize,
				TRY_CAST(Waist AS FLOAT) AS Waist,
				TRY_CAST(ArmpitToCuff AS FLOAT) AS ArmpitToCuff,
				TRY_CAST(EUShoeSize AS FLOAT) AS EUShoeSize,
				TRY_CAST(Circumference AS FLOAT) AS Circumference,
				TRY_CAST(HeelHight AS FLOAT) AS HeelHight
			FROM 
				ExtendedProperties
			WHERE 
				Gender = @Gender AND 
				Size = @Size AND 
				EbayCategoryId = @EbayCategoryId
		),

		MeanValues AS (
			SELECT
				Gender,
				Size,
				EbayCategoryId,
				ISNULL(AVG(CASE WHEN ArmpitToArmpit = 0 THEN NULL ELSE ArmpitToArmpit END),0) AS MeanArmpitToArmpit,
				ISNULL(AVG(CASE WHEN [Length] = 0 THEN NULL ELSE [Length] END ),0) AS MeanLength,
				ISNULL(AVG(CASE WHEN CollarToHem = 0 THEN NULL ELSE CollarToHem END ),0) AS MeanCollarToHem,
				ISNULL(AVG(CASE WHEN UKShoeSize = 0 THEN NULL ELSE UKShoeSize END ),0) AS MeanUKShoeSize,
				ISNULL(AVG(CASE WHEN Rise = 0 THEN NULL ELSE Rise END ),0) AS MeanRise,
				ISNULL(AVG(CASE WHEN UsShoeSize = 0 THEN NULL ELSE UsShoeSize END ),0) AS MeanUsShoeSize,
				ISNULL(AVG(CASE WHEN SoleLength = 0 THEN NULL ELSE SoleLength END ),0) AS MeanSoleLength,
				ISNULL(AVG(CASE WHEN Height = 0 THEN NULL ELSE Height END ),0) AS MeanHeight,
				ISNULL(AVG(CASE WHEN Width = 0 THEN NULL ELSE Width END ),0) AS MeanWidth,
				ISNULL(AVG(CASE WHEN ChestSize = 0 THEN NULL ELSE ChestSize END ),0) AS MeanChestSize,
				ISNULL(AVG(CASE WHEN Waist = 0 THEN NULL ELSE Waist END ),0) AS MeanWaist,
				ISNULL(AVG(CASE WHEN ArmpitToCuff = 0 THEN NULL ELSE ArmpitToCuff END ),0) AS MeanArmpitToCuff,
				ISNULL(AVG(CASE WHEN EUShoeSize = 0 THEN NULL ELSE EUShoeSize END ),0) AS MeanEUShoeSize,
				ISNULL(AVG(CASE WHEN Circumference = 0 THEN NULL ELSE Circumference END),0) AS MeanCircumference,
				ISNULL(AVG(CASE WHEN HeelHight = 0 THEN NULL ELSE HeelHight END),0) AS MeanHeelHeight
			FROM
				ExtendedFilterValue
			GROUP BY
				Gender,
				Size,
				EbayCategoryId
		)

		SELECT * 
		FROM MeanValues
END
GO
