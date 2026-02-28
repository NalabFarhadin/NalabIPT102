CREATE PROCEDURE [dbo].[UpdateMedicine]
	@MedicineId NVARCHAR(50),
    @MedicineCode NVARCHAR(50),
    @MedicineTitle NVARCHAR(200),
    @MedicineCredit FLOAT
AS
BEGIN
    UPDATE Medicines
    SET 
        MedicineCode = @MedicineCode,
        MedicineTitle = @MedicineTitle,
        MedicineCredit = @MedicineCredit
    WHERE MedicineId = @MedicineId
END
GO
