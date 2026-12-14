using System.Text;
using EcoRAEE_UAC.Data;
using EcoRAEE_UAC.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE_UAC.Services
{
    /// <summary>
    /// Servicio encargado de consolidar indicadores de impacto ambiental y exportar reportes para RSU.
    /// </summary>
    public class ReporteService : IReporteService
    {
        private readonly ApplicationDbContext _context;

        public ReporteService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public async Task<ReporteViewModel> GenerarReporteAsync(DateTime? fechaInicio, DateTime? fechaFin, int? campanaId)
        {
            var campanasQuery = _context.Campanas
                .Include(c => c.Participantes)
                .Include(c => c.Recolecciones)
                .AsNoTracking()
                .AsQueryable();

            if (campanaId.HasValue)
                campanasQuery = campanasQuery.Where(c => c.Id == campanaId.Value);

            if (fechaInicio.HasValue)
                campanasQuery = campanasQuery.Where(c => c.Fecha >= fechaInicio.Value.Date);

            if (fechaFin.HasValue)
                campanasQuery = campanasQuery.Where(c => c.Fecha <= fechaFin.Value.Date);

            var campanas = await campanasQuery.OrderByDescending(c => c.Fecha).ToListAsync();

            var recoleccionesQuery = _context.RecoleccionesRAEE
                .Include(r => r.Campana)
                .AsNoTracking()
                .AsQueryable();

            if (campanaId.HasValue)
                recoleccionesQuery = recoleccionesQuery.Where(r => r.CampanaId == campanaId.Value);

            if (fechaInicio.HasValue)
                recoleccionesQuery = recoleccionesQuery.Where(r => r.Fecha >= fechaInicio.Value.Date);

            if (fechaFin.HasValue)
                recoleccionesQuery = recoleccionesQuery.Where(r => r.Fecha <= fechaFin.Value.Date);

            var recolecciones = await recoleccionesQuery.OrderByDescending(r => r.Fecha).ToListAsync();

            var participantesQuery = _context.Participantes
                .Include(p => p.Campana)
                .AsNoTracking()
                .AsQueryable();

            if (campanaId.HasValue)
                participantesQuery = participantesQuery.Where(p => p.CampanaId == campanaId.Value);

            var participantes = await participantesQuery.OrderBy(p => p.NombreCompleto).ToListAsync();
            var totalRaee = Math.Round(recolecciones.Sum(r => r.Cantidad), 2);

            return new ReporteViewModel
            {
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,
                CampanaId = campanaId,
                TotalCampanas = campanas.Count,
                TotalParticipantes = participantes.Count,
                TotalRaeeKg = totalRaee,
                DetalleRecolecciones = recolecciones,
                DetalleParticipantes = participantes,
                ParticipantesPorCampana = campanas.Select(c => new ParticipantePorCampanaItem
                {
                    CampanaNombre = c.Nombre,
                    Fecha = c.Fecha,
                    Responsable = c.Responsable,
                    Estudiantes = c.Participantes.Count(p => p.Tipo == "Estudiante"),
                    Docentes = c.Participantes.Count(p => p.Tipo == "Docente"),
                    Ciudadanos = c.Participantes.Count(p => p.Tipo == "Ciudadano"),
                    RaeeKg = Math.Round(c.Recolecciones.Sum(r => r.Cantidad), 2)
                }).ToList(),
                RaeePorTipo = recolecciones
                    .GroupBy(r => r.TipoResiduo)
                    .Select(g => new RaeePorTipoItem
                    {
                        TipoResiduo = g.Key,
                        Registros = g.Count(),
                        TotalKg = Math.Round(g.Sum(x => x.Cantidad), 2),
                        Porcentaje = totalRaee > 0 ? Math.Round(g.Sum(x => x.Cantidad) / totalRaee * 100, 1) : 0
                    })
                    .OrderByDescending(x => x.TotalKg)
                    .ToList(),
                RaeePorLugar = recolecciones
                    .GroupBy(r => r.LugarRecoleccion)
                    .Select(g => new RaeePorLugarItem
                    {
                        Lugar = g.Key,
                        Registros = g.Count(),
                        TotalKg = Math.Round(g.Sum(x => x.Cantidad), 2)
                    })
                    .OrderByDescending(x => x.TotalKg)
                    .ToList()
            };
        }

        /// <inheritdoc />
        public byte[] ExportarCsvExcel(ReporteViewModel reporte)
        {
            var sb = new StringBuilder();
            sb.AppendLine("REPORTE INSTITUCIONAL ECORAEE UAC - COMISIÓN DE RESPONSABILIDAD SOCIAL UNIVERSITARIA");
            sb.AppendLine($"Generado el;{DateTime.Now:dd/MM/yyyy HH:mm}");
            sb.AppendLine($"Total Campañas;{reporte.TotalCampanas};Total Participantes;{reporte.TotalParticipantes};Total RAEE (kg);{reporte.TotalRaeeKg:N2};CO2 Evitado (kg);{reporte.Co2EvitadoKg:N2}");
            sb.AppendLine();

            sb.AppendLine("RESUMEN DE PARTICIPANTES Y RAEE POR CAMPAÑA");
            sb.AppendLine("Campaña;Fecha;Responsable;Estudiantes;Docentes;Ciudadanos;Total Participantes;RAEE Recolectado (kg)");
            foreach (var c in reporte.ParticipantesPorCampana)
            {
                sb.AppendLine($"\"{c.CampanaNombre}\";{c.Fecha:dd/MM/yyyy};\"{c.Responsable}\";{c.Estudiantes};{c.Docentes};{c.Ciudadanos};{c.Total};{c.RaeeKg:N2}");
            }
            sb.AppendLine();

            sb.AppendLine("DESGLOSE DE RAEE POR TIPO DE RESIDUO");
            sb.AppendLine("Tipo de Residuo;Registros;Cantidad Total (kg);Porcentaje (%)");
            foreach (var t in reporte.RaeePorTipo)
            {
                sb.AppendLine($"\"{t.TipoResiduo}\";{t.Registros};{t.TotalKg:N2};{t.Porcentaje:N1}%");
            }
            sb.AppendLine();

            sb.AppendLine("DETALLE DE RECOLECCIONES RAEE");
            sb.AppendLine("Fecha;Tipo de Residuo;Cantidad (kg);Punto de Recolección;Campaña");
            foreach (var r in reporte.DetalleRecolecciones)
            {
                sb.AppendLine($"{r.Fecha:dd/MM/yyyy};\"{r.TipoResiduo}\";{r.Cantidad:N2};\"{r.LugarRecoleccion}\";\"{r.Campana?.Nombre ?? "Sin campaña asignada"}\"");
            }

            var preamble = Encoding.UTF8.GetPreamble();
            var content = Encoding.UTF8.GetBytes(sb.ToString());
            return preamble.Concat(content).ToArray();
        }
    }
}
