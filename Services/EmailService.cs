using System.Net;
using System.Text;
using AdvocatePortfolio.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace AdvocatePortfolio.Services;

public class EmailService : IEmailService
{
    private readonly SmtpSettings _smtp;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<SmtpSettings> smtp, ILogger<EmailService> logger)
    {
        _smtp = smtp.Value;
        _logger = logger;
    }

    public async Task SendConsultationRequestAsync(ContactFormModel contact, CancellationToken cancellationToken = default)
    {
        ValidateSettings();

        var subject = $"[Consultation] {Sanitize(contact.Name)} - {Sanitize(contact.PracticeArea)}";
        var htmlBody = BuildHtmlBody(contact);
        var textBody = BuildTextBody(contact);

        if (IsDummyPassword())
        {
            _logger.LogWarning(
                "SMTP password is a DUMMY placeholder. Dry-run only — email NOT sent to {To}.",
                _smtp.ToEmail);
            _logger.LogInformation(
                "Consultation dry-run for {Name} <{Email}> | {Area}",
                contact.Name,
                contact.Email,
                contact.PracticeArea);
            return;
        }

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_smtp.FromName, _smtp.FromEmail.Trim()));
        message.To.Add(MailboxAddress.Parse(_smtp.ToEmail.Trim()));
        message.ReplyTo.Add(new MailboxAddress(Sanitize(contact.Name), contact.Email.Trim()));
        message.Subject = subject;

        var builder = new BodyBuilder
        {
            TextBody = textBody,
            HtmlBody = htmlBody
        };
        message.Body = builder.ToMessageBody();

        var username = string.IsNullOrWhiteSpace(_smtp.Username) ? _smtp.FromEmail : _smtp.Username;
        var password = NormalizePassword(_smtp.Password);

        using var client = new SmtpClient();
        try
        {
            _logger.LogInformation(
                "Connecting SMTP {Host}:{Port} as {User} -> {To}",
                _smtp.Host,
                _smtp.Port,
                username,
                _smtp.ToEmail);

            await client.ConnectAsync(
                _smtp.Host,
                _smtp.Port,
                _smtp.EnableSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto,
                cancellationToken);

            await client.AuthenticateAsync(username.Trim(), password, cancellationToken);
            await client.SendAsync(message, cancellationToken);

            _logger.LogInformation(
                "Consultation email sent for {Name} ({Email}) to {To}",
                contact.Name,
                contact.Email,
                _smtp.ToEmail);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SMTP send failed: {Message}", ex.Message);
            throw new InvalidOperationException(
                "Unable to send consultation email via SMTP. Please verify Gmail App Password and SMTP settings.",
                ex);
        }
        finally
        {
            if (client.IsConnected)
            {
                await client.DisconnectAsync(true, cancellationToken);
            }
        }
    }

    private void ValidateSettings()
    {
        if (string.IsNullOrWhiteSpace(_smtp.Host) ||
            string.IsNullOrWhiteSpace(_smtp.FromEmail) ||
            string.IsNullOrWhiteSpace(_smtp.ToEmail))
        {
            throw new InvalidOperationException("SMTP Host/FromEmail/ToEmail is missing in appsettings.json.");
        }
    }

    private bool IsDummyPassword() =>
        string.IsNullOrWhiteSpace(_smtp.Password) ||
        _smtp.Password.Contains("DUMMY", StringComparison.OrdinalIgnoreCase) ||
        _smtp.Password.Contains("REPLACE", StringComparison.OrdinalIgnoreCase);

    private static string NormalizePassword(string password) =>
        password.Replace(" ", string.Empty).Trim();

    private static string Sanitize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim();

    private static string BuildTextBody(ContactFormModel contact)
    {
        var sb = new StringBuilder();
        sb.AppendLine("GOVIND & NIKITA ADVOCATES");
        sb.AppendLine("New Consultation Request");
        sb.AppendLine(new string('-', 42));
        sb.AppendLine($"Received: {DateTime.Now:dd MMM yyyy, hh:mm tt}");
        sb.AppendLine();
        sb.AppendLine($"Full Name        : {contact.Name}");
        sb.AppendLine($"Email            : {contact.Email}");
        sb.AppendLine($"Phone            : {contact.Phone}");
        sb.AppendLine($"Practice Area    : {contact.PracticeArea}");
        sb.AppendLine($"Preferred Counsel: {NullSafe(contact.PreferredCounsel, "Any partner / firm")}");
        sb.AppendLine($"Preferred Slot   : {NullSafe(contact.PreferredSlot, "Any time")}");
        sb.AppendLine();
        sb.AppendLine("Client Message");
        sb.AppendLine(new string('-', 42));
        sb.AppendLine(contact.Message);
        sb.AppendLine();
        sb.AppendLine(new string('-', 42));
        sb.AppendLine("This email was generated from the firm website contact form.");
        return sb.ToString();
    }

    private string BuildHtmlBody(ContactFormModel contact)
    {
        string E(string? value) => WebUtility.HtmlEncode(value ?? string.Empty);

        var received = DateTime.Now.ToString("dd MMM yyyy, hh:mm tt");
        var counsel = NullSafe(contact.PreferredCounsel, "Any partner / firm");
        var slot = NullSafe(contact.PreferredSlot, "Any time");
        var messageHtml = E(contact.Message).Replace("\r\n", "<br/>").Replace("\n", "<br/>");
        var fromEmail = E(_smtp.FromEmail);
        var toEmail = E(_smtp.ToEmail);

        return $"""
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8" />
              <meta name="viewport" content="width=device-width, initial-scale=1" />
              <title>Consultation Request</title>
            </head>
            <body style="margin:0;padding:0;background:#eef2f5;font-family:'Segoe UI',Arial,sans-serif;color:#152238;">
              <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="background:#eef2f5;padding:28px 12px;">
                <tr>
                  <td align="center">
                    <table role="presentation" width="640" cellpadding="0" cellspacing="0" style="max-width:640px;width:100%;background:#ffffff;border-radius:14px;overflow:hidden;border:1px solid #d8dee6;">
                      <tr>
                        <td style="background:#1f4d58;padding:28px 28px 24px;color:#ffffff;">
                          <div style="font-size:12px;letter-spacing:0.14em;text-transform:uppercase;opacity:0.85;font-weight:600;">Govind &amp; Nikita Advocates</div>
                          <div style="font-size:24px;font-weight:700;margin-top:8px;line-height:1.25;">New Consultation Request</div>
                          <div style="font-size:13px;margin-top:10px;opacity:0.9;">Received · {E(received)}</div>
                        </td>
                      </tr>
                      <tr>
                        <td style="padding:28px;">
                          <p style="margin:0 0 18px;font-size:15px;line-height:1.6;color:#3d4a5c;">
                            A prospective client submitted a consultation request through the firm website. Details are below.
                          </p>
                          <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="border-collapse:collapse;border:1px solid #e4e8ee;">
                            <tr>
                              <td style="padding:12px 14px;background:#f7fafb;width:38%;font-size:12px;letter-spacing:0.08em;text-transform:uppercase;color:#6b7687;font-weight:700;border-bottom:1px solid #e4e8ee;">Full Name</td>
                              <td style="padding:12px 14px;font-size:15px;font-weight:600;border-bottom:1px solid #e4e8ee;">{E(contact.Name)}</td>
                            </tr>
                            <tr>
                              <td style="padding:12px 14px;background:#f7fafb;font-size:12px;letter-spacing:0.08em;text-transform:uppercase;color:#6b7687;font-weight:700;border-bottom:1px solid #e4e8ee;">Email</td>
                              <td style="padding:12px 14px;font-size:15px;border-bottom:1px solid #e4e8ee;"><a href="mailto:{E(contact.Email)}" style="color:#1f4d58;text-decoration:none;font-weight:600;">{E(contact.Email)}</a></td>
                            </tr>
                            <tr>
                              <td style="padding:12px 14px;background:#f7fafb;font-size:12px;letter-spacing:0.08em;text-transform:uppercase;color:#6b7687;font-weight:700;border-bottom:1px solid #e4e8ee;">Phone</td>
                              <td style="padding:12px 14px;font-size:15px;border-bottom:1px solid #e4e8ee;"><a href="tel:{E(contact.Phone)}" style="color:#1f4d58;text-decoration:none;font-weight:600;">{E(contact.Phone)}</a></td>
                            </tr>
                            <tr>
                              <td style="padding:12px 14px;background:#f7fafb;font-size:12px;letter-spacing:0.08em;text-transform:uppercase;color:#6b7687;font-weight:700;border-bottom:1px solid #e4e8ee;">Practice Area</td>
                              <td style="padding:12px 14px;font-size:15px;font-weight:600;border-bottom:1px solid #e4e8ee;">{E(contact.PracticeArea)}</td>
                            </tr>
                            <tr>
                              <td style="padding:12px 14px;background:#f7fafb;font-size:12px;letter-spacing:0.08em;text-transform:uppercase;color:#6b7687;font-weight:700;border-bottom:1px solid #e4e8ee;">Preferred Counsel</td>
                              <td style="padding:12px 14px;font-size:15px;border-bottom:1px solid #e4e8ee;">{E(counsel)}</td>
                            </tr>
                            <tr>
                              <td style="padding:12px 14px;background:#f7fafb;font-size:12px;letter-spacing:0.08em;text-transform:uppercase;color:#6b7687;font-weight:700;">Preferred Slot</td>
                              <td style="padding:12px 14px;font-size:15px;">{E(slot)}</td>
                            </tr>
                          </table>
                          <div style="margin-top:22px;">
                            <div style="font-size:12px;letter-spacing:0.1em;text-transform:uppercase;color:#6b7687;font-weight:700;margin-bottom:8px;">Client Message</div>
                            <div style="padding:16px 18px;background:#f7fafb;border:1px solid #e4e8ee;border-left:4px solid #2c6674;border-radius:8px;font-size:15px;line-height:1.7;color:#152238;">
                              {messageHtml}
                            </div>
                          </div>
                          <p style="margin:22px 0 0;font-size:13px;color:#6b7687;line-height:1.55;">
                            You can reply directly to this email to respond to the client ({E(contact.Email)}).
                          </p>
                        </td>
                      </tr>
                      <tr>
                        <td style="padding:16px 28px 22px;background:#f3f6f8;border-top:1px solid #e4e8ee;font-size:12px;color:#6b7687;line-height:1.5;">
                          This notification was sent automatically from the Govind &amp; Nikita Advocates website contact form.<br/>
                          Sender mailbox: {fromEmail} · Destination: {toEmail}
                        </td>
                      </tr>
                    </table>
                  </td>
                </tr>
              </table>
            </body>
            </html>
            """;
    }

    private static string NullSafe(string? value, string fallback) =>
        string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
}
