namespace AdvocatePortfolio.Models;

public class SmtpSettings
{
    public const string SectionName = "Smtp";

    public string Host { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = string.Empty;
    public string ToEmail { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Gmail App Password — replace DUMMY_APP_PASSWORD_REPLACE_ME with your real 16-char app password.
    /// </summary>
    public string Password { get; set; } = string.Empty;
}
