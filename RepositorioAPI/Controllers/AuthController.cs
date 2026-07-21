using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RepositorioAPI.Data;
using RepositorioAPI.DTOs;
using RepositorioAPI.Models;
using RepositorioAPI.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RepositorioAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly RepositorioContext _context;
        private readonly EmailService _emailSvc;
        private readonly IConfiguration _config;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            RepositorioContext context,
            EmailService emailSvc,
            IConfiguration config,
            ILogger<AuthController> logger)
        {
            _context = context;
            _emailSvc = emailSvc;
            _config = config;
            _logger = logger;
        }

        [HttpPost("registro")]
        public async Task<IActionResult> Registro([FromBody] RegistroDto dto)
        {
            try
            {
                var existeUsuario = await _context.Usuarios.AnyAsync(u => u.Correo == dto.Correo);
                if (existeUsuario)
                    return BadRequest("El correo ya se encuentra registrado.");

                // Generar código numérico de 6 dígitos
                var rnd = new Random();
                var codigoVerificacion = rnd.Next(100000, 999999).ToString();

                var nuevoUsuario = new Usuario
                {
                    NombreCompleto = dto.NombreCompleto,
                    Correo = dto.Correo,
                    //Encriptación de la contraseña
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                    CodigoVerificacion = codigoVerificacion,
                    CorreoVerificado = false
                };

                if (dto.Correo.ToLower() == "luis.balladaresr@outlook.com")
                {
                    nuevoUsuario.Rol = "Admin";
                }

                _context.Usuarios.Add(nuevoUsuario);
                await _context.SaveChangesAsync();

                // Se lanza el correo de forma asíncrona
                await _emailSvc.EnviarCodigoVerificacionAsync(dto.Correo, codigoVerificacion);

                return Ok(new { mensaje = "Registro exitoso. Revisa tu correo para verificar la cuenta." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fallo durante el registro del usuario {Correo}", dto.Correo);
                return StatusCode(500, "Error interno al procesar el registro.");
            }
        }

        [HttpPost("verificar")]
        public async Task<IActionResult> VerificarCodigo([FromBody] ValidarCodigoDto dto)
        {
            var usuarioDb = await _context.Usuarios.FirstOrDefaultAsync(u => u.Correo == dto.Correo);

            if (usuarioDb == null)
                return NotFound("Usuario no encontrado.");

            if (usuarioDb.CorreoVerificado)
                return BadRequest("La cuenta ya se encuentra verificada.");

            if (usuarioDb.CodigoVerificacion != dto.Codigo)
                return BadRequest("Código de verificación incorrecto.");

            usuarioDb.CorreoVerificado = true;
            usuarioDb.CodigoVerificacion = null; // Se limpia por seguridad

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Cuenta verificada correctamente. Ya puedes iniciar sesión." });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var usuarioDb = await _context.Usuarios.FirstOrDefaultAsync(u => u.Correo == dto.Correo);

            if (usuarioDb == null || !BCrypt.Net.BCrypt.Verify(dto.Password, usuarioDb.PasswordHash))
                return Unauthorized("Credenciales inválidas.");

            if (!usuarioDb.CorreoVerificado)
                return Unauthorized("Debes verificar tu correo antes de iniciar sesión.");

            //Generación de token JWT
            var jwtKey = _config["Jwt:Key"];
            if (string.IsNullOrEmpty(jwtKey))
            {
                _logger.LogError("No se encontró Jwt:Key en appsettings.");
                return StatusCode(500, "Error de configuración interna.");
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credenciales = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
            new Claim(JwtRegisteredClaimNames.Sub, usuarioDb.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, usuarioDb.Correo),
            new Claim(ClaimTypes.Role, usuarioDb.Rol),
            new Claim("nombre", usuarioDb.NombreCompleto)
        };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2), // Expiración prudente
                signingCredentials: credenciales);

            var tokenStr = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new
            {
                token = tokenStr,
                usuario = new { usuarioDb.Id, usuarioDb.NombreCompleto, usuarioDb.Correo }
            });
        }
    }
}
