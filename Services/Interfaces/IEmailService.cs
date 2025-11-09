namespace Reback.Services.Interfaces;

public interface IEmailService
{
    Task<Result> SendEmail(EmailInput input);
}