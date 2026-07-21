using System.ComponentModel.DataAnnotations;

namespace RepositorioAPI.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Correo { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [MaxLength(6)]
        public string? CodigoVerificacion { get; set; }

        [Required]
        [MaxLength(20)]
        public string Rol { get; set; } = "Publicador"; // Puede ser "Publicador" o "Admin

        public bool CorreoVerificado { get; set; } = false;

        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
    }
}
