-- Limpieza de tablas respetando la jerarquía de llaves foráneas (De hijas a padres)
DELETE FROM Usuario;
DELETE FROM Detalle_Pedido;
DELETE FROM Pedido;
DELETE FROM Helado;
DELETE FROM Repartidor;
DELETE FROM Horario;
DELETE FROM Empleado;
DELETE FROM Cliente;
DELETE FROM Categoria;

-- NOTA: Importar Ubigeo desde Excel ANTES de continuar con los INSERT

-- 1. Insertar Categorías
INSERT INTO Categoria (nombre, descripcion, estado) VALUES
('Clásicos', 'Sabores tradicionales de siempre', 'A'),
('Frutales', 'Helados con frutas naturales', 'A'),
('Chocolate', 'Variedades de chocolate', 'A'),
('Especiales', 'Sabores premium y exclusivos', 'A'),
('Sin azúcar', 'Para dietas especiales', 'A'),
('Veganos', 'Sin ingredientes de origen animal', 'A'),
('Tropicales', 'Sabores exóticos tropicales', 'A'),
('Cremosos', 'Textura extra cremosa', 'A'),
('Sorbetes', 'Helados de agua con fruta', 'A'),
('Nuevos', 'Nuevas creaciones', 'A'),
('Temporada', 'Sabores de temporada', 'A'),
('Infantiles', 'Sabores para niños', 'A'),
('Adultos', 'Sabores con alcohol', 'A'),
('Orgánicos', 'Ingredientes 100% orgánicos', 'A'),
('Sin lactosa', 'Para intolerantes a la lactosa', 'A');

-- 2. Insertar Clientes
INSERT INTO Cliente (cod_cliente, dni, apellido, nombre, direccion, celular, email, fec_nacimiento, cod_ubigeo) VALUES
('CL001', '12345678', 'García', 'Juan', 'Av. Arequipa 123', '987654321', 'juan.garcia@email.com', '1990-05-15', '150101'),
('CL002', '23456789', 'López', 'María', 'Jr. Huancavelica 456', '987123456', 'maria.lopez@email.com', '1985-08-20', '150102'),
('CL003', '34567890', 'Martínez', 'Carlos', 'Av. Brasil 789', '987456123', 'carlos.martinez@email.com', '1995-02-10', '150103'),
('CL004', '45678901', 'Rodríguez', 'Ana', 'Calle Tacna 321', '987789456', 'ana.rodriguez@email.com', '1988-11-25', '150104'),
('CL005', '56789012', 'Pérez', 'Luis', 'Av. Salaverry 654', '987321654', 'luis.perez@email.com', '1992-07-30', '150105'),
('CL006', '67890123', 'Gómez', 'Sofía', 'Jr. Ica 987', '987654987', 'sofia.gomez@email.com', '1998-03-18', '150106'),
('CL007', '78901234', 'Díaz', 'Pedro', 'Av. La Marina 147', '987147258', 'pedro.diaz@email.com', '1987-09-05', '150107'),
('CL008', '89012345', 'Hernández', 'Laura', 'Calle Moquegua 258', '987258369', 'laura.hernandez@email.com', '1993-12-12', '150108'),
('CL009', '90123456', 'Sánchez', 'Miguel', 'Av. Petit Thouars 369', '987369147', 'miguel.sanchez@email.com', '1991-06-22', '150109'),
('CL010', '01234567', 'Ramírez', 'Lucía', 'Jr. Ayacucho 741', '987741852', 'lucia.ramirez@email.com', '1989-04-08', '150110'),
('CL011', '11223344', 'Torres', 'Jorge', 'Av. Angamos 852', '987852963', 'jorge.torres@email.com', '1994-10-17', '150111'),
('CL012', '22334455', 'Flores', 'Carmen', 'Calle Huánuco 963', '987963741', 'carmen.flores@email.com', '1997-01-28', '150112'),
('CL013', '33445566', 'Vargas', 'Ricardo', 'Av. Javier Prado 159', '987159357', 'ricardo.vargas@email.com', '1986-07-14', '150113'),
('CL014', '44556677', 'Ruiz', 'Patricia', 'Jr. Junín 357', '987357159', 'patricia.ruiz@email.com', '1999-08-03', '150114'),
('CL015', '55667788', 'Castro', 'Fernando', 'Av. Universitaria 753', '987753951', 'fernando.castro@email.com', '1996-05-09', '150115');

