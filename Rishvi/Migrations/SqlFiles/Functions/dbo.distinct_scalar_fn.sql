IF OBJECT_ID('distinct_scalar_fn', 'FN') IS NOT NULL
    DROP FUNCTION dbo.distinct_scalar_fn
GO

CREATE FUNCTION dbo.distinct_scalar_fn (@input_str nvarchar(max))
RETURNS NVARCHAR(MAX) AS
BEGIN
    declare @output_string nvarchar(max)
	declare @input_table table(name nvarchar(max))

	insert into @input_table(name)
	select distinct value from STRING_SPLIT(@input_str,',')

	SET @output_string=(select STRING_AGG(name,',') from @input_table)


    RETURN @output_string
END
