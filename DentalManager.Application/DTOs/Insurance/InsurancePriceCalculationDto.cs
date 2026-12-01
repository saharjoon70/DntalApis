namespace DentalManager.Application.DTOs.Insurance;

/// <summary>محاسبه قیمت یک خدمت بر اساس بیمه و تعرفه</summary>
public class InsurancePriceCalculationDto
{
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = "";
    public int TariffGroupId { get; set; }
    public string TariffGroupName { get; set; } = "";
    public decimal BasePrice { get; set; }

    public int? InsuranceContractId { get; set; }
    public string? InsuranceContractName { get; set; }
    public bool IsCovered { get; set; }

    public decimal CoveragePercent { get; set; }
    public decimal FranchisePercent { get; set; }

    public decimal InsuranceShare { get; set; }
    public decimal PatientShare { get; set; }
}