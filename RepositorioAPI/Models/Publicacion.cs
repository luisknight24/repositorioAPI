using System.ComponentModel.DataAnnotations;

namespace RepositorioAPI.Models
{
    public class Publicacion
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(250)]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        public string Resumen { get; set; } = string.Empty;

        [Required]
        public DateTime FechaPublicacion { get; set; }

        [MaxLength(100)]
        public string? Doi { get; set; }

        [MaxLength(500)]
        public string? UrlExterno { get; set; } // Enlace a repositorios externos

        [Required]
        public int CarreraId { get; set; }

        public Carrera? Carrera { get; set; }

        public int? UsuarioId { get; set; }
        
        public Usuario? Usuario { get; set; }

        public ICollection<Autor> Autores { get; set; } = new List<Autor>();

        public ICollection<Fichero> Ficheros { get; set; } = new List<Fichero>();
    }
}
