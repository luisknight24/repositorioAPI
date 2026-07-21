using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepositorioAPI.Data;

namespace RepositorioAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarrerasController : ControllerBase
    {
        private readonly RepositorioContext _context;
        private readonly ILogger<CarrerasController> _logger;

        public CarrerasController(RepositorioContext context, ILogger<CarrerasController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetCarreras()
        {
            try
            {
                // Traemos solo las activas para no llenar el UI con opciones obsoletas
                var carrerasDb = await _context.Carreras
                    .Where(c => c.Activa)
                    .Select(c => new
                    {
                        c.id,
                        c.nombre,
                        c.descripcion
                    })
                    .ToListAsync();

                if (!carrerasDb.Any())
                {
                    return NotFound("No se encontraron carreras configuradas.");
                }

                return Ok(carrerasDb);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fallo al consultar el listado de carreras en la BD.");
                return StatusCode(500, "Error interno del servidor al procesar las carreras.");
            }
        }
    }
}
