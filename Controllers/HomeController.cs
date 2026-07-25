using System.Diagnostics;
using AdvocatePortfolio.Data;
using AdvocatePortfolio.Models;
using AdvocatePortfolio.Services;
using Microsoft.AspNetCore.Mvc;

namespace AdvocatePortfolio.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IEmailService _emailService;

    public HomeController(ILogger<HomeController> logger, IEmailService emailService)
    {
        _logger = logger;
        _emailService = emailService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(PortfolioData.Create());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(
        [Bind(Prefix = "Contact")] ContactFormModel contact,
        CancellationToken cancellationToken)
    {
        var model = PortfolioData.Create();
        model.Contact = contact;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _emailService.SendConsultationRequestAsync(contact, cancellationToken);

            _logger.LogInformation(
                "Consultation email sent for {Name} ({Email}) — {Area} / counsel {Counsel}",
                contact.Name,
                contact.Email,
                contact.PracticeArea,
                contact.PreferredCounsel ?? "Any");

            ModelState.Clear();
            model.Contact = new ContactFormModel();
            model.SuccessMessage = "Thank you. Your consultation request has been received. Chambers will contact you shortly.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send consultation email for {Email}", contact.Email);
            ModelState.AddModelError(string.Empty, "We could not send your request right now. Please try again or call chambers directly.");
            model.SuccessMessage = null;
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ContactAjax(
        [Bind(Prefix = "Contact")] ContactFormModel contact,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    k => k.Key,
                    v => v.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

            return BadRequest(new { success = false, errors });
        }

        try
        {
            await _emailService.SendConsultationRequestAsync(contact, cancellationToken);

            _logger.LogInformation(
                "AJAX consultation email sent for {Name} ({Email}) — {Area} / counsel {Counsel}",
                contact.Name,
                contact.Email,
                contact.PracticeArea,
                contact.PreferredCounsel ?? "Any");

            return Json(new
            {
                success = true,
                message = "Thank you. Your consultation request has been received. Chambers will contact you shortly."
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "AJAX consultation email failed for {Email}", contact.Email);
            var smtpDetail = ex.InnerException?.Message ?? ex.Message;
            var isAuthFailure = smtpDetail.Contains("5.7.8", StringComparison.OrdinalIgnoreCase)
                || smtpDetail.Contains("BadCredentials", StringComparison.OrdinalIgnoreCase)
                || smtpDetail.Contains("Username and Password not accepted", StringComparison.OrdinalIgnoreCase);

            return StatusCode(500, new
            {
                success = false,
                message = isAuthFailure
                    ? "Email could not be sent: Gmail rejected the SMTP App Password. Generate a new App Password for info.nexvara@gmail.com and update Smtp:Password in appsettings.json."
                    : "We could not send your request right now. Please try again or call chambers directly.",
                detail = smtpDetail
            });
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
