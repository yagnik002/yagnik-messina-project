
IF OBJECT_ID('SyncExtendedProperties', 'P') IS NOT NULL
    DROP PROCEDURE dbo.SyncExtendedProperties
GO

CREATE PROCEDURE dbo.SyncExtendedProperties
	@data xml,
	@property nvarchar(100)
AS
BEGIN

	-- Create a temporary table to store parsed XML data
DECLARE @ParsedData TABLE (
    SKU NVARCHAR(100),
    PropertyValue NVARCHAR(100)
);

	-- Insert parsed XML data into the temporary table
	INSERT INTO @ParsedData (SKU, PropertyValue)
	SELECT 
		C.Cou.value('(ItemNumber/text())[1]', 'nvarchar(100)') AS SKU,
		C.Cou.value('(ProperyValue/text())[1]', 'nvarchar(100)') AS PropertyValue
	FROM @data.nodes('/DataList/Results') C(Cou);

	-- Update existing records
	UPDATE EX
	SET 
		ArmpitToArmpit = CASE WHEN @property = 'Armpit to armpit (inches)' AND EX.ArmpitToArmpit != PD.PropertyValue THEN PD.PropertyValue ELSE EX.ArmpitToArmpit END,
		[Length] = CASE WHEN @property = 'Length (inches)' AND EX.Length != PD.PropertyValue THEN PD.PropertyValue ELSE EX.Length END,
		CollarToHem = CASE WHEN @property IN( 'Collar to hem (inches)','Collar to Hem (inches)') AND EX.CollarToHem != PD.PropertyValue THEN PD.PropertyValue ELSE EX.CollarToHem END,
		UKShoeSize = CASE WHEN @property = 'UK Shoe Size' AND EX.UKShoeSize != PD.PropertyValue THEN PD.PropertyValue ELSE EX.UKShoeSize END,
		Rise = CASE WHEN @property IN ('Rise (inches)','Rise') AND EX.Rise != PD.PropertyValue THEN PD.PropertyValue ELSE EX.Rise END,
		UsShoeSize = CASE WHEN @property = 'US Shoe Size' AND EX.UsShoeSize != PD.PropertyValue THEN PD.PropertyValue ELSE EX.UsShoeSize END,
		SoleLength = CASE WHEN @property = 'Sole Length' AND EX.SoleLength != PD.PropertyValue THEN PD.PropertyValue ELSE EX.SoleLength END,
		Height = CASE WHEN @property = 'Height (inches)' AND EX.Height != PD.PropertyValue THEN PD.PropertyValue ELSE EX.Height END,
		Width = CASE WHEN @property = 'Width (inches)' AND EX.Width != PD.PropertyValue THEN PD.PropertyValue ELSE EX.Width END,
		ChestSize = CASE WHEN @property = 'Chest Size' AND EX.ChestSize != PD.PropertyValue THEN PD.PropertyValue ELSE EX.ChestSize END,
		Waist = CASE WHEN @property = 'Waist (inches)' AND EX.Waist != PD.PropertyValue THEN PD.PropertyValue ELSE EX.Waist END,
		ArmpitToCuff = CASE WHEN @property IN ('Armpit to cuff (inches)','armpit to cuff (inches)') AND EX.ArmpitToCuff != PD.PropertyValue THEN PD.PropertyValue ELSE EX.ArmpitToCuff END,
		EUShoeSize = CASE WHEN @property = 'EU Shoe Size' AND EX.EUShoeSize != PD.PropertyValue THEN PD.PropertyValue ELSE EX.EUShoeSize END,
		Circumference = CASE WHEN @property = 'Circumference (inches)' AND EX.Circumference != PD.PropertyValue THEN PD.PropertyValue ELSE EX.Circumference END,
		HeelHight = CASE WHEN @property = 'Heel Height (inches)' AND EX.HeelHight != PD.PropertyValue THEN PD.PropertyValue ELSE EX.HeelHight END,
		Gender = CASE WHEN @property = 'Gender' AND EX.Gender != PD.PropertyValue THEN PD.PropertyValue ELSE EX.Gender END,
		Size = CASE WHEN @property = 'Size' AND EX.Size != PD.PropertyValue THEN PD.PropertyValue ELSE EX.Size END,
		EbayCategoryId = CASE WHEN @property = 'eBay Category ID' AND EX.EbayCategoryId != PD.PropertyValue THEN PD.PropertyValue ELSE EX.EbayCategoryId END,
		LastUpdated = GETUTCDATE()
	FROM [dbo].[ExtendedProperties] EX
	INNER JOIN @ParsedData PD ON EX.SKU = PD.SKU;

	-- Insert new records
	INSERT INTO [dbo].[ExtendedProperties] ([SKU], [ArmpitToArmpit], [Length], [CollarToHem], [UKShoeSize], [Rise], [UsShoeSize], [SoleLength], [Height], [Width], [ChestSize], [Waist], [ArmpitToCuff], [EUShoeSize], [Circumference], [HeelHight], [Gender], [Size], [EbayCategoryId], [LastUpdated])
	SELECT 
		PD.SKU,
		CASE WHEN @property = 'Armpit to armpit (inches)' THEN PD.PropertyValue ELSE '' END,
		CASE WHEN @property = 'Length (inches)' THEN PD.PropertyValue ELSE '' END,
		CASE WHEN @property IN( 'Collar to hem (inches)','Collar to Hem (inches)') THEN PD.PropertyValue ELSE '' END,
		CASE WHEN @property = 'UK Shoe Size' THEN PD.PropertyValue ELSE '' END,
		CASE WHEN @property IN('Rise (inches)','Rise') THEN PD.PropertyValue ELSE '' END,
		CASE WHEN @property = 'US Shoe Size' THEN PD.PropertyValue ELSE '' END,
		CASE WHEN @property = 'Sole Length' THEN PD.PropertyValue ELSE '' END,
		CASE WHEN @property = 'Height (inches)' THEN PD.PropertyValue ELSE '' END,
		CASE WHEN @property = 'Width (inches)' THEN PD.PropertyValue ELSE '' END,
		CASE WHEN @property = 'Chest Size' THEN PD.PropertyValue ELSE '' END,
		CASE WHEN @property = 'Waist (inches)' THEN PD.PropertyValue ELSE '' END,
		CASE WHEN @property IN ('Armpit to cuff (inches)','armpit to cuff (inches)') THEN PD.PropertyValue ELSE '' END,
		CASE WHEN @property = 'EU Shoe Size' THEN PD.PropertyValue ELSE '' END,
		CASE WHEN @property = 'Circumference (inches)' THEN PD.PropertyValue ELSE '' END,
		CASE WHEN @property = 'Heel Height (inches)' THEN PD.PropertyValue ELSE '' END,
		CASE WHEN @property = 'Gender' THEN PD.PropertyValue ELSE '' END,
		CASE WHEN @property = 'Size' THEN PD.PropertyValue ELSE '' END,
		CASE WHEN @property = 'eBay Category ID' THEN PD.PropertyValue ELSE '' END,
		GETUTCDATE()
	FROM @ParsedData PD
	LEFT JOIN [dbo].[ExtendedProperties] EX ON EX.SKU = PD.SKU
	WHERE EX.SKU IS NULL;

END
GO

