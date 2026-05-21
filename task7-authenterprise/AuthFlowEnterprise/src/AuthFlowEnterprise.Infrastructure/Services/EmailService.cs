using AuthFlowEnterprise.Application.Interfaces.Services;
using AuthFlowEnterprise.Infrastructure.Configurations;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;

namespace AuthFlowEnterprise.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;

    public EmailService(
        IOptions<EmailSettings> settings)
    {
        _settings = settings.Value;
    }

    public async Task SendUserCredentialsEmailAsync(
        string toEmail,
        string userName,
        string tempPassword,
        string loginLink)
    {
        var email = new MimeMessage();

        email.From.Add(
            MailboxAddress.Parse(_settings.Email));

        email.To.Add(
            MailboxAddress.Parse(toEmail));

        email.Subject = "Welcome to AuthFlow Enterprise";

        email.Body = new TextPart("html")
        {
            Text = $@"
                <h2>Hello {userName}</h2>

                <p>Your account has been created.</p>

                <p>
                    Temporary Password:
                    <b>{tempPassword}</b>
                </p>

                <a href='{loginLink}'>
                    Click Here To Login
                </a>
            "
        };

        using var smtp = new SmtpClient();

        await smtp.ConnectAsync(
            _settings.Host,
            _settings.Port,
            MailKit.Security.SecureSocketOptions.StartTls);

        await smtp.AuthenticateAsync(
            _settings.Email,
            _settings.Password);

        await smtp.SendAsync(email);

        await smtp.DisconnectAsync(true);
    }
}