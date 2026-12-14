using System.ComponentModel.DataAnnotations;

namespace EcoRAEE_UAC.Models
{
    public class MaterialEducativo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título del material educativo es obligatorio.")]
        [StringLength(160, MinimumLength = 3, ErrorMessage = "El título debe tener entre 3 y 160 caracteres.")]
        [Display(Name = "Título del material")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe seleccionar el tipo de material.")]
        [Display(Name = "Tipo de recurso")]
        public string Tipo { get; set; } = "Infografía"; // "Infografía", "Video", "PDF", "Noticia"

        [Display(Name = "Archivo o enlace del recurso")]
        [StringLength(500, ErrorMessage = "La ruta o enlace no puede superar los 500 caracteres.")]
        public string UrlArchivo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de publicación es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de publicación")]
        public DateTime FechaPublicacion { get; set; } = DateTime.Today;
    }
}
