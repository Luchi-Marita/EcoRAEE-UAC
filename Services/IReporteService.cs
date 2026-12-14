using EcoRAEE_UAC.Models.ViewModels;

namespace EcoRAEE_UAC.Services
{
    /// <summary>
    /// Contrato de servicio para la generación y exportación de reportes RSU.
    /// </summary>
    public interface IReporteService
    {
        /// <summary>
        /// Construye el modelo consolidado de reportes aplicando filtros opcionales.
        /// </summary>
        Task<ReporteViewModel> GenerarReporteAsync(DateTime? fechaInicio, DateTime? fechaFin, int? campanaId);

        /// <summary>
        /// Genera el archivo CSV compatible con Excel (UTF-8 con BOM) a partir del reporte.
        /// </summary>
        byte[] ExportarCsvExcel(ReporteViewModel reporte);
    }
}
