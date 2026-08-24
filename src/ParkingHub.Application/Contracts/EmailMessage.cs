namespace ParkingHub.Application.Contracts;

public record EmailMessage(
    IReadOnlyList<string> To,
    string Subject,
    string HtmlBody,
    string? PlainTextBody = null,
    string? ReplyTo = null);
