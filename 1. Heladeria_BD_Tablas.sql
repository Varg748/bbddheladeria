-- Crear Base de Datos
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'HELADERIA_BD')
BEGIN
    CREATE DATABASE HELADERIA_BD;
END
GO

USE HELADERIA_BD;
GO

-- 1. Tabla Ubigeo (Corregida: Autoreferencia para jerarquía)
IF (NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Ubigeo'))
BEGIN
    CREATE TABLE Ubigeo
    (
        cod_ubigeo char(6) PRIMARY KEY NOT NULL,
        descripcion varchar(70) NULL,
        cod_ubigeo_sup char(6) NULL,
        FOREIGN KEY (cod_ubigeo_sup) REFERENCES Ubigeo(cod_ubigeo)
    );
END
GO

-- 2. Tabla Cliente (Corregida: DATE en lugar de smalldatetime, VARCHAR en lugar de TEXT)
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Cliente')
BEGIN
    CREATE TABLE Cliente
    (
        cod_cliente char(5) NOT NULL,
        dni char(8) UNIQUE NOT NULL,
        apellido varchar(100) NOT NULL,
        nombre varchar(75) NOT NULL,
        direccion varchar(255) NULL, 
        celular varchar(9) UNIQUE NULL,
        email varchar(75) UNIQUE NULL,
        fec_nacimiento date NULL, 
        cod_ubigeo char(6) NOT NULL,
        
        CONSTRAINT PK_Cliente_cod_cliente PRIMARY KEY (cod_cliente),
        CONSTRAINT chk_email_format CHECK 
        (
            email LIKE '%_@__%.__%' AND 
            PATINDEX('%[^a-z0-9@._\-]%', REPLACE(email, '-', 'a')) = 0
        ),
        FOREIGN KEY (cod_ubigeo) REFERENCES Ubigeo(cod_ubigeo)
    );
END
GO

-- 3. Tabla Categoria
IF (NOT EXISTS (SELECT 1 FROM sys.tables WHERE NAME='Categoria'))
BEGIN
    CREATE TABLE Categoria
    (
        id_categ INT identity PRIMARY KEY NOT NULL,
        nombre VARCHAR(20) NOT NULL,
        descripcion varchar(70) NULL,
        estado CHAR(1) NOT NULL
    );
END
GO

-- 4. Tabla Empleado (Corregida: DATE y VARCHAR)
IF (NOT EXISTS (SELECT 1 FROM sys.tables WHERE NAME='Empleado'))
BEGIN
    CREATE TABLE Empleado
    (
        cod_empleado char(5) NOT NULL,
        dni char(8) UNIQUE NOT NULL,
        apellido varchar(100) NOT NULL,
        nombre varchar(75) NOT NULL,
        direccion varchar(255) NULL,
        celular varchar(12) UNIQUE NULL,
        email varchar(75) UNIQUE NULL,
        fec_nacimiento date NULL,
        cod_ubigeo char(6) NOT NULL,

        CONSTRAINT cod_empleado PRIMARY KEY (cod_empleado),
        FOREIGN KEY (cod_ubigeo) REFERENCES Ubigeo(cod_ubigeo)
    );
END
GO

-- 5. Tabla Horario
IF (NOT EXISTS (SELECT 1 FROM sys.tables WHERE NAME='Horario'))
BEGIN
    CREATE TABLE Horario
    (
        cod_horario char(3) PRIMARY KEY NOT NULL,
        descripcion varchar(35) NOT NULL
    );
END
GO

-- 6. Tabla Repartidor (Corregida: Coma faltante)
IF (NOT EXISTS (SELECT 1 FROM sys.tables WHERE NAME='Repartidor'))
BEGIN
    CREATE TABLE Repartidor
    (
        id_repartidor int identity PRIMARY KEY NOT NULL,
        apellido varchar(100) NOT NULL,
        nombre varchar(75) NOT NULL,
        direccion varchar(255) NULL,
        cod_ubigeo char(6) NOT NULL,
        
        FOREIGN KEY (cod_ubigeo) REFERENCES Ubigeo(cod_ubigeo)
    );
END
GO

-- 7. Tabla Helado (Corregida: Coma faltante)
IF (NOT EXISTS (SELECT 1 FROM sys.tables WHERE NAME='Helado'))
BEGIN
    CREATE TABLE Helado
    (
        cod_helado char(3) PRIMARY KEY NOT NULL,
        id_categ int NOT NULL,
        nombre varchar(100) NOT NULL,
        composicion varchar(255) NULL,
        stock_actual int NULL,
        precio smallmoney NULL,

        FOREIGN KEY (id_categ) REFERENCES Categoria(id_categ)
    );
END
GO

-- 8. Tabla Pedido (Corregida: Comas faltantes)
IF (NOT EXISTS (SELECT 1 FROM sys.tables WHERE NAME='Pedido'))
BEGIN
    CREATE TABLE Pedido
    (
        cod_pedido char(5) PRIMARY KEY NOT NULL,
        cod_cliente char(5) NOT NULL,
        id_repartidor int NOT NULL,
        cod_horario char(3) NOT NULL,
        fec_pedido datetime NULL,	
        fec_expedicion datetime NULL,
        estado char(1) NULL,

        FOREIGN KEY (cod_cliente) REFERENCES Cliente(cod_cliente),
        FOREIGN KEY (id_repartidor) REFERENCES Repartidor(id_repartidor),
        FOREIGN KEY (cod_horario) REFERENCES Horario(cod_horario)
    );
END
GO

-- 9. Tabla Detalle Pedido (Corregida: Comas faltantes)
IF (NOT EXISTS (SELECT 1 FROM sys.tables WHERE NAME='Detalle_Pedido'))
BEGIN
    CREATE TABLE Detalle_Pedido
    (
        id_pedido int PRIMARY KEY identity NOT NULL,
        cod_pedido char(5) NOT NULL,
        cod_helado char(3) NOT NULL,
        cantidad int NOT NULL,
        precioventa smallmoney NOT NULL,

        FOREIGN KEY (cod_pedido) REFERENCES Pedido(cod_pedido),
        FOREIGN KEY (cod_helado) REFERENCES Helado(cod_helado)
    );
END
GO

-- 10. Tabla Usuario (Corregida: Coma faltante)
IF (NOT EXISTS (SELECT 1 FROM sys.tables WHERE NAME='Usuario'))
BEGIN
    CREATE TABLE Usuario
    (
        id_usuario int PRIMARY KEY identity NOT NULL,
        cod_empleado char(5) NOT NULL,
        nombre varchar(30) NOT NULL,
        clave varchar(100) NOT NULL,
        nivel varchar(13) NOT NULL,
        estado char(1) NOT NULL,

        FOREIGN KEY(cod_empleado) REFERENCES Empleado(cod_empleado)
    );
END
GO