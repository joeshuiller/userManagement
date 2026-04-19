-- Crear la base de datos
CREATE DATABASE GestionUsuariosDB;
GO

USE GestionUsuariosDB;
GO

-- 1. Crear la Tabla
CREATE TABLE Usuarios (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Email VARCHAR(150) NOT NULL UNIQUE,
    FechaCreacion DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- 2. Procedimientos Almacenados
CREATE PROCEDURE sp_GetUsuarios
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Nombre, Email, FechaCreacion FROM Usuarios;
END;
GO

CREATE PROCEDURE sp_GetUsuarioById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Nombre, Email, FechaCreacion FROM Usuarios WHERE Id = @Id;
END;
GO

CREATE PROCEDURE sp_CreateUsuario
    @Nombre VARCHAR(100),
    @Email VARCHAR(150),
    @FechaCreacion DATETIME,
    @NewId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Usuarios (Nombre, Email, FechaCreacion)
    VALUES (@Nombre, @Email, @FechaCreacion);
    
    SET @NewId = SCOPE_IDENTITY();
END;
GO