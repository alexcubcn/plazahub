using ParkingHub.Application.Contracts;

namespace ParkingHub.Infrastructure.Email;

public static class InvitationEmailBuilder
{
    public static EmailMessage Build(
        string emailDestino,
        string rolDestino,
        string invitadoPorName,
        DateTime expiraEn,
        string frontendBaseUrl,
        Guid token)
    {
        var link = $"{frontendBaseUrl}/auth/invite/{token}";
        var expiry = expiraEn.ToString("dd/MM/yyyy HH:mm");

        var html = $"""
            <div style="font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;">
              <h2 style="color: #1E3A5F;">Te han invitado a ParkingHub</h2>
              <p><strong>{invitadoPorName}</strong> te ha invitado a unirte como <strong>{rolDestino}</strong>.</p>
              <p>Haz clic en el enlace de abajo para completar tu registro. El enlace caduca el <strong>{expiry}</strong>.</p>
              <p style="text-align: center; margin: 32px 0;">
                <a href="{link}"
                   style="background-color: #1E3A5F; color: white; padding: 14px 28px;
                          text-decoration: none; border-radius: 4px; font-size: 16px;">
                  Activar mi cuenta
                </a>
              </p>
              <p style="color: #666; font-size: 13px;">
                Si no esperabas esta invitación, puedes ignorar este mensaje de forma segura.
              </p>
            </div>
            """;

        var plain = $"Te han invitado a ParkingHub como {rolDestino}. "
                  + $"Accede a: {link} (caduca el {expiry}).";

        return new EmailMessage(
            To: [emailDestino],
            Subject: "Te han invitado a ParkingHub",
            HtmlBody: html,
            PlainTextBody: plain);
    }
}
