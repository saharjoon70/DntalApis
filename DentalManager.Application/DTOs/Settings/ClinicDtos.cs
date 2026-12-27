using DentalManager.Domain.Entities;

namespace DentalManager.Application.DTOs.Settings;

public class ClinicDto
{
    public int Id { get; set; }
    public ClinicType Type { get; set; } = ClinicType.PrivateOffice;
    public string Name { get; set; } = "";
    public string TechnicalManagerName { get; set; } = "";
    public string MedicalSystemCode { get; set; } = "";
    public string? EstablishmentLicenseNo { get; set; }
    public string? NationalEconomicCode { get; set; }
    public string Phone { get; set; } = "";
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string? Province { get; set; }
    public string? City { get; set; }
    public string? PostalCode { get; set; }
    public string Address { get; set; } = "";
    public string? WorkingHours { get; set; }
    public string Currency { get; set; } = "IRT";
    public string? LogoUrl { get; set; }
    public bool IsActive { get; set; }
    public string? SignatureUrl { get; set; }
    public string? StampUrl { get; set; }
}

public class UpdateClinicDto
{
    public ClinicType Type { get; set; } = ClinicType.PrivateOffice;
    public string Name { get; set; } = "";
    public string TechnicalManagerName { get; set; } = "";
    public string MedicalSystemCode { get; set; } = "";
    public string? EstablishmentLicenseNo { get; set; }
    public string? NationalEconomicCode { get; set; }
    public string Phone { get; set; } = "";
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string? Province { get; set; }
    public string? City { get; set; }
    public string? PostalCode { get; set; }
    public string Address { get; set; } = "";
    public string? WorkingHours { get; set; }
}

public class UpdateClinicCurrencyDto
{
    public string Currency { get; set; } = "IRT";
}