USE ETrgovina;
GO

CREATE TABLE Kategorija (
    KategorijaID INT IDENTITY(1,1) PRIMARY KEY,
    Naziv NVARCHAR(100) NOT NULL UNIQUE
);
GO

CREATE TABLE Drzava (
    DrzavaID INT IDENTITY(1,1) PRIMARY KEY,
    Naziv NVARCHAR(100) NOT NULL UNIQUE
);
GO

CREATE TABLE Proizvod (
    ProizvodID INT IDENTITY(1,1) PRIMARY KEY,
    Naziv NVARCHAR(100) NOT NULL,
    Opis NVARCHAR(MAX) NULL,
    Cijena DECIMAL(10,2) NOT NULL CHECK (Cijena >= 0),
    SlikaPath NVARCHAR(255) NULL,
    KategorijaID INT NOT NULL,
    CONSTRAINT FK_Proizvod_Kategorija 
        FOREIGN KEY (KategorijaID)
        REFERENCES Kategorija(KategorijaID)
        ON DELETE CASCADE
);
GO

CREATE TABLE ProizvodDrzava (
    ProizvodID INT NOT NULL,
    DrzavaID INT NOT NULL,
    PRIMARY KEY (ProizvodID, DrzavaID),
    CONSTRAINT FK_ProizvodDrzava_Proizvod 
        FOREIGN KEY (ProizvodID)
        REFERENCES Proizvod(ProizvodID)
        ON DELETE CASCADE,
    CONSTRAINT FK_ProizvodDrzava_Drzava 
        FOREIGN KEY (DrzavaID)
        REFERENCES Drzava(DrzavaID)
        ON DELETE CASCADE
);
GO

CREATE TABLE Korisnik (
    KorisnikID INT IDENTITY(1,1) PRIMARY KEY,
    Guid UNIQUEIDENTIFIER DEFAULT NEWID() NOT NULL,
    Ime NVARCHAR(50) NOT NULL,
    Prezime NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    LozinkaHash NVARCHAR(MAX) NOT NULL,
    LozinkaSalt NVARCHAR(MAX) NULL,
    Uloga NVARCHAR(20) DEFAULT 'Korisnik'
);
GO

CREATE TABLE Narudzba (
    NarudzbaID INT IDENTITY(1,1) PRIMARY KEY,
    DatumKreiranja DATETIME DEFAULT GETDATE(),
    KorisnikID INT NOT NULL,
    UkupnaCijena DECIMAL(10,2) DEFAULT 0 CHECK (UkupnaCijena >= 0),
    CONSTRAINT FK_Narudzba_Korisnik 
        FOREIGN KEY (KorisnikID)
        REFERENCES Korisnik(KorisnikID)
        ON DELETE CASCADE
);
GO

CREATE TABLE NarudzbaProizvod (
    NarudzbaID INT NOT NULL,
    ProizvodID INT NOT NULL,
    Kolicina INT DEFAULT 1 CHECK (Kolicina > 0),
    PRIMARY KEY (NarudzbaID, ProizvodID),
    CONSTRAINT FK_NarudzbaProizvod_Narudzba 
        FOREIGN KEY (NarudzbaID)
        REFERENCES Narudzba(NarudzbaID)
        ON DELETE CASCADE,
    CONSTRAINT FK_NarudzbaProizvod_Proizvod 
        FOREIGN KEY (ProizvodID)
        REFERENCES Proizvod(ProizvodID)
        ON DELETE CASCADE
);
GO

CREATE TABLE Logovi (
    LogID INT IDENTITY(1,1) PRIMARY KEY,
    Tip NVARCHAR(50),
    Poruka NVARCHAR(MAX),
    Datum DATETIME DEFAULT GETDATE(),
    KorisnikID INT NULL,
    CONSTRAINT FK_Logovi_Korisnik 
        FOREIGN KEY (KorisnikID)
        REFERENCES Korisnik(KorisnikID)
);
GO