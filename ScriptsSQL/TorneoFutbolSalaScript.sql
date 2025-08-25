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

select * from Equipos
select * from Jugadores

delete from Jugadores where JugadorId = 1
delete from Equipos where EquipoId = 2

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

CREATE TABLE FasesTorneo (
    FaseId INT PRIMARY KEY,
    Nombre VARCHAR(20) NOT NULL UNIQUE,
    Descripcion VARCHAR(100),
    Orden INT NOT NULL,
    Activo BIT DEFAULT 1
);

select * from FasesTorneo
SELECT * FROM Jornadas
SELECT * FROM Encuentros

INSERT INTO FasesTorneo (FaseId, Nombre, Descripcion, Orden, Activo) VALUES 
(1, 'Regular', 'Fase regular todos contra todos', 1, 1),
(2, 'Octavos', 'Octavos de final', 2, 1),
(3, 'Cuartos', 'Cuartos de final', 3, 1),
(4, 'Semifinal', 'Semifinales', 4, 1),
(5, 'Final', 'Final del torneo', 5, 1);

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

-- Equipo 1
INSERT INTO Jugadores (JugadorId, EquipoId, Cedula, NombreCompleto, FechaNacimiento, PosicionId, NumeroJugador)
VALUES
(1, 1, '10101001', 'Carlos Méndez', '1995-04-12', 1, 1),
(2, 1, '10101002', 'Juan Rodríguez', '1998-07-21', 2, 5),
(3, 1, '10101003', 'Luis Fernández', '1992-11-03', 3, 8),
(4, 1, '10101004', 'Pedro Jiménez', '2000-02-17', 4, 10),
(5, 1, '10101005', 'Andrés Vargas', '1997-06-28', 2, 15);

-- Equipo 2
INSERT INTO Jugadores (JugadorId, EquipoId, Cedula, NombreCompleto, FechaNacimiento, PosicionId, NumeroJugador)
VALUES
(6, 2, '20202001', 'Esteban Solís', '1996-03-05', 1, 1),
(7, 2, '20202002', 'Daniel López', '1994-08-14', 2, 4),
(8, 2, '20202003', 'Mario Castillo', '1999-12-09', 3, 7),
(9, 2, '20202004', 'Ricardo Soto', '2001-05-26', 4, 11),
(10, 2, '20202005', 'Felipe Morales', '1993-09-30', 2, 17);

-- Equipo 3
INSERT INTO Jugadores (JugadorId, EquipoId, Cedula, NombreCompleto, FechaNacimiento, PosicionId, NumeroJugador)
VALUES
(11, 3, '30303001', 'Jorge Herrera', '1991-01-22', 1, 1),
(12, 3, '30303002', 'Gabriel Ruiz', '1997-10-19', 2, 3),
(13, 3, '30303003', 'Oscar Paniagua', '1996-06-07', 3, 9),
(14, 3, '30303004', 'Héctor Salas', '2002-03-15', 4, 12),
(15, 3, '30303005', 'Cristian Navarro', '1995-07-27', 2, 16);

-- Equipo 4
INSERT INTO Jugadores (JugadorId, EquipoId, Cedula, NombreCompleto, FechaNacimiento, PosicionId, NumeroJugador)
VALUES
(16, 4, '40404001', 'Diego Calderón', '1990-05-01', 1, 1),
(17, 4, '40404002', 'Martín Araya', '1999-09-18', 2, 6),
(18, 4, '40404003', 'Pablo Chacón', '1998-12-24', 3, 13),
(19, 4, '40404004', 'Rodrigo Quesada', '1994-02-11', 4, 18),
(20, 4, '40404005', 'Sergio Mora', '1993-11-06', 2, 20);

select * from Encuentros
select * from Jornadas

delete from Encuentros
delete from Jornadas
delete from Jugadores
delete from Equipos




INSERT INTO Equipos (EquipoId, TorneoId, Nombre, LugarOrigen) VALUES
(1, 1, 'Leones del Norte', 'San José'),
(2, 1, 'Tiburones del Pacífico', 'Limón'),
(3, 1, 'Águilas del Valle', 'Alajuela'),
(4, 1, 'Guerreros del Sur', 'Cartago'),
(5, 1, 'Raptors de la Montaña', 'Heredia'),
(6, 1, 'Toros del Caribe', 'Puntarenas');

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

-- Supongamos que en TiposEventos existen: 
-- 1 = Torneo, 2 = Partido, 3 = Entrenamiento

