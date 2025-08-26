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

CREATE TABLE TiposEventos (
    TipoEventoId INT PRIMARY KEY,
    Nombre VARCHAR(30) NOT NULL UNIQUE,
    Descripcion VARCHAR(100),
    EsSancionable BIT DEFAULT 0,
    Activo BIT DEFAULT 1
);

CREATE TABLE TiposSanciones (
    TipoSancionId INT PRIMARY KEY,
    TipoEventoId INT NOT NULL,
    Nombre VARCHAR(50) NOT NULL UNIQUE,
    Descripcion VARCHAR(200),
    Activo BIT DEFAULT 1,
    CONSTRAINT FK_TiposSanciones_TiposEventos FOREIGN KEY (TipoEventoId) REFERENCES TiposEventos(TipoEventoId)
);

CREATE TABLE MontosSanciones (
    MontoSancionId INT PRIMARY KEY,
    TipoSancionId INT NOT NULL,
    Monto DECIMAL(10,2) NOT NULL,
    FechaVigenciaInicio DATE NOT NULL,
    FechaVigenciaFin DATE,
    Activo BIT DEFAULT 1,
    CONSTRAINT FK_MontosSanciones_TiposSanciones FOREIGN KEY (TipoSancionId) REFERENCES TiposSanciones(TipoSancionId)
);

CREATE TABLE Posiciones (
    PosicionId INT PRIMARY KEY,
    Nombre VARCHAR(30) NOT NULL UNIQUE,
    Descripcion VARCHAR(100),
    Activo BIT DEFAULT 1
);

-- =============================================
-- TABLAS PRINCIPALES DEL NEGOCIO
-- =============================================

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

-- =============================================
-- TABLAS DE JORNADAS Y ENCUENTROS
-- =============================================

CREATE TABLE FasesTorneo (
    FaseId INT PRIMARY KEY,
    Nombre VARCHAR(20) NOT NULL UNIQUE,
    Descripcion VARCHAR(100),
    Orden INT NOT NULL,
    Activo BIT DEFAULT 1
);

CREATE TABLE Jornadas (
    JornadaId INT PRIMARY KEY,
    TorneoId INT NOT NULL,
    FaseId INT NOT NULL,
    NumeroJornada INT NOT NULL,
    FechaInicio DATE,
    FechaFin DATE,
    EstadoId INT NOT NULL,
    CONSTRAINT FK_Jornadas_Torneos FOREIGN KEY (TorneoId) REFERENCES Torneos(TorneoId),
    CONSTRAINT FK_Jornadas_Fases FOREIGN KEY (FaseId) REFERENCES FasesTorneo(FaseId),
    CONSTRAINT FK_Jornadas_Estados FOREIGN KEY (EstadoId) REFERENCES Estados(EstadoId),
    CONSTRAINT UK_Jornadas_Torneo_Fase_Numero UNIQUE (TorneoId, FaseId, NumeroJornada)
);

CREATE TABLE Encuentros (
    EncuentroId INT PRIMARY KEY,
    JornadaId INT NOT NULL,
    EquipoCasaId INT NOT NULL,
    EquipoVisitaId INT NOT NULL,
    FechaHora DATETIME2(3),
    GolesEquipoCasa INT DEFAULT 0,
    GolesEquipoVisita INT DEFAULT 0,
    EstadoId INT NOT NULL,
    ArbitroId INT,
    Observaciones VARCHAR(500),
    FechaRegistro DATETIME2(3) DEFAULT SYSDATETIME(),
    CONSTRAINT FK_Encuentros_Jornadas FOREIGN KEY (JornadaId) REFERENCES Jornadas(JornadaId),
    CONSTRAINT FK_Encuentros_EquipoCasa FOREIGN KEY (EquipoCasaId) REFERENCES Equipos(EquipoId),
    CONSTRAINT FK_Encuentros_EquipoVisita FOREIGN KEY (EquipoVisitaId) REFERENCES Equipos(EquipoId),
    CONSTRAINT FK_Encuentros_Estados FOREIGN KEY (EstadoId) REFERENCES Estados(EstadoId),
    CONSTRAINT FK_Encuentros_Arbitro FOREIGN KEY (ArbitroId) REFERENCES Usuarios(UsuarioId),
    CONSTRAINT CK_Encuentros_EquiposDiferentes CHECK (EquipoCasaId != EquipoVisitaId)
);

-- =============================================
-- TABLAS DE ESTADÍSTICAS Y EVENTOS
-- =============================================

