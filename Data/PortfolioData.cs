using AdvocatePortfolio.Models;

namespace AdvocatePortfolio.Data;

public static class PortfolioData
{
    public static PortfolioViewModel Create() => new()
    {
        Firm = new FirmProfile
        {
            BrandName = "Govind & Nikita Advocates",
            ShortName = "Govind & Nikita",
            Mark = "GN",
            Title = "Advocates & Partners",
            Headline = "Trusted legal counsel. Strategic representation. Proven results.",
            Tagline = "An experienced litigation and advisory law firm delivering strategic legal solutions with integrity, precision, and commitment.",
            AboutLead = "Our team combines litigation experience, strategic thinking, and client-focused advocacy to provide practical legal solutions across diverse practice areas.",
            AboutBody = "Govind & Nikita Advocates is a distinguished Delhi-based law firm built on partnership, shared expertise, and strategic legal representation. Every matter receives direct partner attention — ensuring clear communication, meticulous preparation, and effective advocacy from consultation to final resolution.",
            Location = "New Delhi, India",
            Email = "mhlegalcontact@gmail.com",
            Phone = "+91 99580 26303",
            BarCouncil = "Bar Council of Delhi · Multi-partner chambers",
            OfficeHours = "24/7 Consultation & Emergency Legal Support",
            Address = "A-53, Gulab Bagh, Main Najafgarh Road, Near Pillar No. 750, Uttam Nagar, New Delhi – 110059"
        },

        Partners =
        [
            new PartnerProfile
            {
                Initials = "AS",
                Name = "Adv. Akansh Sharma",
                Role = "Partner",
                Focus = "Criminal Law · Property Disputes · Family Law",
                Bio = "Specialises in criminal litigation, bail matters, constitutional remedies, and property disputes. Known for strategic courtroom advocacy and client-focused representation.",
                Enrolment = "Bar Council of Delhi",
                Email = "mhlegalcontact@gmail.com",
                Strengths = ["Criminal Litigation", "Bail & Anticipatory Bail", "Property Disputes", "Family Law"]
            },
            new PartnerProfile
            {
                Initials = "SR",
                Name = "Adv. Seema Rani",
                Role = "Partner",
                Focus = "Commercial Litigation · Property Law · Family Law · Corporate Advisory",
                Bio = "Provides legal counsel in commercial disputes, corporate advisory, property litigation, and family law with a practical, solution-oriented approach.",
                Enrolment = "Bar Council of Delhi",
                Email = "mhlegalcontact@gmail.com",
                Strengths = ["Commercial Litigation", "Property & Title", "Family Matters", "Corporate Advisory"]
            },
            new PartnerProfile
            {
                Initials = "RS",
                Name = "Adv. Rajat Sikri",
                Role = "Partner",
                Focus = "NDPS Litigation · Property · Family · Corporate Matters",
                Bio = "Strategic counsel for NDPS matters, property litigation, corporate disputes, and discreet family matters — with emphasis on settlement leverage and durable orders.",
                Enrolment = "Bar Council of Delhi",
                Email = "mhlegalcontact@gmail.com",
                Strengths = ["NDPS Litigation", "Property & Title", "Family Matters", "Corporate Matters"]
            }
        ],

        Stats =
        [
            new() { Value = 5, Suffix = "", Label = "Experienced Advocates" },
            new() { Value = 20, Suffix = "+", Label = "Years of Combined Experience" },
            new() { Value = 300, Suffix = "+", Label = "Cases Successfully Handled" },
            new() { Value = 24, Suffix = "/7", Label = "Legal Consultation Available" }
        ],

        PracticeAreas =
        [
            new()
            {
                Icon = "scale",
                Title = "Criminal Law",
                Description = "Bail, anticipatory bail, trial advocacy, criminal appeals, FIR quashing, and legal representation in criminal proceedings."
            },
            new()
            {
                Icon = "home",
                Title = "Property Law",
                Description = "Property disputes, title verification, partition suits, sale deeds, possession matters, and real estate documentation."
            },
            new()
            {
                Icon = "users",
                Title = "Family Law",
                Description = "Divorce, child custody, maintenance, domestic violence matters, mutual consent divorce, and matrimonial disputes."
            },
            new()
            {
                Icon = "gavel",
                Title = "Civil Litigation",
                Description = "Civil suits, injunctions, recovery matters, contract disputes, appeals, and representation before civil courts."
            },
            new()
            {
                Icon = "building",
                Title = "Corporate & Commercial",
                Description = "Business agreements, company legal advisory, commercial disputes, contract drafting, and regulatory compliance."
            },
            new()
            {
                Icon = "shield",
                Title = "NDPS Matters",
                Description = "Legal representation in NDPS cases, bail applications, trial defence, appeals, and strategic legal guidance."
            },
            new()
            {
                Icon = "briefcase",
                Title = "NCLT & Insolvency",
                Description = "Representation before NCLT in company disputes, insolvency proceedings, shareholder disputes, oppression & mismanagement, mergers, and restructuring."
            }
        ],

        Experience =
        [
            new()
            {
                Year = "Present",
                Role = "Advocates & Legal Consultants",
                Organization = "Govind & Nikita Advocates",
                Detail = "Providing legal representation and advisory services in criminal, civil, property, family, corporate, NDPS, and NCLT matters across courts and forums."
            },
            new()
            {
                Year = "Practice Forums",
                Role = "Litigation & Advisory",
                Organization = "Supreme Court · High Courts · District Courts · NCLT",
                Detail = "Representing clients in trial courts, appellate courts, tribunals, and advisory matters with a client-focused approach."
            },
            new()
            {
                Year = "Commitment",
                Role = "Client-Centric Legal Services",
                Organization = "Govind & Nikita Advocates",
                Detail = "Committed to ethical practice, strategic legal solutions, transparent communication, and timely representation."
            }
        ],

        Cases =
        [
            new()
            {
                Category = "Criminal Law",
                Title = "Criminal Defence & Bail Matters",
                Outcome = "Legal Representation",
                Summary = "Representation in bail applications, criminal trials, anticipatory bail, and FIR-related proceedings.",
                Counsel = "Firm Counsel"
            },
            new()
            {
                Category = "Property Law",
                Title = "Property Dispute Resolution",
                Outcome = "Civil Representation",
                Summary = "Legal assistance in title disputes, possession matters, partition suits, and property documentation.",
                Counsel = "Firm Counsel"
            },
            new()
            {
                Category = "Family Law",
                Title = "Family & Matrimonial Matters",
                Outcome = "Legal Advisory",
                Summary = "Representation in divorce, maintenance, custody, domestic violence, and matrimonial disputes.",
                Counsel = "Firm Counsel"
            },
            new()
            {
                Category = "Corporate Law",
                Title = "Corporate & Commercial Advisory",
                Outcome = "Business Legal Support",
                Summary = "Contract drafting, commercial disputes, regulatory compliance, and business advisory services.",
                Counsel = "Firm Counsel"
            }
        ],

        Credentials =
        [
            new()
            {
                Kind = "Membership",
                Title = "Bar Council of Delhi",
                Detail = "Advocates enrolled and authorised to practise before courts and tribunals."
            },
            new()
            {
                Kind = "Courts",
                Title = "Courts of Practice",
                Detail = "Supreme Court of India, Delhi High Court, District Courts (Dwarka, Tis Hazari, Saket, Patiala House, Karkardooma, Rohini & Rouse Avenue), NCLT, Consumer Commissions and other tribunals."
            },
            new()
            {
                Kind = "Jurisdiction",
                Title = "Practice Jurisdictions",
                Detail = "Delhi, Haryana, Uttar Pradesh, Punjab, Uttarakhand and Rajasthan."
            },
            new()
            {
                Kind = "Practice",
                Title = "Areas of Practice",
                Detail = "Criminal, Civil, Property, Family, Corporate, NCLT, NDPS, Arbitration and Legal Advisory."
            },
            new()
            {
                Kind = "Languages",
                Title = "Languages",
                Detail = "English · Hindi"
            },
            new()
            {
                Kind = "Availability",
                Title = "Legal Consultation",
                Detail = "Available 24/7 by appointment."
            }
        ],

        Testimonials =
        [
            new()
            {
                Quote = "The team handled our criminal and property concerns together with clarity. Every step was explained without overpromising.",
                ClientName = "R. Kapoor",
                Matter = "Criminal & property advisory"
            },
            new()
            {
                Quote = "In a stressful bail matter, the courtroom preparation and calm guidance gave our family real confidence.",
                ClientName = "S. Banerjee",
                Matter = "Criminal defence"
            },
            new()
            {
                Quote = "Documentation was precise, timelines were clear, and our property dispute moved forward when we needed it most.",
                ClientName = "N. Sharma",
                Matter = "Property litigation"
            }
        ],

        Faqs =
        [
            new()
            {
                Question = "How can I book a consultation?",
                Answer = "You can contact us by phone, email, or through the website contact form to schedule a consultation."
            },
            new()
            {
                Question = "Do you handle matters outside Delhi?",
                Answer = "Yes. Depending on the nature of the case, we provide legal assistance across multiple jurisdictions."
            },
            new()
            {
                Question = "Which legal services do you provide?",
                Answer = "We handle Criminal, Civil, Property, Family, Corporate, NDPS, NCLT, and other litigation and advisory matters."
            },
            new()
            {
                Question = "Are consultation fees discussed in advance?",
                Answer = "Yes. Consultation fees and professional charges are explained clearly before engagement."
            }
        ]
    };
}
