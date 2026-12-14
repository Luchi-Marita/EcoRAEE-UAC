using System.Diagnostics;
using EcoRAEE_UAC.Models;
using EcoRAEE_UAC.Models.ViewModels;
using EcoRAEE_UAC.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcoRAEE_UAC.Controllers
{
    /// <summary>
    /// Controlador principal encargado del Dashboard institucional y vistas generales.
    /// </summary>
    public class HomeController : Controller
    {
        private readonly IDashboardService _dashboardService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IDashboardService dashboardService, ILogger<HomeController> logger)
        {
            _dashboardService = dashboardService;
            _logger = logger;
        }

        /// <summary>
        /// Muestra el panel inicial con indicadores clave de campañas, participantes y RAEE.
        /// </summary>
        public async Task<IActionResult> Index()
        {
            try
            {
                var vm = await _dashboardService.ObtenerIndicadoresAsync();
                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error al cargar indicadores del dashboard.");
                ViewBag.DbWarning = "No se pudo conectar a la base de datos MySQL. Verifique que el servicio esté activo.";
                return View(new DashboardViewModel());
            }
        }

        /// <summary>
        /// Muestra la política de privacidad y uso institucional del sistema.
        /// </summary>
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
