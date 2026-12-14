using System.Security.Cryptography;
using System.Text;
using EcoRAEE_UAC.Models;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE_UAC.Data
{
    public static class DbInitializer
    {
        public static string HashPassword(string password)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }

        public static async Task InitializeAsync(ApplicationDbContext context)
        {
            // Aplica migraciones pendientes si la BD está disponible
            await context.Database.MigrateAsync();

            if (!await context.Usuarios.AnyAsync())
            {
                context.Usuarios.AddRange(
                    new Usuario
                    {
                        NombreCompleto = "Comisión RSU - UAC",
                        Correo = "rsu@uandina.edu.pe",
                        PasswordHash = HashPassword("UacRsu2026!"),
                        Rol = RolesSistema.ComisionRSU,
                        Activo = true
                    },
                    new Usuario
                    {
                        NombreCompleto = "Mg. Carlos Mendoza Quispe",
                        Correo = "docente@uandina.edu.pe",
                        PasswordHash = HashPassword("Docente2026!"),
                        Rol = RolesSistema.Docente,
                        Activo = true
                    },
                    new Usuario
                    {
                        NombreCompleto = "Lucía Fernández Huamán",
                        Correo = "estudiante@uandina.edu.pe",
                        PasswordHash = HashPassword("Estudiante2026!"),
                        Rol = RolesSistema.Estudiante,
                        Activo = true
                    },
                    new Usuario
                    {
                        NombreCompleto = "Juan Pérez Condori",
                        Correo = "ciudadano@eco.pe",
                        PasswordHash = HashPassword("Ciudadano2026!"),
                        Rol = RolesSistema.Ciudadano,
                        Activo = true
                    }
                );
                await context.SaveChangesAsync();
            }

            if (!await context.Campanas.AnyAsync())
            {
                var c1 = new Campana
                {
                    Nombre = "Reciclatón RAEE UAC - Campus Larapa",
                    Fecha = DateTime.Today.AddDays(-12),
                    Lugar = "Explanada Principal - Campus Larapa",
                    Responsable = "Mg. Carlos Mendoza Quispe (RSU Ingeniería)",
                    Descripcion = "Jornada institucional de acopio de equipos de cómputo en desuso, celulares, cables y baterías con participación de escuelas profesionales."
                };
                var c2 = new Campana
                {
                    Nombre = "Campaña Tecnológica Responsable - Facultad de Ciencias de la Salud",
                    Fecha = DateTime.Today.AddDays(10),
                    Lugar = "Pabellón Ciencias de la Salud - UAC",
                    Responsable = "Dra. Elena Vargas Soto",
                    Descripcion = "Sensibilización y recolección de dispositivos electrónicos menores y pilas para estudiantes y docentes."
                };
                var c3 = new Campana
                {
                    Nombre = "EcoPunto Ciudadano San Jerónimo - UAC",
                    Fecha = DateTime.Today.AddDays(25),
                    Lugar = "Plaza de Armas de San Jerónimo",
                    Responsable = "Comisión de Responsabilidad Social Universitaria",
                    Descripcion = "Campaña de proyección social abierta a la comunidad cusqueña para el acopio seguro de RAEE domésticos."
                };

                context.Campanas.AddRange(c1, c2, c3);
                await context.SaveChangesAsync();

                context.Participantes.AddRange(
                    new Participante { NombreCompleto = "Lucía Fernández Huamán", Tipo = "Estudiante", Correo = "lfernandez@uandina.edu.pe", CampanaId = c1.Id },
                    new Participante { NombreCompleto = "Mateo Quispe Ccahuana", Tipo = "Estudiante", Correo = "mquispe@uandina.edu.pe", CampanaId = c1.Id },
                    new Participante { NombreCompleto = "Mg. Carlos Mendoza Quispe", Tipo = "Docente", Correo = "cmendoza@uandina.edu.pe", CampanaId = c1.Id },
                    new Participante { NombreCompleto = "Dra. Elena Vargas Soto", Tipo = "Docente", Correo = "evargas@uandina.edu.pe", CampanaId = c2.Id },
                    new Participante { NombreCompleto = "Juan Pérez Condori", Tipo = "Ciudadano", Correo = "jperez@gmail.com", CampanaId = c3.Id },
                    new Participante { NombreCompleto = "Rosaura Mamani Ttito", Tipo = "Ciudadano", Correo = "rmamani@gmail.com", CampanaId = c1.Id }
                );

                context.RecoleccionesRAEE.AddRange(
                    new RecoleccionRAEE { TipoResiduo = "Equipos de cómputo y periféricos", Cantidad = 84.5, LugarRecoleccion = "Campus Larapa - Explanada", Fecha = DateTime.Today.AddDays(-12), CampanaId = c1.Id },
                    new RecoleccionRAEE { TipoResiduo = "Monitores y pantallas", Cantidad = 42.0, LugarRecoleccion = "Campus Larapa - Pabellón Ingeniería", Fecha = DateTime.Today.AddDays(-11), CampanaId = c1.Id },
                    new RecoleccionRAEE { TipoResiduo = "Celulares y tablets", Cantidad = 14.8, LugarRecoleccion = "Facultad de Ciencias de la Salud", Fecha = DateTime.Today.AddDays(-5), CampanaId = c2.Id },
                    new RecoleccionRAEE { TipoResiduo = "Pilas y baterías", Cantidad = 19.2, LugarRecoleccion = "Biblioteca Central UAC", Fecha = DateTime.Today.AddDays(-3), CampanaId = c1.Id },
                    new RecoleccionRAEE { TipoResiduo = "Cables y accesorios", Cantidad = 23.5, LugarRecoleccion = "Campus Larapa - Explanada", Fecha = DateTime.Today.AddDays(-1), CampanaId = c1.Id }
                );

                context.MaterialesEducativos.AddRange(
                    new MaterialEducativo
                    {
                        Titulo = "Guía práctica: ¿Qué son los RAEE y cómo entregarlos en la UAC?",
                        Tipo = "Infografía",
                        UrlArchivo = "https://www.gob.pe/institucion/minam/campa%C3%B1as/454-raee",
                        FechaPublicacion = DateTime.Today.AddDays(-20)
                    },
                    new MaterialEducativo
                    {
                        Titulo = "Impacto ambiental de los metales pesados en residuos electrónicos",
                        Tipo = "PDF",
                        UrlArchivo = "https://sinia.minam.gob.pe/documentos/manejo-residuos-aparatos-electricos-electronicos-raee",
                        FechaPublicacion = DateTime.Today.AddDays(-15)
                    },
                    new MaterialEducativo
                    {
                        Titulo = "Video de sensibilización: EcoRAEE UAC en acción",
                        Tipo = "Video",
                        UrlArchivo = "https://www.youtube.com/watch?v=dQw4w9WgXcQ",
                        FechaPublicacion = DateTime.Today.AddDays(-8)
                    },
                    new MaterialEducativo
                    {
                        Titulo = "UAC supera meta de recolección de RAEE en jornada universitaria",
                        Tipo = "Noticia",
                        UrlArchivo = "https://www.uandina.edu.pe/",
                        FechaPublicacion = DateTime.Today.AddDays(-2)
                    }
                );

                await context.SaveChangesAsync();
            }
        }
    }
}
