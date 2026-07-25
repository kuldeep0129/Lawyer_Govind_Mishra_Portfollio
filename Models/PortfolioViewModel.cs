namespace AdvocatePortfolio.Models;

public class PortfolioViewModel
{
    public FirmProfile Firm { get; set; } = new();
    public List<PartnerProfile> Partners { get; set; } = [];
    public List<StatItem> Stats { get; set; } = [];
    public List<PracticeArea> PracticeAreas { get; set; } = [];
    public List<TimelineItem> Experience { get; set; } = [];
    public List<CaseHighlight> Cases { get; set; } = [];
    public List<CredentialItem> Credentials { get; set; } = [];
    public List<Testimonial> Testimonials { get; set; } = [];
    public List<FaqItem> Faqs { get; set; } = [];
    public ContactFormModel Contact { get; set; } = new();
    public string? SuccessMessage { get; set; }

    // Backward-friendly alias used in older views if any
    public FirmProfile Profile => Firm;
}

public class FirmProfile
{
    public string BrandName { get; set; } = string.Empty;
    public string ShortName { get; set; } = string.Empty;
    public string Mark { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Headline { get; set; } = string.Empty;
    public string Tagline { get; set; } = string.Empty;
    public string AboutLead { get; set; } = string.Empty;
    public string AboutBody { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string BarCouncil { get; set; } = string.Empty;
    public string OfficeHours { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}

public class PartnerProfile
{
    public string Initials { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Focus { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public string Enrolment { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public List<string> Strengths { get; set; } = [];
}

public class StatItem
{
    public int Value { get; set; }
    public string Suffix { get; set; } = "+";
    public string Label { get; set; } = string.Empty;
}

public class PracticeArea
{
    public string Icon { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class TimelineItem
{
    public string Year { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Organization { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
}

public class CaseHighlight
{
    public string Category { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Outcome { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Counsel { get; set; } = string.Empty;
}

public class CredentialItem
{
    public string Kind { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
    public string Partner { get; set; } = string.Empty;
}

public class Testimonial
{
    public string Quote { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string Matter { get; set; } = string.Empty;
}

public class FaqItem
{
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
}
