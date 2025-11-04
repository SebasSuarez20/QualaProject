
/*
================================================================================
TRIGGER: JS_TRG_Branch_ValidarFecha
TABLA: JS_Br_Branch
TIPO: AFTER INSERT, UPDATE (FOR)

DESCRIPCIÓN:
Este trigger valida que la columna FechaCreacion de la tabla JS_Br_Branch
nunca sea menor que la fecha actual al insertar o actualizar un registro.

FUNCIONAMIENTO:
- Se ejecuta automáticamente después de un INSERT o UPDATE sobre JS_Br_Branch.
- Accede a la tabla virtual "inserted" para revisar los registros afectados.
- Si algún registro tiene FechaCreacion < GETDATE(), se genera un error y se
  revierte la transacción con ROLLBACK.

OBJETIVO:
- Garantizar integridad de datos respecto a la fecha de creación de las sucursales.
- Evitar registros con fechas inconsistentes que podrían afectar reportes y auditoría.
================================================================================
*/

CREATE TRIGGER JS_TRG_Branch_ValidarFecha
ON JS_Br_Branch
FOR INSERT, UPDATE
AS
BEGIN
    IF EXISTS (
        SELECT 1
        FROM inserted -- accedemos a la tabla virtual que crea en memoria.
        WHERE FechaCreacion < CAST(GETDATE() AS DATE)
    )
    BEGIN
        RAISERROR('La fecha de creación no puede ser menor que la fecha actual.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;