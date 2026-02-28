CREATE PROCEDURE [dbo].[DeleteMedicine]
	@MedicineId NVARCHAR(50)
AS
BEGIN
    DELETE FROM Medicine
    WHERE MedicineId = @MedicineId
END
GO