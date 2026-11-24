using Microsoft.Extensions.Logging;
using ParkingHub.Application.Contracts;

namespace ParkingHub.Infrastructure.Email;

public class NullEmailService(ILogger<NullEmailService> logger) : IEmailService
{
    public Task SendAsync(EmailMessage message, CancellationToken ct = default)
    {
        logger.LogInformation(
            "[NullEmailService] Email no enviado — Asunto: {Subject} | Para: {Recipients}\n{Body}",
            message.Subject,
            string.Join(", ", message.To),
            message.PlainTextBody);

        return Task.CompletedTask;
    }

    public async Task SendBulkAsync(IEnumerable<EmailMessage> messages, CancellationToken ct = default)
    {
        foreach (var message in messages)
        {
            await SendAsync(message, ct);
            await Task.Delay(100, ct);
        }
    }
}
