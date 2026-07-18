CREATE DATABASE Tareas;
GO
USE Tareas;
GO

CREATE TABLE Usuario(
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Activo BIT NOT NULL DEFAULT 1,
    FechaCreacion DATETIME NOT NULL DEFAULT GETDATE()
);
INSERT INTO Usuario(Nombre) VALUES ('Fer');

CREATE TABLE Prioridad(
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(20) NOT NULL UNIQUE
);
INSERT INTO Prioridad(Nombre) VALUES ('Alta'), ('Media'), ('Baja');

CREATE TABLE Estatus(
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(20) NOT NULL UNIQUE
);
INSERT INTO Estatus(Nombre) VALUES ('Pendiente'), ('En progreso'), ('Terminada');

CREATE TABLE Task (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Titulo NVARCHAR(150) NOT NULL,
    Descripcion NVARCHAR(MAX) NULL,
    PrioridadId INT NOT NULL,
    EstatusId INT NOT NULL,
    UsuarioResponsableId INT NOT NULL,
    FechaCreacion DATETIME NOT NULL DEFAULT GETDATE(),
    FechaInicio DATETIME NULL,
    FechaFinalizacion DATETIME NULL,
    FechaLimite DATETIME NULL,
    Eliminado BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Tarea_Prioridad FOREIGN KEY (PrioridadId) REFERENCES Prioridad(ID),
    CONSTRAINT FK_Tarea_Estatus FOREIGN KEY (EstatusId) REFERENCES Estatus(ID),
    CONSTRAINT FK_Tarea_Usuario FOREIGN KEY (UsuarioResponsableId) REFERENCES Usuario(ID)
);

CREATE INDEX IX_Tarea_Prioridad ON Task(PrioridadId);
CREATE INDEX IX_Tarea_Estatus ON Task(EstatusId);
CREATE INDEX IX_Tarea_FechaCreacion ON Task(FechaCreacion);
CREATE INDEX IX_Tarea_Usuario_Titulo ON Task(UsuarioResponsableId, Titulo);

CREATE TABLE TaskHistory (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    TareaId INT NOT NULL,
    UsuarioId INT NOT NULL,
    EstatusAnterior INT NULL,
    EstatusNuevo INT NULL,
    FechaCreacion DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Historial_Tarea FOREIGN KEY (TareaId) REFERENCES Task(ID),
    CONSTRAINT FK_Historial_Usuario FOREIGN KEY (UsuarioId) REFERENCES Usuario(ID),
    CONSTRAINT FK_Tarea_Estatus_Anterior FOREIGN KEY (EstatusAnterior) REFERENCES Estatus(ID),
    CONSTRAINT FK_Tarea_Estatus_Nuevo FOREIGN KEY (EstatusNuevo) REFERENCES Estatus(ID)
);

CREATE INDEX IX_Historial_Tarea ON TaskHistory(TareaId);

GO

CREATE TRIGGER TRG_Tarea_CambioEstatus ON Task
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(EstatusId)
        RETURN;
    INSERT INTO TaskHistory (TareaId, UsuarioId, EstatusAnterior, EstatusNuevo, FechaCreacion)
    SELECT
        i.ID,
        i.UsuarioResponsableId,
        d.EstatusId,
        i.EstatusId,
        GETDATE()
    FROM inserted i
    INNER JOIN deleted d ON i.ID = d.ID
    WHERE i.EstatusId <> d.EstatusId;
END;
GO

CREATE PROCEDURE sp_GetPendingTasks
AS
BEGIN
    SET NOCOUNT ON;
    -- EstatusId: 1 = Pendiente, 2 = En progreso, 3 = Terminada
    SELECT
        u.Nombre AS Usuario,
        SUM(CASE WHEN t.EstatusId = 1 THEN 1 ELSE 0 END) AS TareasPendientes,
        SUM(CASE WHEN t.FechaLimite < GETDATE() AND t.EstatusId <> 3 THEN 1 ELSE 0 END) AS TareasVencidas
    FROM Usuario u
    LEFT JOIN Task t ON t.UsuarioResponsableId = u.ID AND t.Eliminado = 0
    GROUP BY u.ID, u.Nombre;
END
GO