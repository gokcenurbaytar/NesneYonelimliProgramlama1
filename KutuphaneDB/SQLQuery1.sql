CREATE DATABASE KutuphaneDB;
GO
USE KutuphaneDB;
GO

-- 1. Tablo: Kitaplar
CREATE TABLE Kitaplar (
    KitapID INT PRIMARY KEY IDENTITY(1,1),
    KitapAdi NVARCHAR(100) NOT NULL,
    Yazar NVARCHAR(100) NOT NULL,
    Tur NVARCHAR(50),
    StokAdedi INT NOT NULL
);

-- 2. Tablo: Üyeler
CREATE TABLE Uyeler (
    UyeID INT PRIMARY KEY IDENTITY(1,1),
    AdSoyad NVARCHAR(100) NOT NULL,
    Telefon NVARCHAR(20),
    Eposta NVARCHAR(100)
);

-- 3. Tablo: Ödünç İşlemleri
CREATE TABLE Odunc (
    OduncID INT PRIMARY KEY IDENTITY(1,1),
    UyeID INT FOREIGN KEY REFERENCES Uyeler(UyeID),
    KitapID INT FOREIGN KEY REFERENCES Kitaplar(KitapID),
    AlisTarihi DATETIME NOT NULL,
    IadeTarihi DATETIME NULL,
    Durum NVARCHAR(20) NOT NULL -- 'Ödünçte' veya 'İade Edildi'
);