-- 3. Insertar Empleados
INSERT INTO Empleado (cod_empleado, dni, apellido, nombre, direccion, celular, email, fec_nacimiento, cod_ubigeo) VALUES
('EM001','11111111','Gutiérrez','Roberto','Av. Arenales 111','911111111','roberto.gutierrez@heladeria.com','1980-01-10','150101'),
('EM002','22222222','Mendoza','Susana','Jr. Cusco 222','922222222','susana.mendoza@heladeria.com','1982-03-15','150102'),
('EM003','33333333','Silva','Javier','Av. Bolivia 333','933333333','javier.silva@heladeria.com','1985-05-20','150103'),
('EM004','44444444','Rojas','Carmen','Calle Huaraz 444','944444444','carmen.rojas@heladeria.com','1983-07-25','150104'),
('EM005','55555555','Vega','Luis','Av. Tacna 555','955555555','luis.vega@heladeria.com','1987-09-30','150105'),
('EM006','66666666','Paredes','Ana','Jr. Ayacucho 666','966666666','ana.paredes@heladeria.com','1989-11-05','150106'),
('EM007','77777777','Cordero','Pedro','Av. Alfonso Ugarte 777','977777777','pedro.cordero@heladeria.com','1990-02-12','150107'),
('EM008','88888888','Quispe','Rosa','Calle Huancayo 888','988888888','rosa.quispe@heladeria.com','1992-04-18','150108'),
('EM009','99999999','Salazar','Carlos','Av. Petit Thouars 999','999999999','carlos.salazar@heladeria.com','1993-06-24','150109'),
('EM010','10101010','Miranda','Lucía','Jr. Iquitos 1010','910101010','lucia.miranda@heladeria.com','1994-08-30','150110'),
('EM011','12121212','Franco','Jorge','Av. La Mar 1212','912121212','jorge.franco@heladeria.com','1995-10-15','150111'),
('EM012','13131313','Delgado','Patricia','Calle Trujillo 1313','913131313','patricia.delgado@heladeria.com','1996-12-20','150112'),
('EM013','14141414','Campos','Ricardo','Av. Benavides 1414','914141414','ricardo.campos@heladeria.com','1997-01-25','150113'),
('EM014','15151515','Valdez','Sandra','Jr. Cajamarca 1515','915151515','sandra.valdez@heladeria.com','1998-03-30','150114'),
('EM015','16161616','Aguilar','Fernando','Av. Primavera 1616','916161616','fernando.aguilar@heladeria.com','1999-05-05','150115');

-- 4. Insertar Horarios
INSERT INTO Horario (cod_horario, descripcion) VALUES
('01', 'Mañana: 9:00 - 12:00'), ('02', 'Tarde: 12:00 - 15:00'), ('03', 'Noche: 15:00 - 18:00'),
('04', 'Mañana: 10:00 - 13:00'), ('05', 'Tarde: 13:00 - 16:00'), ('06', 'Noche: 16:00 - 19:00'),
('07', 'Mañana: 11:00 - 14:00'), ('08', 'Tarde: 14:00 - 17:00'), ('09', 'Noche: 17:00 - 20:00'),
('10', 'Mañana: 8:00 - 11:00'), ('11', 'Tarde: 11:00 - 14:00'), ('12', 'Noche: 14:00 - 17:00'),
('13', 'Mañana: 7:00 - 10:00'), ('14', 'Tarde: 10:00 - 13:00'), ('15', 'Noche: 13:00 - 16:00');

