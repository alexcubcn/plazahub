using ParkingHub.Application.Contracts;

namespace ParkingHub.Infrastructure.Email;

public static class SolicitudAlquilerEmailBuilder
{
    public static EmailMessage BuildNotificacionPropietario(
        string destinatario,
        string nombreSolicitante,
        string email,
        string telefono,
        string? mensaje,
        string numeroPlaza)
    {
        var mensajeSection = string.IsNullOrWhiteSpace(mensaje)
            ? string.Empty
            : $"""
              <p><strong>Mensaje del solicitante:</strong></p>
              <blockquote style="border-left: 3px solid #1E3A5F; margin: 8px 0; padding: 8px 16px; color: #444;">
                {System.Net.WebUtility.HtmlEncode(mensaje)}
              </blockquote>
              """;

        var html = $"""
            <div style="font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;">
              <h2 style="color: #1E3A5F;">Nueva solicitud de alquiler — Plaza {System.Net.WebUtility.HtmlEncode(numeroPlaza)}</h2>
              <p>Una persona ha solicitado alquilar tu plaza. Sus datos de contacto son:</p>
              <table style="border-collapse: collapse; width: 100%; margin: 16px 0;">
                <tr>
                  <td style="padding: 8px; font-weight: bold; width: 120px;">Nombre</td>
                  <td style="padding: 8px;">{System.Net.WebUtility.HtmlEncode(nombreSolicitante)}</td>
                </tr>
                <tr style="background-color: #f5f5f5;">
                  <td style="padding: 8px; font-weight: bold;">Email</td>
                  <td style="padding: 8px;"><a href="mailto:{email}">{email}</a></td>
                </tr>
                <tr>
                  <td style="padding: 8px; font-weight: bold;">Teléfono</td>
                  <td style="padding: 8px;">{System.Net.WebUtility.HtmlEncode(telefono)}</td>
                </tr>
              </table>
              {mensajeSection}
              <p style="color: #666; font-size: 13px; margin-top: 24px;">
                Accede a tu panel de gestión para aprobar o rechazar esta solicitud.
              </p>
            </div>
            """;

        var plain = $"Nueva solicitud de alquiler — Plaza {numeroPlaza}\n"
                  + $"Nombre: {nombreSolicitante}\n"
                  + $"Email: {email}\n"
                  + $"Teléfono: {telefono}"
                  + (string.IsNullOrWhiteSpace(mensaje) ? string.Empty : $"\nMensaje: {mensaje}");

        return new EmailMessage(
            To: [destinatario],
            Subject: $"Nueva solicitud de alquiler — Plaza {numeroPlaza}",
            HtmlBody: html,
            PlainTextBody: plain,
            ReplyTo: email);
    }

    public static EmailMessage BuildConfirmacionSolicitante(
        string destinatarioEmail,
        string nombreSolicitante,
        string numeroPlaza,
        bool conInvitacion,
        string? enlaceInvitacion = null)
    {
        var accionSection = conInvitacion && !string.IsNullOrWhiteSpace(enlaceInvitacion)
            ? $"""
              <p>Para completar tu registro en la plataforma y acceder a tu área de inquilino, haz clic en el siguiente enlace:</p>
              <p style="margin: 24px 0;">
                <a href="{enlaceInvitacion}"
                   style="background-color: #1E3A5F; color: white; padding: 12px 24px; text-decoration: none; border-radius: 4px; display: inline-block;">
                  Activar mi cuenta
                </a>
              </p>
              <p style="color: #666; font-size: 13px;">Este enlace caduca en 72 horas.</p>
              """
            : "<p>Ya puedes acceder a la plataforma con tu cuenta existente para consultar los detalles.</p>";

        var html = $"""
            <div style="font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;">
              <h2 style="color: #1E3A5F;">Tu solicitud ha sido aprobada — Plaza {System.Net.WebUtility.HtmlEncode(numeroPlaza)}</h2>
              <p>Hola {System.Net.WebUtility.HtmlEncode(nombreSolicitante)},</p>
              <p>Tu solicitud de alquiler para la plaza <strong>{System.Net.WebUtility.HtmlEncode(numeroPlaza)}</strong> ha sido aprobada.</p>
              {accionSection}
            </div>
            """;

        var plain = $"Tu solicitud ha sido aprobada — Plaza {numeroPlaza}\n"
                  + $"Hola {nombreSolicitante}, tu solicitud para la plaza {numeroPlaza} ha sido aprobada.\n"
                  + (conInvitacion && !string.IsNullOrWhiteSpace(enlaceInvitacion)
                      ? $"Activa tu cuenta aquí: {enlaceInvitacion}"
                      : "Accede a la plataforma con tu cuenta existente.");

        return new EmailMessage(
            To: [destinatarioEmail],
            Subject: $"Tu solicitud ha sido aprobada — ParkingHub",
            HtmlBody: html,
            PlainTextBody: plain);
    }

    public static EmailMessage BuildRechazoSolicitante(
        string destinatarioEmail,
        string nombreSolicitante,
        string numeroPlaza)
    {
        var html = $"""
            <div style="font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;">
              <h2 style="color: #1E3A5F;">Actualización de tu solicitud de alquiler — ParkingHub</h2>
              <p>Hola {System.Net.WebUtility.HtmlEncode(nombreSolicitante)},</p>
              <p>Lamentamos informarte que tu solicitud de alquiler para la plaza <strong>{System.Net.WebUtility.HtmlEncode(numeroPlaza)}</strong> no ha podido ser aceptada en este momento.</p>
              <p>Si tienes alguna pregunta, puedes ponerte en contacto con el propietario directamente o visitar nuestro catálogo para encontrar otras plazas disponibles.</p>
              <p style="color: #666; font-size: 13px; margin-top: 24px;">Gracias por tu interés en ParkingHub.</p>
            </div>
            """;

        var plain = $"Actualización de tu solicitud de alquiler — ParkingHub\n"
                  + $"Hola {nombreSolicitante}, tu solicitud para la plaza {numeroPlaza} no ha podido ser aceptada.\n"
                  + "Gracias por tu interés en ParkingHub.";

        return new EmailMessage(
            To: [destinatarioEmail],
            Subject: "Actualización de tu solicitud de alquiler — ParkingHub",
            HtmlBody: html,
            PlainTextBody: plain);
    }
}
