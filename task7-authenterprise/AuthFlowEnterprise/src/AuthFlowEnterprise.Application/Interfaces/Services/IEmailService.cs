namespace AuthFlowEnterprise.Application.Interfaces.Services;

public interface IEmailService
{
    Task SendUserCredentialsEmailAsync(
        string toEmail,
        string userName,
        string tempPassword,
        string loginLink);
}