INSERT INTO TiposSanciones (TipoSancionId, TipoEventoId, Nombre, Descripcion, Activo)
VALUES
(1, 1, 'Tarjeta Amarilla', 'Advertencia al jugador por conducta antideportiva', 1),
(2, 1, 'Tarjeta Roja', 'Expulsión inmediata del jugador por conducta grave', 1),
(3, 2, 'Protesta al Árbitro', 'Sanción por reclamos excesivos al árbitro', 1),
(4, 3, 'Retraso en Juego', 'Sanción por demorar el reinicio del partido', 1),
(5, 4, 'Conducta Violenta', 'Sanción por agresión a un adversario o compañero', 1);

-- ==============================
-- Inserts en MontosSanciones
-- ==============================
INSERT INTO MontosSanciones (MontoSancionId, TipoSancionId, Monto, FechaVigenciaInicio, FechaVigenciaFin, Activo)
VALUES
(1, 1, 5000.00, '2024-01-01', NULL, 1), -- Tarjeta Amarilla
(2, 2, 15000.00, '2024-01-01', NULL, 1), -- Tarjeta Roja
(3, 3, 8000.00, '2024-01-01', NULL, 1),  -- Protesta al Árbitro
(4, 4, 6000.00, '2024-01-01', NULL, 1),  -- Retraso en Juego
(5, 5, 20000.00, '2024-01-01', NULL, 1); -- Conducta Violenta

INSERT INTO MontosSanciones (MontoSancionId, TipoSancionId, Monto, FechaVigenciaInicio, FechaVigenciaFin, Activo)
VALUES
(1, 1, 5000.00, '2025-01-01', NULL, 1), -- Falta acumulada
(2, 2, 8000.00, '2025-01-01', NULL, 1), -- Mano intencionada
(3, 3, 6000.00, '2025-01-01', NULL, 1), -- Retardo de juego
(4, 4, 7000.00, '2025-01-01', NULL, 1), -- Juego brusco amarilla
(5, 5, 6000.00, '2025-01-01', NULL, 1), -- Protesta
(6, 6, 6000.00, '2025-01-01', NULL, 1), -- Conducta antideportiva
(7, 7, 15000.00, '2025-01-01', NULL, 1), -- Roja directa
(8, 8, 10000.00, '2025-01-01', NULL, 1); -- Roja por doble amarilla


INSERT INTO Jugadores (JugadorId, EquipoId, Cedula, NombreCompleto, FechaNacimiento, PosicionId, NumeroJugador)
VALUES
(1, 1, '10101001', 'Carlos Méndez', '1991-03-15', 1, 1),
(2, 1, '10101002', 'Andrés Solís', '1995-07-20', 2, 4),
(3, 1, '10101003', 'José Rojas', '1997-11-02', 3, 8),
(4, 1, '10101004', 'Luis Vargas', '1993-05-10', 4, 9),
(5, 1, '10101005', 'David Herrera', '1999-09-28', 2, 5);


INSERT INTO Jugadores (JugadorId, EquipoId, Cedula, NombreCompleto, FechaNacimiento, PosicionId, NumeroJugador)
VALUES
(6, 2, '20202001', 'Javier Campos', '1992-04-11', 1, 1),
(7, 2, '20202002', 'Esteban Mora', '1996-08-30', 2, 3),
(8, 2, '20202003', 'Felipe Gutiérrez', '1995-12-19', 3, 10),
(9, 2, '20202004', 'Ricardo Jiménez', '1998-06-25', 4, 11),
(10, 2, '20202005', 'Mauricio Salazar', '2000-10-09', 2, 6);

INSERT INTO Jugadores (JugadorId, EquipoId, Cedula, NombreCompleto, FechaNacimiento, PosicionId, NumeroJugador)
VALUES
(11, 3, '30303001', 'Fernando Castillo', '1990-01-22', 1, 1),
(12, 3, '30303002', 'Rafael Álvarez', '1994-03-17', 2, 2),
(13, 3, '30303003', 'Iván Ramírez', '1997-09-29', 3, 7),
(14, 3, '30303004', 'Óscar Delgado', '1996-02-05', 4, 9),
(15, 3, '30303005', 'Jonathan Pérez', '1999-08-14', 2, 13);

INSERT INTO Jugadores (JugadorId, EquipoId, Cedula, NombreCompleto, FechaNacimiento, PosicionId, NumeroJugador)
VALUES
(16, 4, '40404001', 'Diego Calderón', '1990-05-01', 1, 1),
(17, 4, '40404002', 'Martín Araya', '1999-09-18', 2, 6),
(18, 4, '40404003', 'Pablo Chacón', '1998-12-24', 3, 13),
(19, 4, '40404004', 'Rodrigo Quesada', '1994-02-11', 4, 18),
(20, 4, '40404005', 'Sergio Mora', '1993-11-06', 2, 20);


