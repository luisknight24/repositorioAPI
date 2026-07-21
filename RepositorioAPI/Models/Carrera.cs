using System.ComponentModel.DataAnnotations;

namespace RepositorioAPI.Models
{
    public class Carrera
    {
        [Key]
        public int id { get; set; }

        [Required]
        [MaxLength(150)]
        public string nombre { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string descripcion { get; set; }

        public bool Activa { get; set; } = true;

        public ICollection<Publicacion> Publicaciones { get; set; } = new List<Publicacion>();
    }
}
