-- ======================================================
-- Script completo: Js_TestDB
-- Descripción: Base de datos para gestión de usuarios, sucursales, monedas y auditoría
-- ======================================================


CREATE DATABASE Js_TestDB;
-- ======================================================
-- Tabla: JS_Mn_Money
-- Descripción: Catálogo de monedas disponibles
-- ======================================================

CREATE TABLE JS_Mn_Money
(
    Id INT IDENTITY(1,1) PRIMARY KEY, 
    Nombre NVARCHAR(100) NOT NULL,    
    Simbolo NVARCHAR(10) NOT NULL,     
    Enabled BIT NOT NULL DEFAULT 1,         
    AuditDate DATETIME NOT NULL DEFAULT GETDATE() 

      CONSTRAINT UQ_JS_Mn_Money UNIQUE (Nombre,Simbolo)
);

-- ======================================================
-- Tabla: JS_Us_UserAccount
-- Descripción: Información de los usuarios
-- ======================================================

CREATE TABLE JS_Us_UserAccount
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    RoutePhoto NVARCHAR(255) NULL,
    [User] NVARCHAR(50) NOT NULL,
    Password NVARCHAR(255) NOT NULL,
    BirthDay DATE NOT NULL,
    Role NVARCHAR(10) NOT NULL,  -- Nuevo campo Role
    Enabled BIT NOT NULL DEFAULT 1,
    AuditDate DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT CHK_JS_Us_UserAccount_BirthDay CHECK (BirthDay <= CAST(GETDATE() AS DATE)),
    CONSTRAINT CHK_JS_Us_UserAccount_Role CHECK (Role IN ('User','Admin'))
);

-- ======================================================
-- 4️⃣ Tabla: JS_Br_Branch
-- Descripción: Información de sucursales
-- ======================================================

CREATE TABLE JS_Br_Branch
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Codigo NVARCHAR(255) NOT NULL,
    Descripcion NVARCHAR(250) NOT NULL,
    Direccion NVARCHAR(250) NOT NULL,
    Identificacion NVARCHAR(50) NOT NULL,
    FechaCreacion DATETIME NOT NULL,
    MonedaId INT NOT NULL,
    UserId INT NOT NULL,
    Enabled BIT NOT NULL DEFAULT 1,
    AuditDate DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_JS_Br_Branch_Moneda FOREIGN KEY (MonedaId)
        REFERENCES JS_Mn_Money(Id),

           CONSTRAINT FK_JS_Br_Branch_User FOREIGN KEY (UserId)
        REFERENCES [JS_Us_UserAccount](Id),

    CONSTRAINT CHK_JS_Br_Branch_FechaCreacion CHECK (FechaCreacion >= CAST(GETDATE() AS DATE)),
    CONSTRAINT UQ_JS_Br_Branch_Identification UNIQUE (Identificacion)
);

-- ======================================================
-- 5️⃣ Tabla: JS_Au_Audit
-- Descripción: Auditoría de acciones del sistema de logueo.
-- ======================================================

CREATE TABLE JS_Au_Audit
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Ip TEXT NOT NULL,
    Observation TEXT NOT NULL,    
    Username NVARCHAR(100) NOT NULL,     
    Enabled BIT NOT NULL DEFAULT 1,         
    AuditDate DATETIME NOT NULL DEFAULT GETDATE() 
);



