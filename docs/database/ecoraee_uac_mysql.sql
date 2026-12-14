-- ============================================================================
-- EcoRAEE UAC - Modelo Físico de Base de Datos MySQL 8.0+
-- Universidad Andina del Cusco - Responsabilidad Social Universitaria (RSU)
-- ============================================================================

CREATE DATABASE IF NOT EXISTS EcoRAEEDb
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE EcoRAEEDb;

-- ----------------------------------------------------------------------------
-- 1. Tabla: Roles (Catálogo de roles institucionales)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Roles (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Codigo VARCHAR(40) NOT NULL UNIQUE,
    Nombre VARCHAR(80) NOT NULL,
    Descripcion VARCHAR(255) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ----------------------------------------------------------------------------
-- 2. Tabla: Usuarios (Cuentas de acceso con rol asignado)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Usuarios (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    NombreCompleto VARCHAR(120) NOT NULL,
    Correo VARCHAR(150) NOT NULL UNIQUE,
    PasswordHash VARCHAR(256) NOT NULL,
    Rol VARCHAR(40) NOT NULL,
    RolId INT NULL,
    Activo TINYINT(1) NOT NULL DEFAULT 1,
    FechaRegistro DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT FK_Usuarios_Roles FOREIGN KEY (RolId) REFERENCES Roles(Id) ON DELETE SET NULL,
    INDEX IX_Usuarios_Correo (Correo),
    INDEX IX_Usuarios_Rol (Rol)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ----------------------------------------------------------------------------
-- 3. Tabla: Campanas (Campañas ambientales de sensibilización y acopio RAEE)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Campanas (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Nombre VARCHAR(150) NOT NULL,
    Fecha DATETIME(6) NOT NULL,
    Lugar VARCHAR(150) NOT NULL,
    Responsable VARCHAR(120) NOT NULL,
    Descripcion VARCHAR(1000) NOT NULL,
    INDEX IX_Campanas_Fecha (Fecha),
    INDEX IX_Campanas_Nombre (Nombre)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ----------------------------------------------------------------------------
-- 4. Tabla: Participantes (Estudiantes, docentes y ciudadanos)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Participantes (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    NombreCompleto VARCHAR(150) NOT NULL,
    Tipo VARCHAR(40) NOT NULL COMMENT 'Estudiante, Docente, Ciudadano',
    Correo VARCHAR(150) NOT NULL,
    CampanaId INT NULL,
    CONSTRAINT FK_Participantes_Campanas FOREIGN KEY (CampanaId) REFERENCES Campanas(Id) ON DELETE SET NULL,
    INDEX IX_Participantes_CampanaId (CampanaId),
    INDEX IX_Participantes_Tipo (Tipo),
    INDEX IX_Participantes_Correo (Correo)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ----------------------------------------------------------------------------
-- 5. Tabla: MaterialesEducativos (Infografías, videos, PDF y noticias)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS MaterialesEducativos (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Titulo VARCHAR(160) NOT NULL,
    Tipo VARCHAR(40) NOT NULL COMMENT 'Infografía, Video, PDF, Noticia',
    UrlArchivo VARCHAR(500) NOT NULL,
    FechaPublicacion DATETIME(6) NOT NULL,
    INDEX IX_Materiales_Tipo (Tipo),
    INDEX IX_Materiales_FechaPublicacion (FechaPublicacion)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ----------------------------------------------------------------------------
-- 6. Tabla: RecoleccionesRAEE (Registro de residuos electrónicos acopiados)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS RecoleccionesRAEE (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    TipoResiduo VARCHAR(100) NOT NULL,
    Cantidad DOUBLE NOT NULL CHECK (Cantidad > 0),
    LugarRecoleccion VARCHAR(150) NOT NULL,
    Fecha DATETIME(6) NOT NULL,
    CampanaId INT NULL,
    CONSTRAINT FK_RecoleccionesRAEE_Campanas FOREIGN KEY (CampanaId) REFERENCES Campanas(Id) ON DELETE SET NULL,
    INDEX IX_Recolecciones_CampanaId (CampanaId),
    INDEX IX_Recolecciones_Fecha (Fecha),
    INDEX IX_Recolecciones_TipoResiduo (TipoResiduo)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================================
-- DATOS DE PRUEBA (SEED)
-- ============================================================================

INSERT INTO Roles (Codigo, Nombre, Descripcion) VALUES
('ComisionRSU', 'Comisión de RSU', 'Administrador institucional con acceso completo a gestión y reportes.'),
('Docente', 'Docente Responsable', 'Gestión de campañas, participantes, material educativo y recolección.'),
('Estudiante', 'Estudiante Voluntario', 'Consulta de campañas y registro de participantes y recolección RAEE.'),
('Ciudadano', 'Ciudadano Beneficiario', 'Consulta de campañas, galería educativa y participación.');

-- Contraseñas de ejemplo (SHA-256 hex):
-- rsu@uandina.edu.pe -> UacRsu2026!
-- docente@uandina.edu.pe -> Docente2026!
-- estudiante@uandina.edu.pe -> Estudiante2026!
-- ciudadano@eco.pe -> Ciudadano2026!
INSERT INTO Usuarios (NombreCompleto, Correo, PasswordHash, Rol, RolId, Activo) VALUES
('Comisión RSU - UAC', 'rsu@uandina.edu.pe', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', 'ComisionRSU', 1, 1),
('Mg. Carlos Mendoza Quispe', 'docente@uandina.edu.pe', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', 'Docente', 2, 1),
('Lucía Fernández Huamán', 'estudiante@uandina.edu.pe', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', 'Estudiante', 3, 1),
('Juan Pérez Condori', 'ciudadano@eco.pe', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', 'Ciudadano', 4, 1);

INSERT INTO Campanas (Nombre, Fecha, Lugar, Responsable, Descripcion) VALUES
('Reciclatón RAEE UAC - Campus Larapa', DATE_SUB(CURDATE(), INTERVAL 12 DAY), 'Explanada Principal - Campus Larapa', 'Mg. Carlos Mendoza Quispe (RSU Ingeniería)', 'Jornada institucional de acopio de equipos de cómputo en desuso, celulares, cables y baterías.'),
('Campaña Tecnológica Responsable - Facultad de Ciencias de la Salud', DATE_ADD(CURDATE(), INTERVAL 10 DAY), 'Pabellón Ciencias de la Salud - UAC', 'Dra. Elena Vargas Soto', 'Sensibilización y recolección de dispositivos electrónicos menores y pilas.'),
('EcoPunto Ciudadano San Jerónimo - UAC', DATE_ADD(CURDATE(), INTERVAL 25 DAY), 'Plaza de Armas de San Jerónimo', 'Comisión de Responsabilidad Social Universitaria', 'Campaña de proyección social abierta a la comunidad cusqueña.');

INSERT INTO Participantes (NombreCompleto, Tipo, Correo, CampanaId) VALUES
('Lucía Fernández Huamán', 'Estudiante', 'lfernandez@uandina.edu.pe', 1),
('Mateo Quispe Ccahuana', 'Estudiante', 'mquispe@uandina.edu.pe', 1),
('Mg. Carlos Mendoza Quispe', 'Docente', 'cmendoza@uandina.edu.pe', 1),
('Dra. Elena Vargas Soto', 'Docente', 'evargas@uandina.edu.pe', 2),
('Juan Pérez Condori', 'Ciudadano', 'jperez@gmail.com', 3),
('Rosaura Mamani Ttito', 'Ciudadano', 'rmamani@gmail.com', 1);

INSERT INTO RecoleccionesRAEE (TipoResiduo, Cantidad, LugarRecoleccion, Fecha, CampanaId) VALUES
('Equipos de cómputo y periféricos', 84.50, 'Campus Larapa - Explanada', DATE_SUB(CURDATE(), INTERVAL 12 DAY), 1),
('Monitores y pantallas', 42.00, 'Campus Larapa - Pabellón Ingeniería', DATE_SUB(CURDATE(), INTERVAL 11 DAY), 1),
('Celulares y tablets', 14.80, 'Facultad de Ciencias de la Salud', DATE_SUB(CURDATE(), INTERVAL 5 DAY), 2),
('Pilas y baterías', 19.20, 'Biblioteca Central UAC', DATE_SUB(CURDATE(), INTERVAL 3 DAY), 1),
('Cables y accesorios', 23.50, 'Campus Larapa - Explanada', DATE_SUB(CURDATE(), INTERVAL 1 DAY), 1);

INSERT INTO MaterialesEducativos (Titulo, Tipo, UrlArchivo, FechaPublicacion) VALUES
('Guía práctica: ¿Qué son los RAEE y cómo entregarlos en la UAC?', 'Infografía', 'https://www.gob.pe/institucion/minam/campa%C3%B1as/454-raee', DATE_SUB(CURDATE(), INTERVAL 20 DAY)),
('Impacto ambiental de los metales pesados en residuos electrónicos', 'PDF', 'https://sinia.minam.gob.pe/documentos/manejo-residuos-aparatos-electricos-electronicos-raee', DATE_SUB(CURDATE(), INTERVAL 15 DAY)),
('Video de sensibilización: EcoRAEE UAC en acción', 'Video', 'https://www.youtube.com/watch?v=dQw4w9WgXcQ', DATE_SUB(CURDATE(), INTERVAL 8 DAY)),
('UAC supera meta de recolección de RAEE en jornada universitaria', 'Noticia', 'https://www.uandina.edu.pe/', DATE_SUB(CURDATE(), INTERVAL 2 DAY));
