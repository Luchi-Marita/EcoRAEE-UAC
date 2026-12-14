using EcoRAEE_UAC.Data;
using EcoRAEE_UAC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE_UAC.Controllers
{
    /// <summary>
    /// Controlador para la generación de reportes de impacto ambiental y exportación PDF/Excel para RSU.
    /// </summary>
    [Authorize]
    public class ReportesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IReporteService _reporteService;

        public ReportesController(ApplicationDbContext context, IReporteService reporteService)
        {
            _context = context;
            _reporteService = reporteService;
        }

        /// <summary>
        /// Muestra el panel de reportes con filtros por rango de fechas y campaña.
        /// </summary>
        public async Task<IActionResult> Index(DateTime? fechaInicio, DateTime? fechaFin, int? campanaId)
        {
            var vm = await _reporteService.GenerarReporteAsync(fechaInicio, fechaFin, campanaId);
            ViewBag.Campanas = new SelectList(
                await _context.Campanas.OrderByDescending(c => c.Fecha).ToListAsync(),
                "Id", "Nombre", campanaId);
            return View(vm);
        }

        /// <summary>
        /// Genera la vista institucional optimizada para impresión y guardado en PDF.
        /// </summary>
        public async Task<IActionResult> ExportarPdf(DateTime? fechaInicio, DateTime? fechaFin, int? campanaId)
        {
            var vm = await _reporteService.GenerarReporteAsync(fechaInicio, fechaFin, campanaId);
            ViewBag.NombreCampanaFiltro = campanaId.HasValue
                ? (await _context.Campanas.FindAsync(campanaId.Value))?.Nombre ?? "Todas"
                : "Todas las campañas";
            return View(vm);
        }

        /// <summary>
        /// Descarga el reporte consolidado en formato CSV compatible con Microsoft Excel.
        /// </summary>
        public async Task<IActionResult> ExportarExcel(DateTime? fechaInicio, DateTime? fechaFin, int? campanaId)
        {
            var vm = await _reporteService.GenerarReporteAsync(fechaInicio, fechaFin, campanaId);
            var bytes = _reporteService.ExportarCsvExcel(vm);
            var fileName = $"Reporte_EcoRAEE_UAC_{DateTime.Now:yyyyMMdd_HHmm}.csv";
            return File(bytes, "text/csv; charset=utf-8", fileName);
        }
    }
}
