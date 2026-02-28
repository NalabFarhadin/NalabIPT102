CREATE PROCEDURE [dbo].[AddMedicine]
	@MedicineId NVARCHAR(50),
    @MedicineCode NVARCHAR(50),
    @MedicineTitle NVARCHAR(200),
    @MedicineCredit FLOAT
AS
BEGIN
    INSERT INTO Medicine (MedicineId, MedicineCode, MedicineTitle, MedicineCredit)
    VALUES (@MedicineId, @MedicineCode, @MedicineTitle, @MedicineCredit)
END
GO