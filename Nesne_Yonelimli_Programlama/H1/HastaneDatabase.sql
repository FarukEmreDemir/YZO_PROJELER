CREATE DATABASE HastaneRandevuDB;
GO

USE HastaneRandevuDB;
GO

CREATE TABLE Kisiler (
    KisiId INT IDENTITY(1,1) PRIMARY KEY,
    AdSoyad NVARCHAR(100) NOT NULL,
    TcNo CHAR(11) NOT NULL UNIQUE,
    Telefon NVARCHAR(20) NULL,
    DogumTarihi DATE NULL,
    KisiTuru NVARCHAR(20) NOT NULL
);
GO

CREATE TABLE Poliklinikler (
    PoliklinikId INT IDENTITY(1,1) PRIMARY KEY,
    Ad NVARCHAR(100) NOT NULL UNIQUE,
    MuayeneUcreti DECIMAL(10,2) NOT NULL
);
GO

CREATE TABLE Doktorlar (
    DoktorId INT IDENTITY(1,1) PRIMARY KEY,
    KisiId INT NOT NULL,
    PoliklinikId INT NOT NULL,
    Unvan NVARCHAR(50) NULL,
    CONSTRAINT FK_Doktorlar_Kisiler FOREIGN KEY (KisiId) REFERENCES Kisiler(KisiId),
    CONSTRAINT FK_Doktorlar_Poliklinikler FOREIGN KEY (PoliklinikId) REFERENCES Poliklinikler(PoliklinikId)
);
GO

CREATE TABLE Randevular (
    RandevuId INT IDENTITY(1,1) PRIMARY KEY,
    HastaKisiId INT NOT NULL,
    DoktorId INT NOT NULL,
    PoliklinikId INT NOT NULL,
    RandevuTarihi DATE NOT NULL,
    RandevuSaati TIME NOT NULL,
    Durum NVARCHAR(30) NOT NULL DEFAULT 'Beklemede',
    CONSTRAINT FK_Randevular_Hasta FOREIGN KEY (HastaKisiId) REFERENCES Kisiler(KisiId),
    CONSTRAINT FK_Randevular_Doktor FOREIGN KEY (DoktorId) REFERENCES Doktorlar(DoktorId),
    CONSTRAINT FK_Randevular_Poliklinik FOREIGN KEY (PoliklinikId) REFERENCES Poliklinikler(PoliklinikId)
);
GO

CREATE TABLE Muayeneler (
    MuayeneId INT IDENTITY(1,1) PRIMARY KEY,
    RandevuId INT NOT NULL,
    MuayeneTarihi DATETIME NOT NULL DEFAULT GETDATE(),
    TaniNotu NVARCHAR(500) NULL,
    HesaplananUcret DECIMAL(10,2) NOT NULL,
    CONSTRAINT FK_Muayeneler_Randevular FOREIGN KEY (RandevuId) REFERENCES Randevular(RandevuId)
);
GO

CREATE TABLE Receteler (
    ReceteId INT IDENTITY(1,1) PRIMARY KEY,
    MuayeneId INT NOT NULL,
    IlacBilgisi NVARCHAR(500) NOT NULL,
    Aciklama NVARCHAR(300) NULL,
    OlusturmaTarihi DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Receteler_Muayeneler FOREIGN KEY (MuayeneId) REFERENCES Muayeneler(MuayeneId)
);
GO

INSERT INTO Poliklinikler (Ad, MuayeneUcreti) VALUES
(N'Dahiliye', 500.00),
(N'Kadın Doğum', 650.00),
(N'Göz Hastalıkları', 550.00),
(N'Kardiyoloji', 700.00),
(N'Ortopedi', 600.00);
GO

INSERT INTO Kisiler (AdSoyad, TcNo, Telefon, DogumTarihi, KisiTuru) VALUES
(N'Dr. Ahmet Yılmaz', '10000000001', '05320000001', '1978-05-12', 'Doktor'),
(N'Dr. Elif Kaya', '10000000002', '05320000002', '1982-09-20', 'Doktor'),
(N'Dr. Mehmet Demir', '10000000003', '05320000003', '1975-02-14', 'Doktor'),
(N'Dr. Zeynep Şahin', '10000000004', '05320000004', '1985-11-03', 'Doktor'),
(N'Dr. Can Öztürk', '10000000005', '05320000005', '1980-07-19', 'Doktor'),
(N'Dr. Selin Arslan', '10000000006', '05320000006', '1988-03-25', 'Doktor'),
(N'Dr. Burak Aydın', '10000000007', '05320000007', '1979-12-08', 'Doktor'),
(N'Dr. Merve Koç', '10000000008', '05320000008', '1986-06-30', 'Doktor');
GO

INSERT INTO Doktorlar (KisiId, PoliklinikId, Unvan) VALUES
(1, 1, N'Uzm. Dr.'),
(2, 1, N'Uzm. Dr.'),
(3, 2, N'Op. Dr.'),
(4, 2, N'Uzm. Dr.'),
(5, 3, N'Uzm. Dr.'),
(6, 4, N'Doç. Dr.'),
(7, 5, N'Op. Dr.'),
(8, 3, N'Uzm. Dr.');
GO

INSERT INTO Kisiler (AdSoyad, TcNo, Telefon, DogumTarihi, KisiTuru) VALUES
(N'Kerem Yıldız', '20000000001', '05550000001', '1995-01-10', 'Hasta'),
(N'Ayşe Çelik', '20000000002', '05550000002', '1998-04-22', 'Hasta'),
(N'Emre Korkmaz', '20000000003', '05550000003', '1992-08-15', 'Hasta'),
(N'Buse Yalçın', '20000000004', '05550000004', '2001-12-05', 'Hasta'),
(N'Mert Aksoy', '20000000005', '05550000005', '1990-03-18', 'Hasta'),
(N'Deniz Polat', '20000000006', '05550000006', '1997-07-27', 'Hasta'),
(N'İrem Güneş', '20000000007', '05550000007', '2003-10-09', 'Hasta'),
(N'Hakan Bulut', '20000000008', '05550000008', '1987-06-14', 'Hasta'),
(N'Ceren Kurt', '20000000009', '05550000009', '1999-02-28', 'Hasta'),
(N'Kaan Yavuz', '20000000010', '05550000010', '1994-09-11', 'Hasta');
GO