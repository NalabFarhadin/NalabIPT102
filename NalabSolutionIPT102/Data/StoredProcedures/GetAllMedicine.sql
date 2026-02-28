CREATE PROCEDURE [dbo].[GetAllMedicine]
	AS
BEGIN
    

    SELECT 
        MedicineId,
        MedicineCode,
        MedicineTitle,
        MedicineCredit
    FROM Medicine
    ORDER BY MedicineCode DESC;
END
GO