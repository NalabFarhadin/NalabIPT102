CREATE PROCEDURE [dbo].[SearchMedicine]
	@Keyword NVARCHAR(100)
AS
BEGIN
    SELECT * FROM Medicine
    WHERE MedicineTitle LIKE '%' + @Keyword + '%'
       OR MedicineCode LIKE '%' + @Keyword + '%'
    ORDER BY MedicineTitle ASC
END
GO