INSERT INTO Jugadores (JugadorId, EquipoId, Cedula, NombreCompleto, FechaNacimiento, PosicionId, NumeroJugador)
VALUES
(21, 5, '50505001', 'Manuel Soto', '1992-07-30', 1, 1),
(22, 5, '50505002', 'Kevin Rojas', '1998-11-03', 2, 4),
(23, 5, '50505003', 'Adrián Jiménez', '1996-04-27', 3, 8),
(24, 5, '50505004', 'Cristian Vargas', '1995-10-21', 4, 9),
(25, 5, '50505005', 'Julio Fernández', '2000-12-12', 2, 5);

INSERT INTO Jugadores (JugadorId, EquipoId, Cedula, NombreCompleto, FechaNacimiento, PosicionId, NumeroJugador)
VALUES
(26, 6, '60606001', 'Alejandro Solano', '1993-01-09', 1, 1),
(27, 6, '60606002', 'Mario González', '1997-05-15', 2, 2),
(28, 6, '60606003', 'Daniel Pineda', '1998-09-23', 3, 10),
(29, 6, '60606004', 'Héctor Castro', '1994-06-19', 4, 11),
(30, 6, '60606005', 'Bryan López', '1999-03-28', 2, 6);

INSERT INTO Jugadores (JugadorId, EquipoId, Cedula, NombreCompleto, FechaNacimiento, PosicionId, NumeroJugador)
VALUES
(1, 1, '10101001', 'Carlos Méndez', '1991-03-15', 1, 1),
(2, 1, '10101002', 'Andrés Solís', '1995-07-20', 2, 4),
(3, 1, '10101003', 'José Rojas', '1997-11-02', 3, 8),
(4, 1, '10101004', 'Luis Vargas', '1993-05-10', 4, 9),
(5, 1, '10101005', 'David Herrera', '1999-09-28', 2, 5);


-- Insertar tipos de eventos básicos
INSERT INTO TiposEventos (TipoEventoId, Nombre, Descripcion, EsSancionable, Activo) VALUES
(1, 'Gol', 'Gol anotado', 0, 1),
(2, 'Tarjeta Amarilla', 'Tarjeta amarilla por falta', 1, 1),
(3, 'Tarjeta Roja', 'Tarjeta roja por expulsión', 1, 1),
(4, 'Autogol', 'Gol en propia meta', 0, 1),
(5, 'Falta', 'Falta cometida', 0, 1);

select * from Jugadores
select * from Estados
delete from Estados

-- Estados para diferentes entidades
INSERT INTO Estados (EstadoId, TipoEntidad, NombreEstado, Descripcion, Activo) VALUES
(1, 'Torneo', 'Planificación', 'Torneo en fase de planificación', 1),
(2, 'Torneo', 'Activo', 'Torneo en curso', 1),
(3, 'Torneo', 'Finalizado', 'Torneo completado', 1),
(4, 'Encuentro', 'Programado', 'Encuentro programado', 1),
(5, 'Encuentro', 'En Curso', 'Encuentro en desarrollo', 1),
(6, 'Encuentro', 'Finalizado', 'Encuentro completado', 1),
(7, 'Jornada', 'Programada', 'Jornada programada', 1),
(8, 'Jornada', 'En Curso', 'Jornada en desarrollo', 1),
(9, 'Jornada', 'Finalizada', 'Jornada completada', 1);

-- Categorías Etarias
INSERT INTO CategoriasEtarias (CategoriaEtariaId, Nombre, EdadMaxima, Descripcion, Activo) VALUES
(1, 'Sub-15', 15, 'Categoría para menores de 15 años', 1),
(2, 'Sub-18', 18, 'Categoría para menores de 18 años', 1),
(3, 'Libre', 99, 'Categoría sin límite de edad', 1);

-- Categorías de Género
INSERT INTO CategoriasGenero (CategoriaGeneroId, Nombre, Descripcion, Activo) VALUES
(1, 'Masculino', 'Categoría masculina', 1),
(2, 'Femenino', 'Categoría femenina', 1),
(3, 'Mixto', 'Categoría mixta', 1);

-- Posiciones
INSERT INTO Posiciones (PosicionId, Nombre, Descripcion, Activo) VALUES
(1, 'Portero', 'Guardameta del equipo', 1),
(2, 'Defensa', 'Jugador de defensa', 1),
(3, 'Medio', 'Jugador de medio campo', 1),
(4, 'Delantero', 'Jugador delantero', 1);

-- Tipos de Eventos
INSERT INTO TiposEventos (TipoEventoId, Nombre, Descripcion, EsSancionable, Activo) VALUES
(1, 'Gol', 'Gol anotado', 0, 1),
(2, 'Tarjeta Amarilla', 'Tarjeta amarilla', 1, 1),
(3, 'Tarjeta Roja', 'Tarjeta roja', 1, 1),
(4, 'Autogol', 'Gol en contra', 0, 1),
(5, 'Falta', 'Falta cometida', 0, 1);

