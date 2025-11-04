
/*
================================================================================
DESCRIPCIÓN GENERAL:
Js_TestDB es una base de datos diseñada para centralizar la lógica de acceso a 
datos mediante procedimientos almacenados (Stored Procedures). Incluye CRUD 
para las tablas principales: JS_Mn_Money (monedas), JS_Us_UserAccount (usuarios) 
y JS_Br_Branch (sucursales). 

También incorpora auditoría de acciones críticas del sistema, como el registro 
de usuarios al iniciar sesión, almacenando IP, usuario, observación y fecha.

El objetivo es mantener trazabilidad, facilitar la integración con la capa de 
servicios de la aplicación y garantizar escalabilidad y control de integridad 
referencial.
================================================================================*/

CREATE PROCEDURE JS_SP_ValidatorLogin
   @User NVARCHAR(50),
   @Password NVARCHAR(255)
AS   
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
 
        BEGIN TRANSACTION;

        DECLARE @UserId NVARCHAR(50);
        DECLARE @Pass NVARCHAR(255);
        DECLARE @CountLogged INT = 0;

        SELECT 
            @UserId = u.[User],
            @Pass = u.[Password],
            @CountLogged = 1
        FROM Js_TestDB.dbo.JS_Us_UserAccount u 
        WHERE u.[User] = @User 
          AND u.[Password] = @Password 
          AND u.Enabled = 1;

        IF @CountLogged = 0
        BEGIN
            RAISERROR('Usuario no encontrado, por favor intentelo de nuevo.', 16, 1);
        END

        SELECT TOP 1 
            v.FirstName,
            v.LastName,
            v.RoutePhoto,
            v.BirthDay,
            v.Role
        FROM JS_UserInformationLoggedView v 
        WHERE v.[User] = @UserId 
          AND v.[Password] = @Pass;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE JS_SP_GetAllBranch
   @Username NVARCHAR(50)
AS   
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
 
        BEGIN TRANSACTION;

        DECLARE @Id INT;
        DECLARE @RollCode NVARCHAR(10);

        SELECT TOP 1 @Id = u.Id, @RollCode = u.Role FROM Js_TestDB.dbo.JS_Us_UserAccount u WHERE u.[User] = @Username AND u.Enabled = 1;


        SELECT 
        v.Id,
        v.Descripcion,
        v.Direccion,
        v.Identificacion,
        v.nameMoney AS NameMoney,
        v.[User],
        v.NameUser,
        v.Id,
        v.FechaCreacion,
        v.IdMoney,
        v.IdUser
        FROM JS_InformationBranchForUserView v WHERE (@RollCode <> 'User' OR v.IdUser = @id); 

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE JS_SP_InsertBranch
   @Codigo NVARCHAR(255),
   @Descripcion NVARCHAR(200), 
   @Direccion NVARCHAR(250),
   @Identificacion NVARCHAR(50), 
   @FechaCreacion DATETIME, 
   @MonedaId INT,
   @UserId INT
AS   
BEGIN
    SET NOCOUNT ON;

 INSERT INTO [Js_TestDB].[dbo].[JS_Br_Branch] 
([Codigo],[Descripcion],[Direccion],[Identificacion],[FechaCreacion],[MonedaId],[UserId])
VALUES (@Codigo, @Descripcion, @Direccion, @Identificacion, @FechaCreacion, @MonedaId, @UserId);

END
GO

CREATE PROCEDURE JS_SP_UpdateBranch
   @Id INT,
   @Descripcion NVARCHAR(200), 
   @Direccion NVARCHAR(250),
   @Identificacion NVARCHAR(50), 
   @FechaCreacion DATETIME, 
   @MonedaId INT,
   @UserId INT
AS   
BEGIN
    SET NOCOUNT ON;

    UPDATE [Js_TestDB].[dbo].[JS_Br_Branch]
    SET 
        Descripcion = @Descripcion,
        Direccion = @Direccion,
        Identificacion = @Identificacion,
        FechaCreacion = @FechaCreacion,
        MonedaId = @MonedaId,
        UserId = @UserId
    WHERE Id = @Id; 

END
GO

CREATE PROCEDURE JS_SP_DeleteBranch
   @Id INT
AS   
BEGIN
    SET NOCOUNT ON;



    UPDATE [Js_TestDB].[dbo].[JS_Br_Branch]
    SET 
        Enabled = 0
    WHERE Id = @Id AND Enabled = 1; 

END
GO

CREATE PROCEDURE JS_SP_GetAllMoney AS   
BEGIN
    SET NOCOUNT ON;

-- Crear una tabla temporal para manejar en memoria la información.
   CREATE TABLE #TempJS_Mn_Money
(
    Id INT NOT NULL PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Simbolo NVARCHAR(10) NOT NULL
);

INSERT INTO #TempJS_Mn_Money (Id,Nombre,Simbolo)
SELECT m.Id,m.Nombre,m.Simbolo FROM Js_TestDB.dbo.JS_Mn_Money m WHERE m.Enabled = 1;

-- Se pagina la información ya que si se satura podemos manejar una paginacion desde BD.
SELECT TOP 100 tm.Id,tm.Nombre,tm.Simbolo FROM #TempJS_Mn_Money tm ORDER BY tm.Nombre ASC;

DROP TABLE #TempJS_Mn_Money;

END
GO


CREATE PROCEDURE JS_SP_InsertMoney @Nombre NVARCHAR(100),@Simbolo NVARCHAR(10)
AS   
BEGIN
    SET NOCOUNT ON;

    DECLARE @CountValidator INT = 0;

    SELECT @CountValidator = COUNT(*) FROM Js_TestDB.dbo.JS_Mn_Money m WHERE m.Nombre = @Nombre OR m.Simbolo = @Simbolo;

      IF @CountValidator > 0
        BEGIN
            RAISERROR('Ya se encuentra información relacionada.', 16, 1);
      END

       INSERT INTO [Js_TestDB].[dbo].JS_Mn_Money(Nombre,Simbolo)
       SELECT @Nombre,@Simbolo;
