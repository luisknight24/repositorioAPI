using System.ComponentModel.DataAnnotations;

namespace RepositorioAPI.Models
{
    public class Fichero
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(250)]
        public string NombreArchivo { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string RutaAcceso { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Tamano { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Formato { get; set; } = string.Empty;

        [Required]
        public int PublicacionId { get; set; }

        public Publicacion? Publicacion { get; set; }
    }
}