CREATE TABLE EventosPartido (
    EventoId INT PRIMARY KEY,
    EncuentroId INT NOT NULL,
    JugadorId INT NOT NULL,
    TipoEventoId INT NOT NULL,
    Minuto INT,
    Descripcion VARCHAR(200),
    FechaRegistro DATETIME2(3) DEFAULT SYSDATETIME(),
    UsuarioRegistroId INT NOT NULL,
    CONSTRAINT FK_EventosPartido_Encuentros FOREIGN KEY (EncuentroId) REFERENCES Encuentros(EncuentroId),
    CONSTRAINT FK_EventosPartido_Jugadores FOREIGN KEY (JugadorId) REFERENCES Jugadores(JugadorId),
    CONSTRAINT FK_EventosPartido_TiposEventos FOREIGN KEY (TipoEventoId) REFERENCES TiposEventos(TipoEventoId),
    CONSTRAINT FK_EventosPartido_Usuario FOREIGN KEY (UsuarioRegistroId) REFERENCES Usuarios(UsuarioId),
    CONSTRAINT CK_EventosPartido_Minuto CHECK (Minuto BETWEEN 0 AND 120)
);

CREATE TABLE SancionesAplicadas (
    SancionId INT PRIMARY KEY,
    EventoId INT NOT NULL,
    TipoSancionId INT NOT NULL,
    MontoSancionId INT NOT NULL,
    EstadoPago VARCHAR(20) DEFAULT 'Pendiente',
    FechaAplicacion DATETIME2(3) DEFAULT SYSDATETIME(),
    FechaPago DATETIME2(3),
    Observaciones VARCHAR(300),
    CONSTRAINT FK_SancionesAplicadas_Eventos FOREIGN KEY (EventoId) REFERENCES EventosPartido(EventoId),
    CONSTRAINT FK_SancionesAplicadas_TiposSanciones FOREIGN KEY (TipoSancionId) REFERENCES TiposSanciones(TipoSancionId),
    CONSTRAINT FK_SancionesAplicadas_MontosSanciones FOREIGN KEY (MontoSancionId) REFERENCES MontosSanciones(MontoSancionId),
    CONSTRAINT CK_EstadoPago CHECK (EstadoPago IN ('Pendiente', 'Pagada', 'Condonada'))
);

-- =============================================
-- TABLA PARA POSICIONES Y ESTADÍSTICAS
-- =============================================

CREATE TABLE EstadisticasEquipos (
    EstadisticaId INT PRIMARY KEY,
    TorneoId INT NOT NULL,
    EquipoId INT NOT NULL,
    FaseId INT NOT NULL,
    PartidosJugados INT DEFAULT 0,
    PartidosGanados INT DEFAULT 0,
    PartidosEmpatados INT DEFAULT 0,
    PartidosPerdidos INT DEFAULT 0,
    GolesFavor INT DEFAULT 0,
    GolesContra INT DEFAULT 0,
    DiferenciaGoles AS (GolesFavor - GolesContra),
    Puntos INT DEFAULT 0,
    Posicion INT,
    FechaActualizacion DATETIME2(3) DEFAULT SYSDATETIME(),
    CONSTRAINT FK_EstadisticasEquipos_Torneos FOREIGN KEY (TorneoId) REFERENCES Torneos(TorneoId),
    CONSTRAINT FK_EstadisticasEquipos_Equipos FOREIGN KEY (EquipoId) REFERENCES Equipos(EquipoId),
    CONSTRAINT FK_EstadisticasEquipos_Fases FOREIGN KEY (FaseId) REFERENCES FasesTorneo(FaseId),
    CONSTRAINT UK_EstadisticasEquipos_Torneo_Equipo_Fase UNIQUE (TorneoId, EquipoId, FaseId)
);

-- 🔴 LIMPIEZA DE DATOS (ORDEN CORRECTO)

DELETE FROM SancionesAplicadas;
DELETE FROM EventosPartido;
DELETE FROM EstadisticasEquipos;
DELETE FROM Encuentros;
DELETE FROM Jornadas;
DELETE FROM Jugadores;
DELETE FROM ContactosEquipos;
DELETE FROM Equipos;
DELETE FROM Torneos;
DELETE FROM MontosSanciones;
DELETE FROM TiposSanciones;
DELETE FROM TiposEventos;
DELETE FROM Posiciones;
DELETE FROM FasesTorneo;
DELETE FROM CategoriasEtarias;
DELETE FROM CategoriasGenero;
DELETE FROM Estados;

select * from SancionesAplicadas

-- Confirmación
SELECT '✅ Limpieza completada en todas las tablas' AS Mensaje;

select * from Usuarios

select * from Encuentros

