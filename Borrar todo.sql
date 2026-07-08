USE HELADERIA_BD;
GO

-- 1. Deshabilitar temporalmente TODAS las restricciones de llaves foráneas
EXEC sp_MSforeachtable 'ALTER TABLE ? NOCHECK CONSTRAINT ALL';

-- 2. Eliminar los datos de TODAS las tablas de la base de datos
EXEC sp_MSforeachtable 'DELETE FROM ?';

-- 3. Reiniciar la semilla IDENTITY a 0 SOLO en las tablas que poseen esta propiedad
-- (Si se reinicia a 0, el próximo registro insertado tendrá el ID 1)
EXEC sp_MSforeachtable '
IF OBJECTPROPERTY(OBJECT_ID(''?''), ''TableHasIdentity'') = 1 
BEGIN 
    DBCC CHECKIDENT (''?'', RESEED, 0); 
END';

-- 4. Volver a habilitar y verificar TODAS las restricciones de llaves foráneas
EXEC sp_MSforeachtable 'ALTER TABLE ? WITH CHECK CHECK CONSTRAINT ALL';
GO