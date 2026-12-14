namespace EcoRAEE_UAC.Models.ViewModels
{
    public class ReporteViewModel
    {
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public int? CampanaId { get; set; }

        public int TotalCampanas { get; set; }
        public int TotalParticipantes { get; set; }
        public double TotalRaeeKg { get; set; }
        public double Co2EvitadoKg => Math.Round(TotalRaeeKg * 1.44, 2);
        public double MetalesRecuperablesKg => Math.Round(TotalRaeeKg * 0.48, 2);

        public List<ParticipantePorCampanaItem> ParticipantesPorCampana { get; set; } = new();
        public List<RaeePorTipoItem> RaeePorTipo { get; set; } = new();
        public List<RaeePorLugarItem> RaeePorLugar { get; set; } = new();
        public List<RecoleccionRAEE> DetalleRecolecciones { get; set; } = new();
        public List<Participante> DetalleParticipantes { get; set; } = new();
    }

    public class ParticipantePorCampanaItem
    {
        public string CampanaNombre { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public string Responsable { get; set; } = string.Empty;
        public int Estudiantes { get; set; }
        public int Docentes { get; set; }
        public int Ciudadanos { get; set; }
        public int Total => Estudiantes + Docentes + Ciudadanos;
        public double RaeeKg { get; set; }
    }

    public class RaeePorTipoItem
    {
        public string TipoResiduo { get; set; } = string.Empty;
        public int Registros { get; set; }
        public double TotalKg { get; set; }
        public double Porcentaje { get; set; }
    }

    public class RaeePorLugarItem
    {
        public string Lugar { get; set; } = string.Empty;
        public int Registros { get; set; }
        public double TotalKg { get; set; }
    }
}