-- 5. Insertar Repartidores
INSERT INTO Repartidor (apellido, nombre, direccion, cod_ubigeo) VALUES
('Ramos', 'Juan', 'Av. Arequipa 100', '150101'), ('Torres', 'Luis', 'Jr. Huancavelica 200', '150102'),
('Mendez', 'Carlos', 'Av. Brasil 300', '150103'), ('Gonzales', 'Ana', 'Calle Tacna 400', '150104'),
('Vasquez', 'Pedro', 'Av. Salaverry 500', '150105'), ('Diaz', 'Miguel', 'Jr. Ica 600', '150106'),
('Castillo', 'Jorge', 'Av. La Marina 700', '150107'), ('Romero', 'Ricardo', 'Calle Moquegua 800', '150108'),
('Suarez', 'Fernando', 'Av. Petit Thouars 900', '150109'), ('Linares', 'Roberto', 'Jr. Ayacucho 1000', '150110'),
('Paredes', 'Alberto', 'Av. Angamos 1100', '150111'), ('Cabrera', 'Javier', 'Calle Huánuco 1200', '150112'),
('Rios', 'Oscar', 'Av. Javier Prado 1300', '150113'), ('Salas', 'Hugo', 'Jr. Junín 1400', '150114'),
('Leon', 'Raul', 'Av. Universitaria 1500', '150115');

-- 6. Insertar Helados
INSERT INTO Helado (cod_helado, id_categ, nombre, composicion, stock_actual, precio) VALUES
('H01', 8, 'Vainilla Clásica', 'Leche, crema, azúcar, vainilla', 150, 5.50),
('H02', 8, 'Chocolate Tradicional', 'Leche, crema, azúcar, cacao', 120, 6.00),
('H03', 9, 'Fresa Natural', 'Leche, crema, azúcar, fresas', 100, 6.50),
('H04', 9, 'Mango Tropical', 'Leche, crema, azúcar, mango', 90, 7.00),
('H05', 10, 'Chocolate Amargo', 'Leche, crema, azúcar, chocolate 70%', 80, 7.50),
('H06', 10, 'Chocolate con Almendras', 'Leche, crema, azúcar, chocolate, almendras', 70, 8.00),
('H07', 11, 'Tiramisú', 'Leche, crema, azúcar, café, mascarpone', 60, 8.50),
('H08', 11, 'Cheesecake', 'Leche, crema, azúcar, queso crema', 50, 9.00),
('H09', 12, 'Vainilla Sin Azúcar', 'Leche, crema, edulcorante, vainilla', 40, 6.00),
('H10', 12, 'Chocolate Dietético', 'Leche, crema, edulcorante, cacao', 30, 6.50),
('H11', 13, 'Coco Vegano', 'Leche de coco, azúcar de caña, coco rallado', 20, 7.50),
('H12', 13, 'Frambuesa Vegana', 'Leche de almendras, azúcar, frambuesas', 15, 8.00),
('H13', 14, 'Maracuyá', 'Leche, crema, azúcar, maracuyá', 25, 7.00),
('H14', 14, 'Guayaba', 'Leche, crema, azúcar, guayaba', 35, 7.50),
('H15', 15, 'Dulce de Leche', 'Leche, crema, azúcar, dulce de leche', 45, 8.00);

