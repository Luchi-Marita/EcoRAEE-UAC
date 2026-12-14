using System.ComponentModel.DataAnnotations;

namespace EcoRAEE_UAC.Models
{
    public class Participante
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre completo es obligatorio.")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 150 caracteres.")]
        [Display(Name = "Nombre completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe seleccionar el tipo de participante.")]
        [Display(Name = "Tipo de participante")]
        public string Tipo { get; set; } = "Estudiante"; // "Estudiante", "Docente", "Ciudadano"

        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido (ejemplo: usuario@uandina.edu.pe).")]
        [StringLength(150, ErrorMessage = "El correo no puede superar los 150 caracteres.")]
        [Display(Name = "Correo electrónico")]
        public string Correo { get; set; } = string.Empty;

        [Display(Name = "Campaña asignada")]
        public int? CampanaId { get; set; }
        public Campana? Campana { get; set; }
    }
}
