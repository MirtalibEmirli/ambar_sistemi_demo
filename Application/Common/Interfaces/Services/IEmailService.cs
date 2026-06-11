namespace Application.Common.Interfaces.Services;

/// <summary>
/// Sends transactional email (e.g. verification links). Implemented in Infrastructure.
/// </summary>
public interface IEmailService
{
    Task SendAsync(string to, string subject, string htmlBody, CancellationToken cancellationToken = default);
}
