using System.ComponentModel.DataAnnotations;

namespace AdvocatePortfolio.Models;

public class ContactFormModel
{
    [Required(ErrorMessage = "Please enter your full name.")]
    [StringLength(100)]
    [Display(Name = "Full Name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your email.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your phone number.")]
    [Phone(ErrorMessage = "Please enter a valid phone number.")]
    [Display(Name = "Phone")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select a practice area.")]
    [Display(Name = "Practice Area")]
    public string PracticeArea { get; set; } = string.Empty;

    [Display(Name = "Preferred Counsel")]
    public string? PreferredCounsel { get; set; }

    [Required(ErrorMessage = "Please tell us briefly about your matter.")]
    [StringLength(2000, MinimumLength = 20, ErrorMessage = "Message should be at least 20 characters.")]
    [Display(Name = "Message")]
    public string Message { get; set; } = string.Empty;

    [Display(Name = "Preferred Consultation")]
    public string? PreferredSlot { get; set; }
}
