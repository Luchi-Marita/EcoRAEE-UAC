using System.ComponentModel.DataAnnotations;

namespace EcoRAEE_UAC.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre completo es obligatorio.")]
        [StringLength(120)]
        [Display(Name = "Nombre completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo institucional o personal es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido.")]
        [StringLength(150)]
        [Display(Name = "Correo electrónico")]
        public string Correo { get; set; } = string.Empty;

        [Required]
        [StringLength(256)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [StringLength(40)]
        [Display(Name = "Rol en el sistema")]
        public string Rol { get; set; } = "Estudiante"; // ComisionRSU, Docente, Estudiante, Ciudadano

        public bool Activo { get; set; } = true;
    }

    public static class RolesSistema
    {
        public const string ComisionRSU = "ComisionRSU";
        public const string Docente = "Docente";
        public const string Estudiante = "Estudiante";
        public const string Ciudadano = "Ciudadano";

        public static string ObtenerEtiqueta(string rol) => rol switch
        {
            ComisionRSU => "Comisión de RSU",
            Docente => "Docente Responsable",
            Estudiante => "Estudiante Voluntario",
            Ciudadano => "Ciudadano Beneficiario",
            _ => rol
        };
    }
}
