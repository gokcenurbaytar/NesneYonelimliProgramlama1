USE AracKiralamaDB;
GO

UPDATE Kiralamalar
SET TeslimDurumu = N'Teslim Alındı'
WHERE TeslimDurumu = N'Teslim Edildi';