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

-- INSERTS DE PRUEBA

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

-- Usuario sub admin
INSERT INTO Usuarios (UsuarioId, NombreUsuario, Contrasena, NombreCompleto, Email, Rol, Activo)
VALUES (3, 'subadmin01', 'SubAdmin123*', 'Carlos Ramírez Solís', 'carlos.ramirez@torneofutsal.cr', 'SubAdministrador', 1);

-- Usuario Árbitro
INSERT INTO Usuarios (UsuarioId, NombreUsuario, Contrasena, NombreCompleto, Email, Rol, Activo)
VALUES (4, 'arbitro01', 'Arbitro123*', 'Luis Fernández Jiménez', 'luis.fernandez@torneofutsal.cr', 'Arbitro', 1);


-- Cambiar contraseña de SubAdministrador
UPDATE Usuarios
SET Contrasena = 'subadmin123'
WHERE NombreUsuario = 'subadmin01';

-- Cambiar contraseña de Árbitro
UPDATE Usuarios
SET Contrasena = 'arbitro123'
WHERE NombreUsuario = 'arbitro01';


-- TABLA DE CATEGORIAS ETARIAS
CREATE TABLE CategoriasEtarias (
    CategoriaEtariaId INT PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL UNIQUE,
    EdadMaxima INT NOT NULL,
    Descripcion VARCHAR(200),
    Activo BIT DEFAULT 1
);

-- TABLA DE CATEGORIAS GENERO
CREATE TABLE CategoriasGenero (
    CategoriaGeneroId INT PRIMARY KEY,
    Nombre VARCHAR(20) NOT NULL UNIQUE,
    Descripcion VARCHAR(100),
    Activo BIT DEFAULT 1
);

-- TABLA DE ESTADOS
CREATE TABLE Estados (
    EstadoId INT PRIMARY KEY,
    TipoEntidad VARCHAR(20) NOT NULL,
    NombreEstado VARCHAR(30) NOT NULL,
    Descripcion VARCHAR(100),
    Activo BIT DEFAULT 1,
    CONSTRAINT UK_Estados_Tipo_Nombre UNIQUE (TipoEntidad, NombreEstado)
);

-- TABLA DE TORNEOS 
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

-- INSERTS A LA TABLAS QUE NO CUENTAS CON CRUD O GESTION DIRECTA EN EL APLICATIVO

-- Insertar estados de los torneos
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

CREATE TABLE Equipos (
    EquipoId INT PRIMARY KEY,
    TorneoId INT NOT NULL,
    Nombre VARCHAR(100) NOT NULL,
    LugarOrigen VARCHAR(100) NOT NULL,
    FechaInscripcion DATETIME2(3) DEFAULT SYSDATETIME(),
    Activo BIT DEFAULT 1,
    CONSTRAINT FK_Equipos_Torneos FOREIGN KEY (TorneoId) REFERENCES Torneos(TorneoId),
    CONSTRAINT UK_Equipos_Torneo_Nombre UNIQUE (TorneoId, Nombre)
);

CREATE TABLE ContactosEquipos (
    ContactoId INT PRIMARY KEY,
    EquipoId INT NOT NULL,
    NombreEncargado VARCHAR(150) NOT NULL,
    Telefono VARCHAR(20) NOT NULL,
    Email VARCHAR(100),
    TipoContacto VARCHAR(20) DEFAULT 'Principal',
    Activo BIT DEFAULT 1,
    CONSTRAINT FK_ContactosEquipos_Equipos FOREIGN KEY (EquipoId) REFERENCES Equipos(EquipoId)
);

select * from Equipos\

CREATE TABLE Jugadores (
    JugadorId INT PRIMARY KEY,
    EquipoId INT NOT NULL,
    Cedula VARCHAR(20) NOT NULL,
    NombreCompleto VARCHAR(150) NOT NULL,
    FechaNacimiento DATE NOT NULL,
    PosicionId INT,
    NumeroJugador INT,
    FechaInscripcion DATETIME2(3) DEFAULT SYSDATETIME(),
    Activo BIT DEFAULT 1,
    CONSTRAINT FK_Jugadores_Equipos FOREIGN KEY (EquipoId) REFERENCES Equipos(EquipoId),
    CONSTRAINT FK_Jugadores_Posiciones FOREIGN KEY (PosicionId) REFERENCES Posiciones(PosicionId),
    CONSTRAINT UK_Jugadores_Cedula UNIQUE (Cedula),
    CONSTRAINT UK_Jugadores_Equipo_Numero UNIQUE (EquipoId, NumeroJugador),
    CONSTRAINT CK_Jugadores_NumeroJugador CHECK (NumeroJugador BETWEEN 1 AND 99)
);

CREATE TABLE Posiciones (
    PosicionId INT PRIMARY KEY,
    Nombre VARCHAR(30) NOT NULL UNIQUE,
    Descripcion VARCHAR(100),
    Activo BIT DEFAULT 1
);

INSERT INTO Posiciones (PosicionId, Nombre, Descripcion, Activo) VALUES
(1, 'Portero', 'Jugador encargado de custodiar la portería y evitar goles', 1),
(2, 'Cierre', 'Defensor central, inicia la salida del balón y protege la zona defensiva', 1),
(3, 'Ala Izquierda', 'Jugador por banda izquierda, apoya en defensa y ataque', 1),
(4, 'Ala Derecha', 'Jugador por banda derecha, apoya en defensa y ataque', 1),
(5, 'Pívot', 'Jugador más adelantado, recibe de espaldas y genera ocasiones de gol', 1);


