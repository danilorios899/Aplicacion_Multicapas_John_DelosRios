-- =============================================
-- SISTEMA DE GESTION - BASE DE DATOS
-- Herramientas de Programacion III
-- =============================================

CREATE DATABASE SistemaGestion;
GO

USE SistemaGestion;
GO

-- =============================================
-- TABLAS
-- =============================================

CREATE TABLE TBLSEGURIDAD (
    IdUsuario   INT IDENTITY(1,1) PRIMARY KEY,
    Usuario     VARCHAR(50)  NOT NULL UNIQUE,
    Password    VARCHAR(100) NOT NULL,
    Nombre      VARCHAR(100) NOT NULL,
    Perfil      VARCHAR(50)  NOT NULL DEFAULT 'USER',
    Estado      BIT          NOT NULL DEFAULT 1
);
GO

CREATE TABLE TBLEMPLEADOS (
    IdEmpleado  INT IDENTITY(1,1) PRIMARY KEY,
    Nombres     VARCHAR(100) NOT NULL,
    Apellidos   VARCHAR(100) NOT NULL,
    Documento   VARCHAR(20)  NOT NULL UNIQUE,
    Telefono    VARCHAR(20),
    Email       VARCHAR(100),
    Cargo       VARCHAR(100),
    Estado      BIT          NOT NULL DEFAULT 1
);
GO

CREATE TABLE TBLCATEGORIAS (
    IdCategoria INT IDENTITY(1,1) PRIMARY KEY,
    Nombre      VARCHAR(100) NOT NULL,
    Descripcion VARCHAR(255)
);
GO

CREATE TABLE TBLCLIENTES (
    IdCliente   INT IDENTITY(1,1) PRIMARY KEY,
    Nombres     VARCHAR(100) NOT NULL,
    Apellidos   VARCHAR(100) NOT NULL,
    Documento   VARCHAR(20)  NOT NULL UNIQUE,
    Telefono    VARCHAR(20),
    Email       VARCHAR(100),
    Direccion   VARCHAR(255),
    Estado      BIT          NOT NULL DEFAULT 1
);
GO

CREATE TABLE TBLPRODUCTOS (
    IdProducto  INT IDENTITY(1,1) PRIMARY KEY,
    Nombre      VARCHAR(100) NOT NULL,
    Descripcion VARCHAR(255),
    Precio      DECIMAL(10,2) NOT NULL DEFAULT 0,
    Stock       INT           NOT NULL DEFAULT 0,
    IdCategoria INT,
    Estado      BIT           NOT NULL DEFAULT 1,
    CONSTRAINT FK_Producto_Categoria FOREIGN KEY (IdCategoria) REFERENCES TBLCATEGORIAS(IdCategoria)
);
GO

-- =============================================
-- DATOS INICIALES
-- =============================================
INSERT INTO TBLSEGURIDAD (Usuario, Password, Nombre, Perfil) VALUES ('admin', 'admin123', 'Administrador', 'ADMIN');
INSERT INTO TBLSEGURIDAD (Usuario, Password, Nombre, Perfil) VALUES ('usuario1', 'pass123', 'Usuario Demo', 'USER');

INSERT INTO TBLCATEGORIAS (Nombre, Descripcion) VALUES ('Electronica', 'Productos electronicos');
INSERT INTO TBLCATEGORIAS (Nombre, Descripcion) VALUES ('Ropa', 'Prendas de vestir');
INSERT INTO TBLCATEGORIAS (Nombre, Descripcion) VALUES ('Alimentos', 'Productos alimenticios');
GO

-- =============================================
-- STORED PROCEDURES - SEGURIDAD
-- =============================================

CREATE PROCEDURE SP_LOGIN
    @Usuario  VARCHAR(50),
    @Password VARCHAR(100)
AS
BEGIN
    SELECT IdUsuario, Usuario, Nombre, Perfil
    FROM TBLSEGURIDAD
    WHERE Usuario = @Usuario AND Password = @Password AND Estado = 1;
END
GO

CREATE PROCEDURE SP_ACTUALIZAR_SEGURIDAD
    @IdUsuario INT,
    @Usuario   VARCHAR(50),
    @Password  VARCHAR(100)
AS
BEGIN
    UPDATE TBLSEGURIDAD SET Usuario = @Usuario, Password = @Password
    WHERE IdUsuario = @IdUsuario;
END
GO

CREATE PROCEDURE SP_LISTAR_SEGURIDAD
AS
BEGIN
    SELECT IdUsuario, Usuario, Nombre, Perfil, Estado FROM TBLSEGURIDAD;
END
GO

-- =============================================
-- STORED PROCEDURES - EMPLEADOS
-- =============================================

CREATE PROCEDURE SP_LISTAR_EMPLEADOS
AS
BEGIN
    SELECT IdEmpleado, Nombres, Apellidos, Documento, Telefono, Email, Cargo, Estado
    FROM TBLEMPLEADOS WHERE Estado = 1;
END
GO

CREATE PROCEDURE SP_BUSCAR_EMPLEADO
    @IdEmpleado INT
AS
BEGIN
    SELECT IdEmpleado, Nombres, Apellidos, Documento, Telefono, Email, Cargo, Estado
    FROM TBLEMPLEADOS WHERE IdEmpleado = @IdEmpleado;
END
GO

CREATE PROCEDURE SP_INSERTAR_EMPLEADO
    @Nombres   VARCHAR(100),
    @Apellidos VARCHAR(100),
    @Documento VARCHAR(20),
    @Telefono  VARCHAR(20),
    @Email     VARCHAR(100),
    @Cargo     VARCHAR(100)
AS
BEGIN
    INSERT INTO TBLEMPLEADOS (Nombres, Apellidos, Documento, Telefono, Email, Cargo)
    VALUES (@Nombres, @Apellidos, @Documento, @Telefono, @Email, @Cargo);
