# Modelo Físico de Base de Datos — EcoRAEE UAC (MySQL)

El modelo relacional de **EcoRAEE UAC** está diseñado para MySQL 8.0+ con codificación `utf8mb4_unicode_ci` y motor transaccional `InnoDB`.

## Diagrama Entidad-Relación (Mermaid)

```mermaid
erDiagram
    ROLES ||--o{ USUARIOS : "asigna"
    CAMPANAS ||--o{ PARTICIPANTES : "convoca"
    CAMPANAS ||--o{ RECOLECCIONES_RAEE : "registra"

    ROLES {
        int Id PK
        varchar Codigo UK
        varchar Nombre
        varchar Descripcion
    }

    USUARIOS {
        int Id PK
        varchar NombreCompleto
        varchar Correo UK
        varchar PasswordHash
        varchar Rol
        int RolId FK
        tinyint Activo
        datetime FechaRegistro
    }

    CAMPANAS {
        int Id PK
        varchar Nombre
        datetime Fecha
        varchar Lugar
        varchar Responsable
        varchar Descripcion
    }

    PARTICIPANTES {
        int Id PK
        varchar NombreCompleto
        varchar Tipo
        varchar Correo
        int CampanaId FK
    }

    MATERIALES_EDUCATIVOS {
        int Id PK
        varchar Titulo
        varchar Tipo
        varchar UrlArchivo
        datetime FechaPublicacion
    }

    RECOLECCIONES_RAEE {
        int Id PK
        varchar TipoResiduo
        double Cantidad
        varchar LugarRecoleccion
        datetime Fecha
        int CampanaId FK
    }
```

## Script SQL Completo
Consulta e importa el script DDL + datos de prueba en [ecoraee_uac_mysql.sql](ecoraee_uac_mysql.sql).