-- =============================================
-- 1. Insertar Estados
-- =============================================
INSERT INTO Estados (EstadoId, TipoEntidad, NombreEstado, Descripcion, Activo) VALUES
(1, 'Torneo', 'Planificación', 'Torneo en fase de planificación', 1),
(2, 'Torneo', 'En Curso', 'Torneo actualmente en desarrollo', 1),
(3, 'Torneo', 'Finalizado', 'Torneo completado', 1),
(4, 'Encuentro', 'Programado', 'Encuentro programado', 1),
(5, 'Encuentro', 'En Curso', 'Encuentro en desarrollo', 1),
(6, 'Encuentro', 'Finalizado', 'Encuentro completado', 1),
(7, 'Jornada', 'Programada', 'Jornada programada', 1),
(8, 'Jornada', 'En Curso', 'Jornada en desarrollo', 1),
(9, 'Jornada', 'Finalizada', 'Jornada completada', 1);

-- =============================================
-- 2. Categorías Etarias
-- =============================================
INSERT INTO CategoriasEtarias (CategoriaEtariaId, Nombre, EdadMaxima, Descripcion, Activo) VALUES
(1, 'Sub-15', 15, 'Categoría para menores de 15 años', 1),
(2, 'Sub-18', 18, 'Categoría para menores de 18 años', 1),
(3, 'Libre', 99, 'Categoría sin límite de edad', 1);

-- =============================================
-- 3. Categorías de Género
-- =============================================
INSERT INTO CategoriasGenero (CategoriaGeneroId, Nombre, Descripcion, Activo) VALUES
(1, 'Masculino', 'Categoría masculina', 1),
(2, 'Femenino', 'Categoría femenina', 1),
(3, 'Mixto', 'Categoría mixta', 1);

-- =============================================
-- 4. Posiciones de Futbol Sala
-- =============================================
INSERT INTO Posiciones (PosicionId, Nombre, Descripcion, Activo) VALUES
(1, 'Portero', 'Jugador encargado de custodiar la portería', 1),
(2, 'Cierre', 'Defensor central que inicia la salida del balón y protege la zona defensiva', 1),
(3, 'Ala Izquierda', 'Jugador por banda izquierda que apoya en defensa y ataque', 1),
(4, 'Ala Derecha', 'Jugador por banda derecha que apoya en defensa y ataque', 1),
(5, 'Pívot', 'Jugador más adelantado, recibe de espaldas y genera ocasiones de gol', 1);

-- =============================================
-- 5. Tipos de Eventos
-- =============================================
INSERT INTO TiposEventos (TipoEventoId, Nombre, Descripcion, EsSancionable, Activo) VALUES
(1, 'Gol', 'Gol anotado', 0, 1),
(2, 'Tarjeta Amarilla', 'Tarjeta amarilla', 1, 1),
(3, 'Tarjeta Roja', 'Tarjeta roja', 1, 1),
(4, 'Autogol', 'Gol en propia meta', 0, 1),
(5, 'Falta', 'Falta cometida', 0, 1);

-- =============================================
-- 6. Tipos de Sanciones y Montos
-- =============================================
INSERT INTO TiposSanciones (TipoSancionId, TipoEventoId, Nombre, Descripcion, Activo) VALUES
(1, 2, 'Multa Tarjeta Amarilla', 'Multa por tarjeta amarilla', 1),
(2, 3, 'Multa Tarjeta Roja', 'Multa por tarjeta roja', 1);

INSERT INTO MontosSanciones (MontoSancionId, TipoSancionId, Monto, FechaVigenciaInicio, Activo) VALUES
(1, 1, 5000.00, '2025-01-01', 1),
(2, 2, 15000.00, '2025-01-01', 1);

-- =============================================
-- 7. Fases del Torneo
-- =============================================
INSERT INTO FasesTorneo (FaseId, Nombre, Descripcion, Orden, Activo) VALUES
(1, 'Regular', 'Todos contra todos', 1, 1),
(2, 'Octavos', 'Octavos de final', 2, 1),
(3, 'Cuartos', 'Cuartos de final', 3, 1),
(4, 'Semifinal', 'Semifinales', 4, 1),
(5, 'Final', 'Final del torneo', 5, 1);

-- =============================================
-- 9. Insertar Torneo
-- =============================================
INSERT INTO Torneos (TorneoId, Nombre, CategoriaEtariaId, CategoriaGeneroId, AnoRealizacion, EstadoId, UsuarioCreadorId, FechaInicio, FechaFin) VALUES
(1, 'Torneo Futsal Costa Rica 2025', 3, 1, 2025, 1, 1, '2025-09-01', '2025-12-01');

-- =============================================
-- 10. Insertar Equipos (5 equipos)
-- =============================================
INSERT INTO Equipos (EquipoId, TorneoId, Nombre, LugarOrigen) VALUES
(1, 1, 'Leones del Norte', 'San José'),
(2, 1, 'Tiburones del Pacífico', 'Limón'),
(3, 1, 'Águilas del Valle', 'Alajuela'),
(4, 1, 'Guerreros del Sur', 'Cartago'),
(5, 1, 'Raptors de la Montaña', 'Heredia');

