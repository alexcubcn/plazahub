using ParkingHub.Application.Contracts;

namespace ParkingHub.Infrastructure.Email;

public static class ContactoInteresEmailBuilder
{
    public static EmailMessage Build(
        string emailPropietario,
        string nombrePlaza,
        string nombreInteresado,
        string emailInteresado,
        string telefonoInteresado,
        string? mensaje)
    {
        var mensajeSection = string.IsNullOrWhiteSpace(mensaje)
            ? string.Empty
            : $"""
              <p><strong>Mensaje:</strong></p>
              <blockquote style="border-left: 3px solid #1E3A5F; margin: 8px 0; padding: 8px 16px; color: #444;">
                {System.Net.WebUtility.HtmlEncode(mensaje)}
              </blockquote>
              """;

        var mensajePlain = string.IsNullOrWhiteSpace(mensaje)
            ? string.Empty
            : $"\nMensaje: {mensaje}";

        var html = $"""
            <div style="font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;">
              <h2 style="color: #1E3A5F;">Nuevo interesado en tu plaza {System.Net.WebUtility.HtmlEncode(nombrePlaza)}</h2>
              <p>Una persona ha expresado interés en comprar tu plaza. Sus datos de contacto son:</p>
              <table style="border-collapse: collapse; width: 100%; margin: 16px 0;">
                <tr>
                  <td style="padding: 8px; font-weight: bold; width: 120px;">Nombre</td>
                  <td style="padding: 8px;">{System.Net.WebUtility.HtmlEncode(nombreInteresado)}</td>
                </tr>
                <tr style="background-color: #f5f5f5;">
                  <td style="padding: 8px; font-weight: bold;">Email</td>
                  <td style="padding: 8px;"><a href="mailto:{emailInteresado}">{emailInteresado}</a></td>
                </tr>
                <tr>
                  <td style="padding: 8px; font-weight: bold;">Teléfono</td>
                  <td style="padding: 8px;">{System.Net.WebUtility.HtmlEncode(telefonoInteresado)}</td>
                </tr>
              </table>
              {mensajeSection}
              <p style="color: #666; font-size: 13px; margin-top: 24px;">
                Puedes contactar directamente con el interesado para iniciar la negociación.
                La transacción se realiza fuera de ParkingHub.
              </p>
            </div>
            """;

        var plain = $"Nuevo interesado en tu plaza {nombrePlaza}.\n"
                  + $"Nombre: {nombreInteresado}\n"
                  + $"Email: {emailInteresado}\n"
                  + $"Teléfono: {telefonoInteresado}"
                  + mensajePlain;

        return new EmailMessage(
            To: [emailPropietario],
            Subject: $"Nuevo interesado en tu plaza {nombrePlaza}",
            HtmlBody: html,
            PlainTextBody: plain,
            ReplyTo: emailInteresado);
    }
}
