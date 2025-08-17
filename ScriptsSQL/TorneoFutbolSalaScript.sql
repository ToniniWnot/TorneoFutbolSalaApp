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

INSERT INTO Usuarios (UsuarioId, NombreUsuario, Contrasena, NombreCompleto, Email, Rol, FechaCreacion, UltimoAcceso, Activo)
VALUES (
    2,
    'Tony',
    'Tony123',
    'Anthony J. Loría Porras',
    'Tonyporras20@gmail.com',
    'SubAdministrador',
    SYSDATETIME(),
    NULL,
    1
);

CREATE TABLE CategoriasEtarias (
    CategoriaEtariaId INT PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL UNIQUE,
    EdadMaxima INT NOT NULL,
    Descripcion VARCHAR(200),
    Activo BIT DEFAULT 1
);

CREATE TABLE CategoriasGenero (
    CategoriaGeneroId INT PRIMARY KEY,
    Nombre VARCHAR(20) NOT NULL UNIQUE,
    Descripcion VARCHAR(100),
    Activo BIT DEFAULT 1
);

CREATE TABLE Estados (
    EstadoId INT PRIMARY KEY,
    TipoEntidad VARCHAR(20) NOT NULL,
    NombreEstado VARCHAR(30) NOT NULL,
    Descripcion VARCHAR(100),
    Activo BIT DEFAULT 1,
    CONSTRAINT UK_Estados_Tipo_Nombre UNIQUE (TipoEntidad, NombreEstado)
);

CREATE TABLE Torneos (
    TorneoId INT PRIMARY KEY,
    Nombre VARCHAR(150) NOT NULL,
    CategoriaEtariaId INT NOT NULL,
    CategoriaGeneroId INT NOT NULL,
    AnoRealizacion INT NOT NULL,
    FechaInicio DATE,
    FechaFin DATE,
    EstadoId INT NOT NULL,
    UsuarioCreadorId INT NOT NULL,
    FechaCreacion DATETIME2(3) DEFAULT SYSDATETIME(),
    Activo BIT DEFAULT 1,
    CONSTRAINT FK_Torneos_CategoriaEtaria FOREIGN KEY (CategoriaEtariaId) REFERENCES CategoriasEtarias(CategoriaEtariaId),
    CONSTRAINT FK_Torneos_CategoriaGenero FOREIGN KEY (CategoriaGeneroId) REFERENCES CategoriasGenero(CategoriaGeneroId),
    CONSTRAINT FK_Torneos_Estados FOREIGN KEY (EstadoId) REFERENCES Estados(EstadoId),
    CONSTRAINT FK_Torneos_UsuarioCreador FOREIGN KEY (UsuarioCreadorId) REFERENCES Usuarios(UsuarioId),
    CONSTRAINT UK_Torneos_Nombre_Ano UNIQUE (Nombre, AnoRealizacion)
);

INSERT INTO Estados (EstadoId, TipoEntidad, NombreEstado, Descripcion, Activo) VALUES
(1, 'Torneo', 'Planificación', 'Torneo en fase de planificación', 1),
(2, 'Torneo', 'En Curso', 'Torneo actualmente en desarrollo', 1),
(3, 'Torneo', 'Finalizado', 'Torneo completado', 1);

-- Insertar categorías etarias 
INSERT INTO CategoriasEtarias (CategoriaEtariaId, Nombre, EdadMaxima, Descripcion, Activo) VALUES
(1, 'Sub-15', 15, 'Categoría juvenil hasta 15 años', 1),
(2, 'Sub-18', 18, 'Categoría juvenil hasta 18 años', 1),
(3, 'Adultos', 99, 'Categoría adultos sin límite de edad', 1);

-- Insertar categorías de género 
INSERT INTO CategoriasGenero (CategoriaGeneroId, Nombre, Descripcion, Activo) VALUES
(1, 'Masculino', 'Categoría masculina', 1),
(2, 'Femenino', 'Categoría femenina', 1),
(3, 'Mixto', 'Categoría mixta', 1);

select * from Torneos