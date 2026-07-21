using System.Net;
using System.Net.Mail;

namespace RepositorioAPI.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task EnviarCodigoVerificacionAsync(string correoDestino, string codigo)
        {
            var smtpHost = _config["Smtp:Host"];
            var smtpPort = int.Parse(_config["Smtp:Port"]!);
            var correoOrigen = _config["Smtp:CorreoOrigen"];
            var passApp = _config["Smtp:PasswordApp"];

            var cliente = new SmtpClient(smtpHost, smtpPort)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(correoOrigen, passApp)
            };

            var direccionOrigen = new MailAddress(correoOrigen!, "Biblioteca Digital ISTLC");
            var direccionDestino = new MailAddress(correoDestino);

            var mensaje = new MailMessage(direccionOrigen, direccionDestino)
            {
                Subject = "Código de verificación - Biblioteca Digital",
                Body = $@"
                <div style='font-family: Arial, sans-serif; padding: 20px; color: #334155;'>
                    <h2 style='color: #004d80;'>¡Hola! Gracias por registrarte.</h2>
                    <p>Para activar tu cuenta y poder subir documentos al repositorio, ingresa el siguiente código de verificación de 6 dígitos:</p>
                    <div style='background-color: #f1f5f9; padding: 15px; border-radius: 8px; text-align: center; margin: 20px 0; width: fit-content;'>
                        <h1 style='color: #0f172a; letter-spacing: 8px; margin: 0;'>{codigo}</h1>
                    </div>
                    <p style='font-size: 0.9em; color: #64748b;'>Si tú no solicitaste este registro, ignora este mensaje.</p>
                </div>",
                IsBodyHtml = true
            };

            await cliente.SendMailAsync(mensaje);
        }
    }
}