-- 7. Insertar Pedidos
INSERT INTO Pedido (cod_pedido, cod_cliente, id_repartidor, cod_horario, fec_pedido, fec_expedicion, estado) VALUES
('P0001', 'CL001', 1, '01', '20230110 09:30:00', '20230110 10:15:00', 'E'),
('P0002', 'CL002', 2, '02', '20230112 12:45:00', '20230112 13:30:00', 'E'),
('P0003', 'CL003', 3, '03', '20230115 15:20:00', '20230115 16:05:00', 'E'),
('P0004', 'CL004', 4, '04', '20230118 10:10:00', '20230118 11:00:00', 'E'),
('P0005', 'CL005', 5, '05', '20230120 13:25:00', '20230120 14:15:00', 'E'),
('P0006', 'CL006', 6, '06', '20230122 16:40:00', '20230122 17:30:00', 'E'),
('P0007', 'CL007', 7, '07', '20230125 11:50:00', '20230125 12:40:00', 'E'),
('P0008', 'CL008', 8, '08', '20230128 14:15:00', '20230128 15:05:00', 'E'),
('P0009', 'CL009', 9, '09', '20230201 17:30:00', '20230201 18:20:00', 'E'),
('P0010', 'CL010', 10, '10', '20230205 08:45:00', '20230205 09:35:00', 'E'),
('P0011', 'CL011', 11, '11', '20230210 11:20:00', '20230210 12:10:00', 'E'),
('P0012', 'CL012', 12, '12', '20230215 14:50:00', '20230215 15:40:00', 'E'),
('P0013', 'CL013', 13, '13', '20230220 07:30:00', '20230220 08:20:00', 'E'),
('P0014', 'CL014', 14, '14', '20230225 10:40:00', '20230225 11:30:00', 'E'),
('P0015', 'CL015', 15, '15', '20230301 13:15:00', '20230301 14:05:00', 'E');

-- 8. Insertar Detalles de Pedidos
INSERT INTO Detalle_Pedido (cod_pedido, cod_helado, cantidad, precioventa) VALUES
('P0001', 'H01', 2, 5.50), ('P0001', 'H02', 1, 6.00), ('P0002', 'H03', 3, 6.50),
('P0003', 'H04', 1, 7.00), ('P0003', 'H05', 1, 7.50), ('P0004', 'H06', 2, 8.00),
('P0005', 'H07', 1, 8.50), ('P0006', 'H08', 2, 9.00), ('P0006', 'H09', 1, 6.00),
('P0007', 'H10', 3, 6.50), ('P0008', 'H11', 1, 7.50), ('P0008', 'H12', 1, 8.00),
('P0009', 'H13', 2, 7.00), ('P0010', 'H14', 1, 7.50), ('P0010', 'H15', 1, 8.00),
('P0011', 'H01', 2, 5.50), ('P0012', 'H02', 1, 6.00), ('P0012', 'H03', 1, 6.50),
('P0013', 'H04', 3, 7.00), ('P0014', 'H05', 1, 7.50), ('P0014', 'H06', 1, 8.00),
('P0015', 'H07', 2, 8.50);

-- 9. Insertar Usuarios
INSERT INTO Usuario (cod_empleado, nombre, clave, nivel, estado) VALUES
('EM001', 'rgutierrez', 'clave123', 'Administrador', 'A'),
('EM002', 'smendoza', 'clave123', 'Vendedor', 'A'),
('EM003', 'jsilva', 'clave123', 'Supervisor', 'A'),
('EM004', 'crojas', 'clave123', 'Vendedor', 'A'),
('EM005', 'lvega', 'clave123', 'Supervisor', 'A'),
('EM006', 'aparedes', 'clave123', 'Vendedor', 'A'),
('EM007', 'pcordero', 'clave123', 'Vendedor', 'A'),
('EM008', 'rquispe', 'clave123', 'Vendedor', 'A'),
('EM009', 'csalazar', 'clave123', 'Vendedor', 'A'),
('EM010', 'lmiranda', 'clave123', 'Vendedor', 'A'),
('EM011', 'jfranco', 'clave123', 'Vendedor', 'A'),
('EM012', 'pdelgado', 'clave123', 'Vendedor', 'A'),
('EM013', 'rcampos', 'clave123', 'Vendedor', 'A'),
('EM014', 'svaldez', 'clave123', 'Vendedor', 'A'),
('EM015', 'faguilar', 'clave123', 'Vendedor', 'A');