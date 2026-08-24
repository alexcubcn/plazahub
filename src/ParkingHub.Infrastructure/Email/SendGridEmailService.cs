using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ParkingHub.Application.Contracts;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace ParkingHub.Infrastructure.Email;

public class SendGridEmailService(
    IConfiguration configuration,
    ILogger<SendGridEmailService> logger) : IEmailService
{
    private readonly string _apiKey = configuration["Email:SendGridApiKey"]
        ?? throw new InvalidOperationException("Email:SendGridApiKey no está configurado.");
    private readonly string _fromAddress = configuration["Email:FromAddress"] ?? "noreply@parkinghub.com";
    private readonly string _fromName = configuration["Email:FromName"] ?? "ParkingHub";

    public async Task SendAsync(EmailMessage message, CancellationToken ct = default)
    {
        var client = new SendGridClient(_apiKey);
        var from = new EmailAddress(_fromAddress, _fromName);

        var msg = MailHelper.CreateSingleEmailToMultipleRecipients(
            from,
            message.To.Select(to => new EmailAddress(to)).ToList(),
            message.Subject,
            message.PlainTextBody,
            message.HtmlBody);

        if (message.ReplyTo is not null)
            msg.ReplyTo = new EmailAddress(message.ReplyTo);

        var response = await client.SendEmailAsync(msg, ct);

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Body.ReadAsStringAsync(ct);
            throw new EmailDeliveryException(
                $"SendGrid devolvió {(int)response.StatusCode}: {body}");
        }

        logger.LogInformation("Email enviado a {Recipients} — Asunto: {Subject}",
            string.Join(", ", message.To), message.Subject);
    }

    public async Task SendBulkAsync(IEnumerable<EmailMessage> messages, CancellationToken ct = default)
    {
        foreach (var message in messages)
        {
            try
            {
                await SendAsync(message, ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error enviando email a {Recipients} — se continúa con el siguiente",
                    string.Join(", ", message.To));
            }

            await Task.Delay(100, ct);
        }
    }
}

public class EmailDeliveryException(string message) : Exception(message);
