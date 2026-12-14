namespace EcoRAEE_UAC.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalCampanas { get; set; }
        public int CampanasProximas { get; set; }
        public int TotalParticipantes { get; set; }
        public int TotalEstudiantes { get; set; }
        public int TotalDocentes { get; set; }
        public int TotalCiudadanos { get; set; }
        public double TotalRaeeKg { get; set; }
        public double Co2EvitadoKg => Math.Round(TotalRaeeKg * 1.44, 2); // Factor estimado de CO2 evitado por kg de RAEE reciclado
        public int TotalMateriales { get; set; }

        public List<Campana> ProximasCampanas { get; set; } = new();
        public List<RecoleccionRAEE> UltimasRecolecciones { get; set; } = new();
        public List<MaterialEducativo> UltimosMateriales { get; set; } = new();
        public List<CategoriaRaeeResumen> RaeePorCategoria { get; set; } = new();
    }

    public class CategoriaRaeeResumen
    {
        public string TipoResiduo { get; set; } = string.Empty;
        public double TotalKg { get; set; }
        public double Porcentaje { get; set; }
    }
}
