CREATE TABLE [dbo].[Medicine]
(
    MedicineId NVARCHAR(50) PRIMARY KEY,
    MedicineCode NVARCHAR(50) NOT NULL,
    MedicineTitle NVARCHAR(200) NOT NULL,
    MedicineCredit FLOAT NOT NULL
);
GO