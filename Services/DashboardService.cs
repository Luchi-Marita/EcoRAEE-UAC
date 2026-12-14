using EcoRAEE_UAC.Data;
using EcoRAEE_UAC.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE_UAC.Services
{
    /// <summary>
    /// Implementación del servicio de indicadores institucionales para el Dashboard.
    /// </summary>
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public async Task<DashboardViewModel> ObtenerIndicadoresAsync()
        {
            var hoy = DateTime.Today;
            var vm = new DashboardViewModel
            {
                TotalCampanas = await _context.Campanas.CountAsync(),
                CampanasProximas = await _context.Campanas.CountAsync(c => c.Fecha >= hoy),
                TotalMateriales = await _context.MaterialesEducativos.CountAsync()
            };

            var participantes = await _context.Participantes.AsNoTracking().ToListAsync();
            vm.TotalParticipantes = participantes.Count;
            vm.TotalEstudiantes = participantes.Count(p => p.Tipo == "Estudiante");
            vm.TotalDocentes = participantes.Count(p => p.Tipo == "Docente");
            vm.TotalCiudadanos = participantes.Count(p => p.Tipo == "Ciudadano");

            var recolecciones = await _context.RecoleccionesRAEE
                .Include(r => r.Campana)
                .AsNoTracking()
                .ToListAsync();

            vm.TotalRaeeKg = Math.Round(recolecciones.Sum(r => r.Cantidad), 2);

            vm.ProximasCampanas = await _context.Campanas
                .AsNoTracking()
                .OrderByDescending(c => c.Fecha >= hoy)
                .ThenBy(c => c.Fecha)
                .Take(4)
                .ToListAsync();

            vm.UltimasRecolecciones = recolecciones
                .OrderByDescending(r => r.Fecha)
                .Take(5)
                .ToList();

            vm.UltimosMateriales = await _context.MaterialesEducativos
                .AsNoTracking()
                .OrderByDescending(m => m.FechaPublicacion)
                .Take(4)
                .ToListAsync();

            if (vm.TotalRaeeKg > 0)
            {
                vm.RaeePorCategoria = recolecciones
                    .GroupBy(r => r.TipoResiduo)
                    .Select(g => new CategoriaRaeeResumen
                    {
                        TipoResiduo = g.Key,
                        TotalKg = Math.Round(g.Sum(x => x.Cantidad), 2),
                        Porcentaje = Math.Round(g.Sum(x => x.Cantidad) / vm.TotalRaeeKg * 100, 1)
                    })
                    .OrderByDescending(x => x.TotalKg)
                    .ToList();
            }

            return vm;
        }
    }
}
