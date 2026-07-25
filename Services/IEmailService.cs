using AdvocatePortfolio.Models;

namespace AdvocatePortfolio.Services;

public interface IEmailService
{
    Task SendConsultationRequestAsync(ContactFormModel contact, CancellationToken cancellationToken = default);
}