END
GO

CREATE PROCEDURE SP_ACTUALIZAR_EMPLEADO
    @IdEmpleado INT,
    @Nombres    VARCHAR(100),
    @Apellidos  VARCHAR(100),
    @Documento  VARCHAR(20),
    @Telefono   VARCHAR(20),
    @Email      VARCHAR(100),
    @Cargo      VARCHAR(100)
AS
BEGIN
    UPDATE TBLEMPLEADOS SET Nombres=@Nombres, Apellidos=@Apellidos, Documento=@Documento,
        Telefono=@Telefono, Email=@Email, Cargo=@Cargo
    WHERE IdEmpleado = @IdEmpleado;
END
GO

CREATE PROCEDURE SP_ELIMINAR_EMPLEADO
    @IdEmpleado INT
AS
BEGIN
    UPDATE TBLEMPLEADOS SET Estado = 0 WHERE IdEmpleado = @IdEmpleado;
END
GO

-- =============================================
-- STORED PROCEDURES - CLIENTES
-- =============================================

CREATE PROCEDURE SP_LISTAR_CLIENTES
AS
BEGIN
    SELECT IdCliente, Nombres, Apellidos, Documento, Telefono, Email, Direccion, Estado
    FROM TBLCLIENTES WHERE Estado = 1;
END
GO

CREATE PROCEDURE SP_BUSCAR_CLIENTE
    @IdCliente INT
AS
BEGIN
    SELECT IdCliente, Nombres, Apellidos, Documento, Telefono, Email, Direccion, Estado
    FROM TBLCLIENTES WHERE IdCliente = @IdCliente;
END
GO

CREATE PROCEDURE SP_INSERTAR_CLIENTE
    @Nombres   VARCHAR(100),
    @Apellidos VARCHAR(100),
    @Documento VARCHAR(20),
    @Telefono  VARCHAR(20),
    @Email     VARCHAR(100),
    @Direccion VARCHAR(255)
AS
BEGIN
    INSERT INTO TBLCLIENTES (Nombres, Apellidos, Documento, Telefono, Email, Direccion)
    VALUES (@Nombres, @Apellidos, @Documento, @Telefono, @Email, @Direccion);
END
GO

CREATE PROCEDURE SP_ACTUALIZAR_CLIENTE
    @IdCliente INT,
    @Nombres   VARCHAR(100),
    @Apellidos VARCHAR(100),
    @Documento VARCHAR(20),
    @Telefono  VARCHAR(20),
    @Email     VARCHAR(100),
    @Direccion VARCHAR(255)
AS
BEGIN
    UPDATE TBLCLIENTES SET Nombres=@Nombres, Apellidos=@Apellidos, Documento=@Documento,
        Telefono=@Telefono, Email=@Email, Direccion=@Direccion
    WHERE IdCliente = @IdCliente;
END
GO

CREATE PROCEDURE SP_ELIMINAR_CLIENTE
    @IdCliente INT
AS
BEGIN
    UPDATE TBLCLIENTES SET Estado = 0 WHERE IdCliente = @IdCliente;
END
GO

-- =============================================
-- STORED PROCEDURES - PRODUCTOS
-- =============================================

CREATE PROCEDURE SP_LISTAR_PRODUCTOS
AS
BEGIN
    SELECT P.IdProducto, P.Nombre, P.Descripcion, P.Precio, P.Stock,
           P.IdCategoria, C.Nombre AS Categoria, P.Estado
    FROM TBLPRODUCTOS P
    LEFT JOIN TBLCATEGORIAS C ON P.IdCategoria = C.IdCategoria
    WHERE P.Estado = 1;
END
GO

CREATE PROCEDURE SP_BUSCAR_PRODUCTO
    @IdProducto INT
AS
BEGIN
    SELECT P.IdProducto, P.Nombre, P.Descripcion, P.Precio, P.Stock,
           P.IdCategoria, C.Nombre AS Categoria, P.Estado
    FROM TBLPRODUCTOS P
    LEFT JOIN TBLCATEGORIAS C ON P.IdCategoria = C.IdCategoria
    WHERE P.IdProducto = @IdProducto;
END
GO

CREATE PROCEDURE SP_INSERTAR_PRODUCTO
    @Nombre      VARCHAR(100),
    @Descripcion VARCHAR(255),
    @Precio      DECIMAL(10,2),
    @Stock       INT,
    @IdCategoria INT
AS
BEGIN
    INSERT INTO TBLPRODUCTOS (Nombre, Descripcion, Precio, Stock, IdCategoria)
    VALUES (@Nombre, @Descripcion, @Precio, @Stock, @IdCategoria);
END
GO

CREATE PROCEDURE SP_ACTUALIZAR_PRODUCTO
    @IdProducto  INT,
    @Nombre      VARCHAR(100),
    @Descripcion VARCHAR(255),
    @Precio      DECIMAL(10,2),
    @Stock       INT,
    @IdCategoria INT
AS
BEGIN
    UPDATE TBLPRODUCTOS SET Nombre=@Nombre, Descripcion=@Descripcion, Precio=@Precio,
        Stock=@Stock, IdCategoria=@IdCategoria
    WHERE IdProducto = @IdProducto;
END
GO

CREATE PROCEDURE SP_ELIMINAR_PRODUCTO
    @IdProducto INT
AS
BEGIN
    UPDATE TBLPRODUCTOS SET Estado = 0 WHERE IdProducto = @IdProducto;
END
GO

CREATE PROCEDURE SP_LISTAR_CATEGORIAS
AS
BEGIN
    SELECT IdCategoria, Nombre FROM TBLCATEGORIAS;
END
GO
