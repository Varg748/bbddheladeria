-- 1. CRUD Para la tabla Categoria (Añado un ejemplo base)
CREATE PROCEDURE SP_Categoria_I
	@pnombre varchar(20),
	@pdescripcion varchar(70),
	@pestado char(1)
AS
BEGIN
	INSERT INTO dbo.Categoria (nombre, descripcion, estado)
	VALUES(@pnombre, @pdescripcion, @pestado)
END
GO

-- 2. CRUD Para la tabla Helado (Corregido: Manejo real de errores)
CREATE PROCEDURE SP_Helado_I
	@pcod_helado char(3),
	@pid_categ int,
	@pnombre varchar(100),
	@pcomposicion varchar(255),
	@pstock int,
	@pprecio smallmoney
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY
			INSERT INTO dbo.Helado (cod_helado, id_categ, nombre, composicion, stock_actual, precio)
			VALUES(@pcod_helado, @pid_categ, @pnombre, @pcomposicion, @pstock, @pprecio)
			COMMIT
		END TRY
		BEGIN CATCH
			ROLLBACK;
			THROW; -- CRÍTICO: Propaga el error hacia el backend.
		END CATCH	
END
GO

CREATE PROCEDURE SP_Helado_U
	@pcod_helado char(3),
	@pid_categ int,
	@pnombre varchar(100),
	@pcomposicion varchar(255),
	@pstock int,
	@pprecio smallmoney
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY
			UPDATE dbo.Helado SET
			id_categ = @pid_categ, 
			nombre = @pnombre, 
		    composicion = @pcomposicion, 
			stock_actual = @pstock, 
			precio = @pprecio
			WHERE cod_helado = @pcod_helado
			COMMIT
		END TRY
		BEGIN CATCH
			ROLLBACK;
			THROW;
		END CATCH	
END
GO

CREATE PROCEDURE SP_Helado_D
	@pcod_helado char(3)	
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY
			DELETE FROM dbo.Helado 
			WHERE cod_helado = @pcod_helado
			COMMIT
		END TRY
		BEGIN CATCH
			ROLLBACK;
			THROW;
		END CATCH	
END
GO

-- 3. Procedimiento de Autenticación
CREATE PROCEDURE SP_Autenticar
	@pusuario varchar(30),
	@ppassword varchar(100)
AS
BEGIN
	BEGIN TRAN
		BEGIN TRY
			SELECT u.id_usuario, e.apellido, e.nombre, u.nombre as usuario, u.nivel, u.estado
			FROM Usuario as u
			INNER JOIN Empleado as e ON u.cod_empleado = e.cod_empleado
			WHERE u.nombre = @pusuario AND u.clave = @ppassword
			COMMIT
		END TRY
		BEGIN CATCH
			ROLLBACK;
			THROW;
		END CATCH
END
GO