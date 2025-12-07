-- ----------------------------------------------------
-- 1. TABLA DE ROLES (Roles)
-- ----------------------------------------------------
CREATE TABLE Roles (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(50) NOT NULL UNIQUE
);

-- ----------------------------------------------------
-- 2. TABLA DE USUARIOS (Users)
-- ----------------------------------------------------
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash CHAR(64) NOT NULL, -- CHAR(64) para SHA256 (256 bits = 64 caracteres Hex)
    Role NVARCHAR(50) NOT NULL,
    FOREIGN KEY (Role) REFERENCES Roles(Name)
);

-- ----------------------------------------------------
-- 3. SEMILLAS INICIALES (Roles y Usuarios)
-- ----------------------------------------------------
-- Semillas iniciales (roles)
INSERT INTO Roles (Name) VALUES ('Admin');
INSERT INTO Roles (Name) VALUES ('User');

-- Semilla de usuario de prueba (La contraseña 'Password123' hasheada con SHA256 es: 
-- 8D969EEF6EFC1C5F2B9D92EC1266B40C33E60216CC708D644A1BE60E45E7E248)
INSERT INTO Users (Username, PasswordHash, Role) 
VALUES ('admin_test', '8D969EEF6EFC1C5F2B9D92EC1266B40C33E60216CC708D644A1BE60E45E7E248', 'Admin');

-- ----------------------------------------------------
-- 4. FUNCIONES DE TIEMPO (Placeholders)
-- ----------------------------------------------------
-- ----------------------------------------------------
-- REQUISITO 1: VISTA GLOBAL SETTINGS
-- ----------------------------------------------------
IF OBJECT_ID('dbo.GlobalSettings', 'U') IS NULL
BEGIN
    CREATE TABLE GlobalSettings (
        SettingName VARCHAR(100) PRIMARY KEY,
        SettingValue VARCHAR(100)
    );

    -- Insertar TimeZone local por defecto (ejemplo: Central Standard Time)
    INSERT INTO GlobalSettings (SettingName, SettingValue) VALUES ('TimeZoneLocal', 'Central Standard Time');
END


-- ----------------------------------------------------
-- REQUISITO 2 & 3: FUNCIONES DE TIEMPO UTC/LOCAL
-- ----------------------------------------------------

IF OBJECT_ID('dbo.UfnToLocalTime', 'FN') IS NULL
BEGIN
    EXEC('CREATE FUNCTION dbo.UfnToLocalTime(@UTCDate DATETIME) RETURNS DATETIME AS BEGIN\n        DECLARE @TimeZone VARCHAR(100);\n        SELECT @TimeZone = SettingValue FROM dbo.GlobalSettings WHERE SettingName = ''TimeZoneLocal'';\n        IF @TimeZone IS NULL\n            RETURN @UTCDate;\n        RETURN (CAST(@UTCDate AT TIME ZONE ''UTC'' AT TIME ZONE @TimeZone AS DATETIME));\n    END');
END

IF OBJECT_ID('dbo.UfnToUniversalTime', 'FN') IS NULL
BEGIN
    EXEC('CREATE FUNCTION dbo.UfnToUniversalTime(@LocalDateTime DATETIME) RETURNS DATETIME AS BEGIN\n        DECLARE @TimeZone VARCHAR(100);\n        SELECT @TimeZone = SettingValue FROM dbo.GlobalSettings WHERE SettingName = ''TimeZoneLocal'';\n        IF @TimeZone IS NULL\n            RETURN @LocalDateTime;\n        RETURN (CAST(@LocalDateTime AT TIME ZONE @TimeZone AT TIME ZONE ''UTC'' AS DATETIME));\n    END');
END