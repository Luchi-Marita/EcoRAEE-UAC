# EcoRAEE UAC — Plataforma Web de Gestión y Sensibilización RAEE

Aplicativo web institucional de la **Universidad Andina del Cusco (UAC)** para la gestión, acopio responsable y sensibilización sobre **Residuos de Aparatos Eléctricos y Electrónicos (RAEE)**, desarrollado con **ASP.NET Core 8 MVC**, **Entity Framework Core**, **MySQL** y **Bootstrap 5** bajo identidad visual **blanco y azul institucional**.

---

## Estructura del Repositorio

```text
EcoRAEE-UAC/
├── Controllers/                  # Controladores MVC con autorización por roles
│   ├── CampanasController.cs
│   ├── CuentaController.cs
│   ├── HomeController.cs
│   ├── MaterialEducativoController.cs
│   ├── ParticipantesController.cs
│   ├── RecoleccionRAEEsController.cs
│   └── ReportesController.cs
├── Data/                         # Contexto EF Core y datos semilla
│   ├── ApplicationDbContext.cs
│   └── DbInitializer.cs
├── Migrations/                   # Migraciones de Entity Framework Core (MySQL)
├── Models/                       # Entidades de dominio y ViewModels con validaciones en español
│   ├── Campana.cs
│   ├── MaterialEducativo.cs
│   ├── Participante.cs
│   ├── RecoleccionRAEE.cs
│   ├── Usuario.cs
│   └── ViewModels/
├── Services/                     # Capa de servicios (Arquitectura Orientada a Servicios)
│   ├── IDashboardService.cs
│   ├── DashboardService.cs
│   ├── IReporteService.cs
│   └── ReporteService.cs
├── Views/                        # Vistas Razor responsivas y accesibles (Bootstrap 5)
├── wwwroot/                      # Recursos estáticos (CSS institucional, JS, librerías)
├── docs/                         # Documentación, scripts SQL y Manual de Usuario PDF
│   ├── database/
│   │   ├── ecoraee_uac_mysql.sql
│   │   └── MODELO_BD.md
│   ├── MANUAL_DE_USUARIO.md
│   └── MANUAL_DE_USUARIO_EcoRAEE_UAC.pdf
├── appsettings.json
├── Dockerfile
├── EcoRAEE-UAC.csproj
├── Program.cs
└── README.md
```

---

## Justificación de Arquitectura: ASP.NET Core 8 MVC

Se eligió **ASP.NET Core 8 MVC** frente a Blazor por:
1. **Accesibilidad y rendimiento:** renderizado HTML limpio en servidor con Bootstrap 5, sin descargar un runtime WebAssembly ni mantener conexiones SignalR persistentes.
2. **Validación inmediata en español:** integración nativa de `DataAnnotations` con `jQuery Unobtrusive Validation`.
3. **Exportación y carga directa:** descarga directa de CSV/Excel, vista de impresión PDF y carga de archivos con barra de progreso (`XMLHttpRequest`).
4. **Control de acceso por roles:** autenticación por cookies (`ComisionRSU`, `Docente`, `Estudiante`, `Ciudadano`).

---

## Instalación y Ejecución Local

### Requisitos previos
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- MySQL Server 8.0+

### Pasos
1. Clonar el repositorio:
   ```bash
   git clone https://github.com/Luchi-Marita/EcoRAEE-UAC.git
   cd EcoRAEE-UAC
   ```
2. Configurar la cadena de conexión en `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=EcoRAEEDb;User=root;Password=12345678;"
   }
   ```
3. Restaurar dependencias y ejecutar:
   ```bash
   dotnet restore
   dotnet run --launch-profile https
   ```
   Al iniciar, `DbInitializer` aplica automáticamente las migraciones de EF Core y carga los usuarios y datos iniciales de demostración.
4. Abrir en el navegador: `https://localhost:7010` o `http://localhost:5138`.

---

## Despliegue con Docker (Opcional)

El repositorio incluye un `Dockerfile` listo para producción:

```bash
docker build -t ecoraee-uac:latest .
docker run -d -p 8080:8080 -p 8081:8081 \
  -e ConnectionStrings__DefaultConnection="Server=host.docker.internal;Database=EcoRAEEDb;User=root;Password=12345678;" \
  --name ecoraee-uac ecoraee-uac:latest
```

---

## Cuentas de Demostración por Rol

| Rol | Correo | Contraseña |
| :--- | :--- | :--- |
| **Comisión de RSU** | `rsu@uandina.edu.pe` | `UacRsu2026!` |
| **Docente Responsable** | `docente@uandina.edu.pe` | `Docente2026!` |
| **Estudiante Voluntario** | `estudiante@uandina.edu.pe` | `Estudiante2026!` |
| **Ciudadano Beneficiario** | `ciudadano@eco.pe` | `Ciudadano2026!` |

---

## Documentación Complementaria
- **Modelo Físico y Script SQL MySQL:** [docs/database/ecoraee_uac_mysql.sql](docs/database/ecoraee_uac_mysql.sql) y [docs/database/MODELO_BD.md](docs/database/MODELO_BD.md)
- **Manual de Usuario (PDF):** [docs/MANUAL_DE_USUARIO_EcoRAEE_UAC.pdf](docs/MANUAL_DE_USUARIO_EcoRAEE_UAC.pdf)
