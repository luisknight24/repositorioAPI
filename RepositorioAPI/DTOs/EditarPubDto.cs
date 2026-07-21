using System.ComponentModel.DataAnnotations;

namespace RepositorioAPI.DTOs
{
    public class EditarPubDto
    {
        [Required]
        [MaxLength(250)]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        public string Resumen { get; set; } = string.Empty;

        public string? Doi { get; set; }

        [Required]
        public int CarreraId { get; set; }

        [Required]
        public string Autores { get; set; } = string.Empty;
    }
}
