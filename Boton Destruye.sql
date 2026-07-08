-- Cambiamos al contexto maestro del servidor
USE master;
GO

-- Verificamos si la base de datos existe
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'HELADERIA_BD')
BEGIN
    -- 1. Forzamos el cierre de cualquier conexión activa para evitar bloqueos
    ALTER DATABASE HELADERIA_BD SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    
    -- 2. Destruimos la base de datos y todo su contenido (Tablas, Vistas, SPs, Datos)
    DROP DATABASE HELADERIA_BD;
    
    PRINT 'Base de datos eliminada con éxito. Lista para reconstrucción.';
END
ELSE
BEGIN
    PRINT 'La base de datos no existe.';
END
GO