using System.ComponentModel.DataAnnotations;

namespace RepositorioAPI.Models
{
    public class Autor
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string NombreCompleto { get; set; } = string.Empty;

        [EmailAddress]
        [MaxLength(100)]
        public string? Correo { get; set; }

        public ICollection<Publicacion> Publicaciones { get; set; } = new List<Publicacion>();
    }
}
