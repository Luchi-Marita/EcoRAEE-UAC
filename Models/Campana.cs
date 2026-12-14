using System.ComponentModel.DataAnnotations;

namespace EcoRAEE_UAC.Models
{
    public class Campana
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la campaña es obligatorio.")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 150 caracteres.")]
        [Display(Name = "Nombre de la campaña")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de la campaña es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha programada")]
        public DateTime Fecha { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "El lugar de realización es obligatorio.")]
        [StringLength(150, ErrorMessage = "El lugar no puede superar los 150 caracteres.")]
        [Display(Name = "Lugar o sede")]
        public string Lugar { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre del responsable es obligatorio.")]
        [StringLength(120, ErrorMessage = "El nombre del responsable no puede superar los 120 caracteres.")]
        [Display(Name = "Responsable")]
        public string Responsable { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción de la campaña es obligatoria.")]
        [StringLength(1000, ErrorMessage = "La descripción no puede superar los 1000 caracteres.")]
        [Display(Name = "Descripción y objetivos")]
        public string Descripcion { get; set; } = string.Empty;

        public ICollection<Participante> Participantes { get; set; } = new List<Participante>();
        public ICollection<RecoleccionRAEE> Recolecciones { get; set; } = new List<RecoleccionRAEE>();
    }
}