-- Fases del Torneo
INSERT INTO FasesTorneo (FaseId, Nombre, Descripcion, Orden, Activo) VALUES
(1, 'Regular', 'Todos contra todos', 1, 1),
(2, 'Octavos', 'Octavos de final', 2, 1),
(3, 'Cuartos', 'Cuartos de final', 3, 1),
(4, 'Semifinal', 'Semifinales', 4, 1),
(5, 'Final', 'Final del torneo', 5, 1);

-- Tipos de Sanciones
INSERT INTO TiposSanciones (TipoSancionId, TipoEventoId, Nombre, Descripcion, Activo) VALUES
(1, 2, 'Multa Tarjeta Amarilla', 'Multa por tarjeta amarilla', 1),
(2, 3, 'Multa Tarjeta Roja', 'Multa por tarjeta roja', 1);

-- Montos de Sanciones
INSERT INTO MontosSanciones (MontoSancionId, TipoSancionId, Monto, FechaVigenciaInicio, Activo) VALUES
(1, 1, 5000.00, '2025-01-01', 1),
(2, 2, 15000.00, '2025-01-01', 1);

delete from Estados
delete from Torneos
delete from Posiciones
delete from TiposEventos
delete from FasesTorneo
delete from TiposSanciones
DELETE FROM MontosSanciones

-- Verificar jugadores del equipo visitante
SELECT j.JugadorId, j.NombreCompleto, j.NumeroJugador, p.Nombre as Posicion
FROM Jugadores j
LEFT JOIN Posiciones p ON j.PosicionId = p.PosicionId
WHERE j.EquipoId = 5 AND j.Activo = 1
ORDER BY j.NumeroJugador;
SELECT 
    e.EncuentroId,
    e.EquipoCasaId,
    e.EquipoVisitaId,
    ec.Nombre as EquipoCasa,
    ev.Nombre as EquipoVisita
FROM Encuentros e
INNER JOIN Equipos ec ON e.EquipoCasaId = ec.EquipoId
INNER JOIN Equipos ev ON e.EquipoVisitaId = ev.EquipoId
WHERE e.EncuentroId = 1;

SELECT EstadoId, NombreEstado FROM Estados WHERE TipoEntidad = 'Encuentro' AND Activo = 1 ORDER BY EstadoId\

SELECT 
                        j.JugadorId,
                        j.NombreCompleto,
                        j.NumeroJugador,
                        p.Nombre as Posicion,
                        ISNULL(goles.Total, 0) as Goles,
                        ISNULL(amarillas.Total, 0) as TarjetasAmarillas,
                        ISNULL(rojas.Total, 0) as TarjetasRojas
                    FROM Jugadores j
                    LEFT JOIN Posiciones p ON j.PosicionId = p.PosicionId
                    LEFT JOIN (
                        SELECT ep.JugadorId, COUNT(*) as Total
                        FROM EventosPartido ep
                        INNER JOIN TiposEventos te ON ep.TipoEventoId = te.TipoEventoId
                        WHERE ep.EncuentroId = 1 AND te.Nombre = 'Gol'
                        GROUP BY ep.JugadorId
                    ) goles ON j.JugadorId = goles.JugadorId
                    LEFT JOIN (
                        SELECT ep.JugadorId, COUNT(*) as Total
                        FROM EventosPartido ep
                        INNER JOIN TiposEventos te ON ep.TipoEventoId = te.TipoEventoId
                        WHERE ep.EncuentroId = 1 AND te.Nombre = 'Tarjeta Amarilla'
                        GROUP BY ep.JugadorId
                    ) amarillas ON j.JugadorId = amarillas.JugadorId
                    LEFT JOIN (
                        SELECT ep.JugadorId, COUNT(*) as Total
                        FROM EventosPartido ep
                        INNER JOIN TiposEventos te ON ep.TipoEventoId = te.TipoEventoId
                        WHERE ep.EncuentroId = 1 AND te.Nombre = 'Tarjeta Roja'
                        GROUP BY ep.JugadorId
                    ) rojas ON j.JugadorId = rojas.JugadorId
                    WHERE j.EquipoId = 1 AND j.Activo = 1
                    ORDER BY j.NumeroJugador

                    -- Actualizar jugadores que tengan NumeroJugador NULL
UPDATE Jugadores 
SET NumeroJugador = CASE 
    WHEN NumeroJugador IS NULL THEN 
        (SELECT ISNULL(MAX(NumeroJugador), 0) + 1 
         FROM Jugadores j2 
         WHERE j2.EquipoId = Jugadores.EquipoId 
         AND j2.NumeroJugador IS NOT NULL)
    ELSE NumeroJugador
END
WHERE NumeroJugador IS NULL;

UPDATE Encuentros
SET EstadoId = 4
WHERE EstadoId = 1;
