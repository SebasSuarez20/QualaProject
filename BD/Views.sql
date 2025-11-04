
/*
================================================================================
VISTAS: JS_UserInformationLoggedView, JS_InformationBranchForUserView

DESCRIPCIÓN:
- JS_UserInformationLoggedView: Muestra información de usuarios habilitados 
  incluyendo nombre, apellido, foto, fecha de nacimiento, rol, usuario y contraseña.
- JS_InformationBranchForUserView: Muestra sucursales habilitadas con su 
  moneda y usuario responsable.

PROPÓSITO:
- Facilitar consultas sobre usuarios activos y sucursales con datos relacionados.
================================================================================
*/


CREATE VIEW JS_UserInformationLoggedView
AS
SELECT COALESCE(u.FirstName,'') AS FirstName,COALESCE(u.LastName,'') AS LastName,
COALESCE(u.RoutePhoto,'') AS RoutePhoto,COALESCE(u.BirthDay,'') AS BirthDay,u.Role,
u.[Password],u.[User]
FROM [Js_TestDB].dbo.JS_Us_UserAccount u WHERE u.Enabled = 1;


CREATE VIEW JS_InformationBranchForUserView
AS
SELECT b.Descripcion,b.Direccion,b.Identificacion,m.Nombre AS NameMoney,CONCAT_WS(' ',u.FirstName,u.LastName) AS NameUser,
b.Id,u.[User],b.FechaCreacion AS FechaCreacion,m.Id AS IdMoney,u.Id AS IdUser
FROM Js_TestDB.dbo.JS_Br_Branch b
INNER JOIN Js_TestDB.dbo.JS_Mn_Money m ON m.Id = b.MonedaId AND m.Enabled = 1
LEFT JOIN Js_TestDB.dbo.JS_Us_UserAccount u ON u.Id = b.UserId AND u.Enabled = 1
WHERE b.Enabled = 1;