END
GO


CREATE PROCEDURE JS_SP_UpdateMoney 
@Id INT,@Nombre NVARCHAR(100),@Simbolo NVARCHAR(10)
AS   
BEGIN
    SET NOCOUNT ON;

     UPDATE [Js_TestDB].[dbo].[JS_Mn_Money]
SET 
    Nombre = @Nombre,
    Simbolo = @Simbolo
WHERE Id = @Id;

END
GO

CREATE PROCEDURE JS_SP_DeleteMoney 
@Id INT
AS   
BEGIN
    SET NOCOUNT ON;

    UPDATE [Js_TestDB].[dbo].JS_Mn_Money 
    SET 
        Enabled = 0
    WHERE Id = @Id AND Enabled = 1; 


END
GO

CREATE PROCEDURE JS_SP_GetAllUser AS   
BEGIN
    SET NOCOUNT ON;

-- Crear una tabla temporal para manejar en memoria la información.
   CREATE TABLE #TempUser
(
    Id INT NOT NULL PRIMARY KEY,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    [User] NVARCHAR(50) NOT NULL,
    Rol NVARCHAR(10) NOT NULL,
    RoutePhoto NVARCHAR(255) NULL,
    BirthDay DATE NOT NULL
);


INSERT INTO #TempUser (Id,FirstName,LastName,[User],Rol,RoutePhoto,BirthDay)
SELECT v.id,v.FirstName,v.LastName,v.[User],v.Role,IIF(v.RoutePhoto IS NULL,NULL,CONCAT('https://localhost:7105/files/',v.RoutePhoto)) AS [RoutePhoto],v.BirthDay 
FROM Js_TestDB.dbo.JS_Us_UserAccount v
WHERE v.Enabled = 1
 ORDER BY v.AuditDate;

-- Se pagina la información ya que si se satura podemos manejar una paginacion desde BD.
SELECT TOP 100 tm.Id,tm.FirstName,tm.LastName,tm.[User], tm.Rol AS Role,tm.RoutePhoto,tm.BirthDay FROM #TempUser tm ORDER BY tm.Id ASC;

DROP TABLE #TempUser;

END
GO



CREATE PROCEDURE JS_SP_InsertUser
   @FirstName NVARCHAR(255),
   @LastName NVARCHAR(200), 
   @RoutePhoto NVARCHAR(255),
   @User NVARCHAR(50), 
   @Password NVARCHAR(100), 
   @BirthDay DATE,
   @Role NVARCHAR(10)
AS   
BEGIN
    SET NOCOUNT ON;

 INSERT INTO [Js_TestDB].[dbo].JS_Us_UserAccount 
([FirstName],[LastName],[RoutePhoto],[User],[Password],[BirthDay],[Role])
VALUES (@FirstName, @LastName, @RoutePhoto, @User, @Password, @BirthDay, @Role);

END
GO

CREATE PROCEDURE JS_SP_UpdateUser
   @Id INT,
   @FirstName NVARCHAR(255),
   @LastName NVARCHAR(200), 
   @RoutePhoto NVARCHAR(255),
   @BirthDay DATE,
   @Role NVARCHAR(10)
AS   
BEGIN
     SET NOCOUNT ON;

    UPDATE [Js_TestDB].[dbo].[JS_Us_UserAccount]
    SET 
        [FirstName] = @FirstName,
        [LastName] = @LastName,
        [RoutePhoto] = @RoutePhoto,
        [BirthDay] = @BirthDay,
        [Role] = @Role
    WHERE [Id] = @Id;
END
GO

CREATE PROCEDURE JS_SP_DeleteUser 
@Id INT
AS   
BEGIN
    SET NOCOUNT ON;

    UPDATE [Js_TestDB].[dbo].[JS_Us_UserAccount] 
    SET 
        Enabled = 0
    WHERE Id = @Id AND Enabled = 1; 


END
GO

CREATE PROCEDURE JS_SP_GetDashboardInitial
@User NVARCHAR(50)
AS   
BEGIN
    SET NOCOUNT ON;

    DECLARE @Id INT = 0;

    SELECT TOP 1 @Id = u.Id FROM Js_TestDB.dbo.JS_Us_UserAccount u 
    WHERE u.[User] = @User AND u.Enabled = 1;

    -- Cantidad de sucursales

    SELECT COUNT(*) AS TotalBranch FROM [Js_TestDB].dbo.JS_Br_Branch b 
    WHERE b.UserId = @Id AND b.Enabled = 1;

    -- Cantidad Monedas por usuario 
    SELECT 
    m.Nombre AS Name,
    m.Simbolo AS Symbol,
    m.Id,
    CONCAT_WS(' ',u.FirstName,u.LastName) AS FullName
    FROM [Js_TestDB].dbo.JS_Mn_Money m 
    INNER JOIN [TestDb].dbo.JS_Br_Branch b ON b.MonedaId = m.Id AND b.Enabled = 1
    LEFT JOIN [TestDb].dbo.JS_Us_UserAccount u ON u.id = b.UserId AND u.Enabled = 1
    WHERE u.id = @Id;

END
GO


CREATE PROCEDURE JS_SP_Audit
   @Ip TEXT,
   @Observation TEXT,
   @Username NVARCHAR(100)
AS   
BEGIN
    SET NOCOUNT ON;

 INSERT INTO [Js_TestDB].[dbo].[JS_Au_Audit] (Ip,Observation,Username)
VALUES (@Ip, @Observation, @Username);

END
GO