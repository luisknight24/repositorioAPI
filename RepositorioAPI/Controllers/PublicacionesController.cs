using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepositorioAPI.Data;
using RepositorioAPI.DTOs;
using RepositorioAPI.Models;
using System.Security.Claims;

namespace RepositorioAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PublicacionesController : ControllerBase
    {
        private readonly RepositorioContext _context;
        private readonly ILogger<PublicacionesController> _logger;
        private readonly IWebHostEnvironment _env;

        public PublicacionesController(RepositorioContext context, ILogger<PublicacionesController> logger, IWebHostEnvironment env )
        {
            _context = context;
            _logger = logger;
            _env = env;
        }

        [HttpGet("carrera/{carreraId}")]
        public async Task<IActionResult> GetPorCarrera(int carreraId)
        {
            try
            {
                // Validamos que la carrera exista antes de buscar publicaciones
                var existeCarrera = await _context.Carreras.AnyAsync(c => c.id == carreraId);
                if (!existeCarrera)
                {
                    return BadRequest("La carrera solicitada no es válida.");
                }

                var listaPublicaciones = await _context.Publicaciones
                .Include(p => p.Autores)
                .Include(p => p.Ficheros) // Agregamos el join con Ficheros
                .Where(p => p.CarreraId == carreraId)
                .Select(p => new
                {
                    p.Id,
                    p.Titulo,
                    p.FechaPublicacion,
                    Autores = p.Autores.Select(a => a.NombreCompleto).ToList(),
                    // Tomamos la ruta del primer archivo adjunto (si existe)
                    ArchivoUrl = p.Ficheros.Select(f => f.RutaAcceso).FirstOrDefault(),
                    UrlExterno = p.UrlExterno
                })
                .ToListAsync();

                return Ok(listaPublicaciones);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al filtrar publicaciones por la carrera ID: {CarreraId}", carreraId);
                return StatusCode(500, "Hubo un problema al consultar el repositorio de documentos.");
            }
        }

        [Authorize]
        [HttpPost("registrar")]
        public async Task<IActionResult> RegistrarDocumento([FromForm] SubirPubDto dto)
        {
            try
            {
                if ((dto.Archivo == null || dto.Archivo.Length == 0) && string.IsNullOrWhiteSpace(dto.UrlExterno))
                {
                    return BadRequest("Debes adjuntar un archivo PDF o proporcionar un enlace externo.");
                }

                //var rutaCarpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                //if (!Directory.Exists(rutaCarpeta)) Directory.CreateDirectory(rutaCarpeta);

                //var nombreArchivo = $"{Guid.NewGuid()}_{dto.Archivo.FileName}";
                //var rutaFisica = Path.Combine(rutaCarpeta, nombreArchivo);

                //using (var stream = new FileStream(rutaFisica, FileMode.Create))
                //{
                //    await dto.Archivo.CopyToAsync(stream);
                //}

                // Se separan los autores por punto y coma
                var listaNombres = dto.Autores.Split(';')
                    .Select(a => a.Trim())
                    .Where(a => !string.IsNullOrEmpty(a))
                    .ToList();

                var autoresDb = new List<Autor>();

                foreach (var nom in listaNombres)
                {
                    var autorExistente = await _context.Autores.FirstOrDefaultAsync(a => a.NombreCompleto == nom);
                    if (autorExistente != null) autoresDb.Add(autorExistente);
                    else autoresDb.Add(new Autor { NombreCompleto = nom });
                }

                var usuarioIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                int? usuarioActualId = usuarioIdStr != null ? int.Parse(usuarioIdStr) : null;

                var nuevaPub = new Publicacion
                {
                    Titulo = dto.Titulo,
                    Resumen = dto.Resumen,
                    Doi = dto.Doi,
                    CarreraId = dto.CarreraId,
                    FechaPublicacion = DateTime.UtcNow,
                    Autores = autoresDb,
                    UsuarioId = usuarioActualId,
                    UrlExterno = dto.UrlExterno
                };

                // Solo intentamos guardar y vincular el archivo si realmente se envió uno
                if (dto.Archivo != null && dto.Archivo.Length > 0)
                {
                    var rutaCarpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                    if (!Directory.Exists(rutaCarpeta)) Directory.CreateDirectory(rutaCarpeta);

                    var nombreArchivo = $"{Guid.NewGuid()}_{dto.Archivo.FileName}";
                    var rutaFisica = Path.Combine(rutaCarpeta, nombreArchivo);

                    using (var stream = new FileStream(rutaFisica, FileMode.Create))
                    {
                        await dto.Archivo.CopyToAsync(stream);
                    }

                    nuevaPub.Ficheros.Add(new Fichero
                    {
                        NombreArchivo = dto.Archivo.FileName,
                        RutaAcceso = $"/uploads/{nombreArchivo}",
                        Tamano = $"{(dto.Archivo.Length / 1024f / 1024f):0.00} MB",
                        Formato = "Adobe PDF"
                    });
                }
                _context.Publicaciones.Add(nuevaPub);
                await _context.SaveChangesAsync();

                return Ok(new { mensaje = "Documento registrado con éxito" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al registrar documento.");
                return StatusCode(500, "Error interno.");
            }
        }

        [HttpGet("buscar")]
        public async Task<IActionResult> BuscarDocs([FromQuery] string termino)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(termino))
                {
                    // Si envían vacío, retornamos una lista vacía
                    return Ok(new List<object>());
                }

                termino = termino.ToLower().Trim();

                // Rastrear coincidencias usando el operador OR (||) en SQL
                var resultados = await _context.Publicaciones
                    .Include(p => p.Autores)
                    .Include(p => p.Ficheros)
                    .Where(p => p.Titulo.ToLower().Contains(termino) ||
                                (p.Doi != null && p.Doi.ToLower().Contains(termino)) ||
                                p.Autores.Any(a => a.NombreCompleto.ToLower().Contains(termino)))
                    .Select(p => new
                    {
                        p.Id,
                        p.Titulo,
                        p.FechaPublicacion,
                        Autores = p.Autores.Select(a => a.NombreCompleto).ToList(),
                        ArchivoUrl = p.Ficheros.Select(f => f.RutaAcceso).FirstOrDefault(),
                        UrlExterno = p.UrlExterno
                    })
                    .ToListAsync();

                return Ok(resultados);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fallo al ejecutar la búsqueda con el término: {Termino}", termino);
                return StatusCode(500, "Error interno al procesar la búsqueda.");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPorId(int id)
        {
            try
            {
                var publicacion = await _context.Publicaciones
                    .Include(p => p.Autores)
                    .Include(p => p.Ficheros)
                    .Include(p => p.Carrera) // Hacemos join con la carrera para mostrar el nombre
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (publicacion == null)
                {
                    return NotFound("El documento solicitado no existe.");
                }

                var resultado = new
                {
                    publicacion.Id,
                    publicacion.Titulo,
                    publicacion.Resumen,
                    publicacion.FechaPublicacion,
                    publicacion.Doi,
                    Carrera = publicacion.Carrera?.nombre,
                    Autores = publicacion.Autores.Select(a => a.NombreCompleto).ToList(),
                    ArchivoUrl = publicacion.Ficheros.Select(f => f.RutaAcceso).FirstOrDefault(),
                    ArchivoNombre = publicacion.Ficheros.Select(f => f.NombreArchivo).FirstOrDefault(),
                    ArchivoTamano = publicacion.Ficheros.Select(f => f.Tamano).FirstOrDefault()
                };

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fallo al consultar el documento con ID: {Id}", id);
                return StatusCode(500, "Error interno al procesar el detalle del documento.");
            }
        }

        [Authorize]
        [HttpGet("gestion")]
        public async Task<IActionResult> ObtenerTodasParaGestion()
        {
            try
            {
                var usuarioIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var rol = User.FindFirst(ClaimTypes.Role)?.Value;

                if (usuarioIdStr == null) return Unauthorized();
                int usuarioId = int.Parse(usuarioIdStr);

                var query = _context.Publicaciones.Include(p => p.Carrera).AsQueryable();

                // Si es un publicador normal, se le muestra solo sus documentos.
                if (rol != "Admin")
                {
                    query = query.Where(p => p.UsuarioId == usuarioId);
                }

                var lista = await query
                    .Select(p => new
                    {
                        p.Id,
                        p.Titulo,
                        Carrera = p.Carrera!.nombre,
                        p.FechaPublicacion
                    })
                    .OrderByDescending(p => p.FechaPublicacion)
                    .ToListAsync();

                return Ok(lista);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener lista de gestión aislada.");
                return StatusCode(500, "Error interno.");
            }
        }

        [Authorize]
        [HttpDelete("eliminar/{id}")]
        public async Task<IActionResult> EliminarDocumento(int id)
        {
            try
            {
                var publicacion = await _context.Publicaciones
                    .Include(p => p.Ficheros)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (publicacion == null)
                    return NotFound("Documento no encontrado.");

                //Verificar propiedad o rol
                var usuarioIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var rol = User.FindFirst(ClaimTypes.Role)?.Value;
                int usuarioId = int.Parse(usuarioIdStr!);

                if (rol != "Admin" && publicacion.UsuarioId != usuarioId)
                {
                    return StatusCode(403, "No tienes permisos para eliminar un documento que no te pertenece.");
                }

                //Eliminar el archivo físico del servidor
                var fichero = publicacion.Ficheros.FirstOrDefault();
                if (fichero != null)
                {
                    // Convertimos la ruta web ("/uploads/archivo.pdf") a ruta física en el disco
                    var nombreArchivo = fichero.RutaAcceso.Replace("/uploads/", "");
                    var rutaFisica = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", nombreArchivo);

                    if (System.IO.File.Exists(rutaFisica))
                    {
                        System.IO.File.Delete(rutaFisica);
                    }
                }

                //Eliminar el registro de la base de datos
                _context.Publicaciones.Remove(publicacion);
                await _context.SaveChangesAsync();

                return Ok(new { mensaje = "Documento y archivo eliminados correctamente." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fallo al eliminar el documento con ID: {Id}", id);
                return StatusCode(500, "Error interno al procesar la eliminación.");
            }
        }

        [Authorize]
        [HttpPut("editar/{id}")]
        public async Task<IActionResult> EditarDocumento(int id, [FromBody] DTOs.EditarPubDto dto) // Cambiado a EditarPubDto
        {
            try
            {
                // Cargamos la publicación incluyendo sus autores actuales para poder actualizarlos
                var publicacion = await _context.Publicaciones
                    .Include(p => p.Autores)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (publicacion == null) return NotFound("Documento no encontrado.");

                var usuarioIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                var rol = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
                int usuarioId = int.Parse(usuarioIdStr!);

                if (rol != "Admin" && publicacion.UsuarioId != usuarioId)
                {
                    return StatusCode(403, "No tienes permisos para modificar este documento.");
                }

                // Actualización de metadatos básicos
                publicacion.Titulo = dto.Titulo;
                publicacion.Resumen = dto.Resumen;
                publicacion.Doi = dto.Doi;
                publicacion.CarreraId = dto.CarreraId;

                // ACTUALIZACIÓN DE AUTORES CON NUEVA REGLA (punto y coma)
                publicacion.Autores.Clear(); // Limpiamos las relaciones viejas

                var listaNombres = dto.Autores.Split(';')
                    .Select(a => a.Trim())
                    .Where(a => !string.IsNullOrEmpty(a))
                    .ToList();

                foreach (var nom in listaNombres)
                {
                    var autorExistente = await _context.Autores.FirstOrDefaultAsync(a => a.NombreCompleto == nom);
                    if (autorExistente != null)
                    {
                        publicacion.Autores.Add(autorExistente);
                    }
                    else
                    {
                        publicacion.Autores.Add(new Autor { NombreCompleto = nom });
                    }
                }

                await _context.SaveChangesAsync();
                return Ok(new { mensaje = "Documento actualizado correctamente." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al editar el documento {Id}", id);
                return StatusCode(500, "Error interno al procesar la actualización.");
            }
        }

        [HttpGet("metricas")]
        public async Task<IActionResult> ObtenerMetricasInicio()
        {
            try
            {
                // Realizamos consultas de agregación rápidas en SQL
                var totalDocs = await _context.Publicaciones.CountAsync();
                var totalAutores = await _context.Autores.CountAsync();
                var totalCarreras = await _context.Carreras.CountAsync();

                // Opcional: Contar solo usuarios que ya verificaron su correo
                var totalUsuarios = await _context.Usuarios.CountAsync(u => u.CorreoVerificado);

                var infoMetricas = new
                {
                    TotalDocumentos = totalDocs,
                    TotalAutores = totalAutores,
                    TotalCarreras = totalCarreras,
                    TotalUsuarios = totalUsuarios
                };

                return Ok(infoMetricas);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al recopilar las métricas del repositorio.");
                return StatusCode(500, "Error interno al calcular estadísticas.");
            }
        }
    }
}
