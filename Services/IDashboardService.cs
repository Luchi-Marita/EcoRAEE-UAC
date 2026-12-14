using EcoRAEE_UAC.Models.ViewModels;

namespace EcoRAEE_UAC.Services
{
    /// <summary>
    /// Contrato de servicio para los indicadores del panel principal (Dashboard) de EcoRAEE UAC.
    /// </summary>
    public interface IDashboardService
    {
        /// <summary>
        /// Obtiene los indicadores clave, campañas recientes y distribución de RAEE.
        /// </summary>
        Task<DashboardViewModel> ObtenerIndicadoresAsync();
    }
}
