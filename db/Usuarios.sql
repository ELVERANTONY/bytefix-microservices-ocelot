-- ============================================================
-- ByteFix - Taller de Soporte Técnico
-- Semana 14: Tabla de Usuarios para Autenticación JWT
-- ============================================================
USE ByteFixDB;
GO

IF OBJECT_ID('dbo.Usuarios', 'U') IS NOT NULL 
    DROP TABLE dbo.Usuarios;
GO

CREATE TABLE dbo.Usuarios (
    UsuarioId     INT            IDENTITY(1,1) NOT NULL,
    Correo        VARCHAR(120)   NOT NULL,
    ClaveHash     VARCHAR(255)   NOT NULL,
    Rol           VARCHAR(30)    NOT NULL,
    FechaRegistro DATETIME2(0)   NOT NULL CONSTRAINT DF_Usuarios_FechaRegistro DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_Usuarios PRIMARY KEY CLUSTERED (UsuarioId),
    CONSTRAINT UQ_Usuarios_Correo UNIQUE (Correo)
);
GO

-- ------------------------------------------------------------
-- Usuarios Semilla con Contraseñas Hasheadas en BCrypt:
-- 1. Coordinador (Rol: Coordinador) -> Correo: coordinador@bytefix.com | Clave: Coordinador123!
-- 2. Tecnico     (Rol: Tecnico)     -> Correo: tecnico@bytefix.com     | Clave: Tecnico123!
-- (Las claves se generaron a través de la API y se asignaron sus roles)
-- ------------------------------------------------------------
INSERT INTO dbo.Usuarios (Correo, ClaveHash, Rol)
VALUES 
('coordinador@bytefix.com', '$2a$11$FXyhy3lDL.BDLv/dyc0XZ.n.WSGZWEdcJQW4D8PYUQsTSMlNziapC', 'Coordinador'),
('tecnico@bytefix.com',     '$2a$11$sgTtYLEMnOt7Sf8onZ1MTOVZGMExQLcUSQJiLuapvAFDtaa/Qwdnm', 'Tecnico');
GO

SELECT UsuarioId, Correo, Rol, FechaRegistro FROM dbo.Usuarios;
GO
