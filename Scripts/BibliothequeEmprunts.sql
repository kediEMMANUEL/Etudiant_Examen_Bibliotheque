/* ============================================================
   Base "legacy" BibliothequeEmprunts  (point de départ du Data First)
   À exécuter dans SSMS / Azure Data Studio / VS (SQL Server Object Explorer)
   sur l'instance (localdb)\MSSQLLocalDB.
   Les dates sont calculées par rapport à aujourd'hui : il y aura
   toujours des emprunts en retard.
   ============================================================ */
USE master;
GO
IF DB_ID(N'BibliothequeEmprunts') IS NOT NULL
BEGIN
    ALTER DATABASE BibliothequeEmprunts SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE BibliothequeEmprunts;
END
GO
CREATE DATABASE BibliothequeEmprunts;
GO
USE BibliothequeEmprunts;
GO

CREATE TABLE dbo.Membre
(
    MembreId        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Membre PRIMARY KEY,
    Nom             NVARCHAR(100) NOT NULL,
    Prenom          NVARCHAR(100) NOT NULL,
    Email           NVARCHAR(150) NOT NULL CONSTRAINT UQ_Membre_Email UNIQUE,
    DateInscription DATETIME2     NOT NULL,
    Actif           BIT           NOT NULL
);
GO

CREATE TABLE dbo.Emprunt
(
    EmpruntId           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Emprunt PRIMARY KEY,
    MembreId            INT           NOT NULL CONSTRAINT FK_Emprunt_Membre REFERENCES dbo.Membre(MembreId),
    LivreId             INT           NOT NULL,   -- référence LOGIQUE vers BibliothequeCF.dbo.Livres(Id) : pas de FK (autre base)
    DateEmprunt         DATETIME2     NOT NULL,
    DateRetourPrevue    DATETIME2     NOT NULL,
    DateRetourEffective DATETIME2     NULL
);
GO

INSERT INTO dbo.Membre (Nom, Prenom, Email, DateInscription, Actif) VALUES
(N'Tremblay',  N'Julie', N'julie.tremblay@mail.com',  '2023-09-01', 1),
(N'Gagnon',    N'Marc',  N'marc.gagnon@mail.com',     '2023-10-15', 1),
(N'Roy',       N'Sophie',N'sophie.roy@mail.com',      '2024-01-20', 1),
(N'Côté',      N'Luc',   N'luc.cote@mail.com',        '2024-02-11', 0),
(N'Bouchard',  N'Emma',  N'emma.bouchard@mail.com',   '2024-03-05', 1);
GO

DECLARE @T DATETIME2 = CAST(CAST(GETDATE() AS DATE) AS DATETIME2);

INSERT INTO dbo.Emprunt (MembreId, LivreId, DateEmprunt, DateRetourPrevue, DateRetourEffective) VALUES
(1, 5,  DATEADD(DAY, -30, @T), DATEADD(DAY, -16, @T), DATEADD(DAY, -12, @T)),  -- E1 retourné avec 4 j de retard
(1, 9,  DATEADD(DAY, -20, @T), DATEADD(DAY,  -6, @T), NULL),                    -- E2 EN COURS, retard 6 j
(2, 1,  DATEADD(DAY,  -5, @T), DATEADD(DAY,   9, @T), NULL),                    -- E3 EN COURS, dans les temps
(2, 7,  DATEADD(DAY, -40, @T), DATEADD(DAY, -26, @T), DATEADD(DAY, -27, @T)),  -- E4 retourné à temps
(3, 9,  DATEADD(DAY, -18, @T), DATEADD(DAY,  -4, @T), NULL),                    -- E5 EN COURS, retard 4 j
(3, 5,  DATEADD(DAY,  -3, @T), DATEADD(DAY,  11, @T), NULL),                    -- E6 EN COURS, dans les temps
(5, 3,  DATEADD(DAY, -25, @T), DATEADD(DAY, -11, @T), NULL),                    -- E7 EN COURS, retard 11 j
(5, 5,  DATEADD(DAY, -60, @T), DATEADD(DAY, -46, @T), DATEADD(DAY, -50, @T)),  -- E8 retourné à temps
(2, 5,  DATEADD(DAY, -90, @T), DATEADD(DAY, -76, @T), DATEADD(DAY, -80, @T)),  -- E9 retourné à temps
(1, 7,  DATEADD(DAY,-100, @T), DATEADD(DAY, -86, @T), DATEADD(DAY, -90, @T));  -- E10 retourné à temps
GO
