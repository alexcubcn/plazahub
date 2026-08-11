# Spec: email-infrastructure

## Purpose

Email infrastructure for PlazaHub — IEmailService abstraction, SendGrid implementation, NullEmailService for development/testing, and bulk send behavior.

---

## Requirements

### Requirement: IEmailService abstraction over SendGrid
The system SHALL define an `IEmailService` interface in `PlazaHub.Application` with methods `SendAsync(EmailMessage, CancellationToken)` and `SendBulkAsync(IEnumerable<EmailMessage>, CancellationToken)`. `EmailMessage` SHALL contain: `To` (list of addresses), `Subject`, `HtmlBody`, `PlainTextBody` (optional), and `ReplyTo` (optional). The concrete `SendGridEmailService` implementation SHALL live in `PlazaHub.Infrastructure`.

#### Scenario: Single email sent successfully
- **WHEN** `IEmailService.SendAsync()` is called with a valid `EmailMessage`
- **THEN** the email SHALL be dispatched via the SendGrid API and the method SHALL complete without error.

#### Scenario: SendGrid API returns error
- **WHEN** the SendGrid API returns a non-success response
- **THEN** `SendAsync` SHALL throw an `EmailDeliveryException` with the SendGrid error detail, which the global middleware SHALL catch and log.

### Requirement: SendGrid configured via environment variable
The SendGrid API key SHALL be read from `Email:SendGridApiKey` configuration, injectable via environment variable `Email__SendGridApiKey`. The sender address SHALL be read from `Email:FromAddress` (default: `noreply@plazahub.com`) and sender name from `Email:FromName` (default: `PlazaHub`).

#### Scenario: Application starts with SendGrid API key configured
- **WHEN** `Email:SendGridApiKey` is set in configuration
- **THEN** `SendGridEmailService` SHALL be registered in the DI container and ready to send emails.

#### Scenario: Application starts without SendGrid API key
- **WHEN** `Email:SendGridApiKey` is missing or empty
- **THEN** the application SHALL log a warning and register `NullEmailService` instead, which logs sent emails to the console without dispatching them.

### Requirement: NullEmailService for development and testing
A `NullEmailService` implementation SHALL be registered when `Email:SendGridApiKey` is absent or when the environment is Development. It SHALL log each email attempt to the structured logger at Information level with subject and recipients, without making any external HTTP call.

#### Scenario: Email sent in development environment
- **WHEN** `IEmailService.SendAsync()` is called in Development mode
- **THEN** no HTTP request SHALL be made to SendGrid, and the email details SHALL appear in the application logs.

### Requirement: SendBulkAsync sends emails sequentially with delay
`SendBulkAsync` SHALL send each email in the list sequentially with a 100ms delay between sends to avoid hitting SendGrid rate limits. It SHALL not throw if individual sends fail — failures SHALL be logged and skipped.

#### Scenario: Bulk send with 10 emails
- **WHEN** `SendBulkAsync` is called with a list of 10 emails
- **THEN** all 10 SHALL be attempted in order with at least 100ms between each, and the method SHALL complete even if some individual sends fail.
