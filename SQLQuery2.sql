CREATE DATABASE AracKiralamaDB;
GO

USE AracKiralamaDB;
GO

CREATE TABLE Araclar (
    AracId INT IDENTITY(1,1) PRIMARY KEY,
    Marka NVARCHAR(50) NOT NULL,
    Model NVARCHAR(50) NOT NULL,
    Renk NVARCHAR(30) NOT NULL,
    UretimYili INT NOT NULL,
    GunlukUcret DECIMAL(10,2) NOT NULL,
    KapiSayisi INT NOT NULL,
    YakitTuru NVARCHAR(30) NOT NULL,
    VitesTuru NVARCHAR(30) NOT NULL,
    Durum NVARCHAR(20) NOT NULL DEFAULT 'Müsait'
);
GO

CREATE TABLE Kiralamalar (
    KiralamaId INT IDENTITY(1,1) PRIMARY KEY,
    AracId INT NOT NULL,
    MusteriAdSoyad NVARCHAR(100) NOT NULL,
    Telefon NVARCHAR(20) NULL,
    BaslangicTarihi DATE NOT NULL,
    GunSayisi INT NOT NULL,
    ToplamUcret DECIMAL(10,2) NOT NULL,
    TeslimDurumu NVARCHAR(20) NOT NULL DEFAULT 'Kirada',
    CONSTRAINT FK_Kiralamalar_Araclar FOREIGN KEY (AracId) REFERENCES Araclar(AracId)
);
GO