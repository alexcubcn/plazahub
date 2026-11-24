using ParkingHub.Application.Contracts;

namespace ParkingHub.Infrastructure.Email;

public static class PasswordResetEmailBuilder
{
    public static EmailMessage Build(string emailDestino, string frontendBaseUrl, string rawToken)
    {
        var link = $"{frontendBaseUrl}/auth/reset-password?token={Uri.EscapeDataString(rawToken)}";

        var html = $"""
            <div style="font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;">
              <h2 style="color: #1E3A5F;">Recupera tu contraseña — Aparkio</h2>
              <p>Hemos recibido una solicitud para restablecer la contraseña de tu cuenta.</p>
              <p>Haz clic en el botón de abajo para elegir una contraseña nueva. El enlace expira en <strong>1 hora</strong>.</p>
              <p style="text-align: center; margin: 32px 0;">
                <a href="{link}"
                   style="background-color: #1E3A5F; color: white; padding: 14px 28px;
                          text-decoration: none; border-radius: 4px; font-size: 16px;">
                  Restablecer contraseña
                </a>
              </p>
              <p style="color: #666; font-size: 13px;">
                Si no solicitaste este cambio, puedes ignorar este mensaje. Tu contraseña no cambiará.
              </p>
              <p style="color: #999; font-size: 12px;">
                Si el botón no funciona, copia y pega este enlace en tu navegador:<br/>
                <a href="{link}" style="color: #1E3A5F;">{link}</a>
              </p>
            </div>
            """;

        var plain = $"Recupera tu contraseña en Aparkio accediendo a: {link} (válido 1 hora).";

        return new EmailMessage(
            To: [emailDestino],
            Subject: "Recupera tu contraseña — Aparkio",
            HtmlBody: html,
            PlainTextBody: plain);
    }
}
