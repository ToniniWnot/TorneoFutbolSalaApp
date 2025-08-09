/* ------------------------------------- SCRIPT DE LA APLICACION TORNEOS FÚTBOL SALA ------------------------------------- */

-- CREACIÓN BASE DE DATOS
CREATE DATABASE TorneoFutbolSala;

-- USAR ESTA BASE DE DATOS PARA EJECUTAR COMANDOS
USE TorneoFutbolSala;

-- USUARIO DEDICADO A ESTA BASE DE DATOS
CREATE LOGIN adminTor WITH PASSWORD = 'adminTor123';
CREATE USER adminTor FOR LOGIN adminTor;
EXEC sp_addrolemember 'db_owner', 'adminTor';

/* ------------------------------------------------------- SCRIPTS ------------------------------------------------------- */


-- CREACIÓN TABLA USUARIOS

CREATE TABLE Usuarios (
    UsuarioId        INT PRIMARY KEY,
    NombreUsuario    VARCHAR(50) NOT NULL UNIQUE,
    Contrasena       VARCHAR(100) NOT NULL,
    NombreCompleto   VARCHAR(150) NOT NULL,
    Email            VARCHAR(100),
    Rol              VARCHAR(20) NOT NULL DEFAULT 'Arbitro',
    FechaCreacion    DATETIME2(3) DEFAULT SYSDATETIME(),
    UltimoAcceso     DATETIME2(3),
    Activo           BIT DEFAULT 1,

    CONSTRAINT CK_RolUsuarios CHECK (Rol IN ('Administrador', 'SubAdministrador', 'Arbitro'))
);

INSERT INTO Usuarios (UsuarioId, NombreUsuario, Contrasena, NombreCompleto, Email, Rol, FechaCreacion, UltimoAcceso, Activo)
VALUES (
    1,
    'admin',
    'admin123',
    'Administrador Principal',
    'admin@tudominio.com',
    'Administrador',
    SYSDATETIME(),
    NULL,
    1
);

select * from Usuarios
