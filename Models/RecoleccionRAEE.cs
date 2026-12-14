using System.ComponentModel.DataAnnotations;

namespace EcoRAEE_UAC.Models
{
    public class RecoleccionRAEE
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el tipo de residuo RAEE.")]
        [Display(Name = "Tipo de residuo RAEE")]
        public string TipoResiduo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La cantidad recolectada es obligatoria.")]
        [Range(0.01, 50000, ErrorMessage = "La cantidad debe ser mayor a 0.01 kg y menor a 50,000 kg.")]
        [Display(Name = "Cantidad (kg)")]
        public double Cantidad { get; set; }

        [Required(ErrorMessage = "El lugar de recolección es obligatorio.")]
        [StringLength(150, ErrorMessage = "El lugar no puede superar los 150 caracteres.")]
        [Display(Name = "Punto de recolección")]
        public string LugarRecoleccion { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de recolección es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de recolección")]
        public DateTime Fecha { get; set; } = DateTime.Today;

        [Display(Name = "Campaña asociada (opcional)")]
        public int? CampanaId { get; set; }
        public Campana? Campana { get; set; }
    }
}