-- =============================================
-- 11. Insertar Jugadores (5 por equipo)
-- =============================================
-- Equipo 1
INSERT INTO Jugadores (JugadorId, EquipoId, Cedula, NombreCompleto, FechaNacimiento, PosicionId, NumeroJugador) VALUES
(1, 1, '10101001', 'Carlos Méndez', '2003-03-15', 1, 1),
(2, 1, '10101002', 'Andrés Solís', '2003-07-20', 2, 2),
(3, 1, '10101003', 'José Rojas', '2003-11-02', 3, 3),
(4, 1, '10101004', 'Luis Vargas', '2003-05-10', 4, 4),
(5, 1, '10101005', 'David Herrera', '2003-09-28', 5, 5);

-- Equipo 2
INSERT INTO Jugadores (JugadorId, EquipoId, Cedula, NombreCompleto, FechaNacimiento, PosicionId, NumeroJugador) VALUES
(6, 2, '20202001', 'Javier Campos', '2002-04-11', 1, 1),
(7, 2, '20202002', 'Esteban Mora', '2002-08-30', 2, 2),
(8, 2, '20202003', 'Felipe Gutiérrez', '2002-12-19', 3, 3),
(9, 2, '20202004', 'Ricardo Jiménez', '2002-06-25', 4, 4),
(10, 2, '20202005', 'Mauricio Salazar', '2002-10-09', 5, 5);

-- Equipo 3
INSERT INTO Jugadores (JugadorId, EquipoId, Cedula, NombreCompleto, FechaNacimiento, PosicionId, NumeroJugador) VALUES
(11, 3, '30303001', 'Fernando Castillo', '2001-01-22', 1, 1),
(12, 3, '30303002', 'Rafael Álvarez', '2001-03-17', 2, 2),
(13, 3, '30303003', 'Iván Ramírez', '2001-09-29', 3, 3),
(14, 3, '30303004', 'Óscar Delgado', '2001-02-05', 4, 4),
(15, 3, '30303005', 'Jonathan Pérez', '2001-08-14', 5, 5);

-- Equipo 4
INSERT INTO Jugadores (JugadorId, EquipoId, Cedula, NombreCompleto, FechaNacimiento, PosicionId, NumeroJugador) VALUES
(16, 4, '40404001', 'Diego Calderón', '2000-05-01', 1, 1),
(17, 4, '40404002', 'Martín Araya', '2000-09-18', 2, 2),
(18, 4, '40404003', 'Pablo Chacón', '2000-12-24', 3, 3),
(19, 4, '40404004', 'Rodrigo Quesada', '2000-02-11', 4, 4),
(20, 4, '40404005', 'Sergio Mora', '2000-11-06', 5, 5);

-- Equipo 5
INSERT INTO Jugadores (JugadorId, EquipoId, Cedula, NombreCompleto, FechaNacimiento, PosicionId, NumeroJugador) VALUES
(21, 5, '50505001', 'Manuel Soto', '2003-07-30', 1, 1),
(22, 5, '50505002', 'Kevin Rojas', '2003-11-03', 2, 2),
(23, 5, '50505003', 'Adrián Jiménez', '2003-04-27', 3, 3),
(24, 5, '50505004', 'Cristian Vargas', '2003-10-21', 4, 4),
(25, 5, '50505005', 'Julio Fernández', '2003-12-12', 5, 5);

INSERT INTO Usuarios (UsuarioId, NombreUsuario, Contrasena, NombreCompleto, Email, Rol, FechaCreacion, UltimoAcceso, Activo) VALUES
-- Administrador Principal
(1, 'admin', 'admin123', 'Administrador Principal', 'admin@futsalcr.com', 'Administrador', SYSDATETIME(), NULL, 1),
-- Sub-Administrador
(2, 'subadmin', 'sub123', 'Sub Administrador', 'subadmin@futsalcr.com', 'Sub-Administrador', SYSDATETIME(), NULL, 1),

INSERT INTO Usuarios (UsuarioId, NombreUsuario, Contrasena, NombreCompleto, Email, Rol, FechaCreacion, UltimoAcceso, Activo) VALUES
-- Árbitros
(3, 'jperez', 'pass123', 'Arbitro Juan Pérez', 'juan.perez@futsalcr.com', 'Arbitro', SYSDATETIME(), NULL, 1),
(4, 'mgomez', 'pass123', 'Arbitro María Gómez', 'maria.gomez@futsalcr.com', 'Arbitro', SYSDATETIME(), NULL, 1),
(5, 'lsanchez', 'pass123', 'Arbitro Luis Sánchez', 'luis.sanchez@futsalcr.com', 'Arbitro', SYSDATETIME(), NULL, 1);
