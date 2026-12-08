IF DB_ID('AkilliMagaza_DB') IS NULL
BEGIN
    CREATE DATABASE AkilliMagaza_DB;
END
GO

USE AkilliMagaza_DB;
GO

IF OBJECT_ID('dbo.SatisDetaylari', 'U') IS NOT NULL DROP TABLE dbo.SatisDetaylari;
IF OBJECT_ID('dbo.Satislar', 'U') IS NOT NULL DROP TABLE dbo.Satislar;
IF OBJECT_ID('dbo.Urunler', 'U') IS NOT NULL DROP TABLE dbo.Urunler;
IF OBJECT_ID('dbo.Musteriler', 'U') IS NOT NULL DROP TABLE dbo.Musteriler;
IF OBJECT_ID('dbo.Subeler', 'U') IS NOT NULL DROP TABLE dbo.Subeler;
GO

CREATE TABLE dbo.Subeler (
    SubeID INT IDENTITY(1,1) PRIMARY KEY,
    SubeAdi NVARCHAR(100) NOT NULL,
    Sehir NVARCHAR(50) NOT NULL
);

CREATE TABLE dbo.Urunler (
    UrunID INT IDENTITY(1,1) PRIMARY KEY,
    UrunAdi NVARCHAR(120) NOT NULL,
    Kategori NVARCHAR(60) NOT NULL,
    AlisFiyati DECIMAL(10,2) NOT NULL CHECK (AlisFiyati >= 0),
    SatisFiyati DECIMAL(10,2) NOT NULL CHECK (SatisFiyati >= 0),
    MevcutStok INT NOT NULL DEFAULT 0 CHECK (MevcutStok >= 0)
);

CREATE TABLE dbo.Musteriler (
    MusteriID INT IDENTITY(1,1) PRIMARY KEY,
    AdSoyad NVARCHAR(100) NOT NULL,
    KayitTarihi DATE NOT NULL,
    Sehir NVARCHAR(50) NULL
);

CREATE TABLE dbo.Satislar (
    SatisID INT IDENTITY(1,1) PRIMARY KEY,
    MusteriID INT NOT NULL REFERENCES dbo.Musteriler(MusteriID),
    SubeID INT NOT NULL REFERENCES dbo.Subeler(SubeID),
    IslemTarihi DATETIME NOT NULL,
    Durum NVARCHAR(20) NOT NULL DEFAULT 'Tamamlandi'
        CHECK (Durum IN ('Tamamlandi', 'Iptal', 'Iade'))
);

CREATE TABLE dbo.SatisDetaylari (
    DetayID INT IDENTITY(1,1) PRIMARY KEY,
    SatisID INT NOT NULL REFERENCES dbo.Satislar(SatisID),
    UrunID INT NOT NULL REFERENCES dbo.Urunler(UrunID),
    Adet INT NOT NULL CHECK (Adet > 0),
    BirimFiyat DECIMAL(10,2) NOT NULL CHECK (BirimFiyat >= 0)
);
GO