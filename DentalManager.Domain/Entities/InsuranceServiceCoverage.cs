namespace DentalManager.Domain.Entities;

/// <summary>پوشش هر خدمت توسط هر بیمه</summary>
public class InsuranceServiceCoverage
{
    public int Id { get; set; }
    public int InsuranceContractId { get; set; }
    public int ServiceId { get; set; }
    public bool IsCovered { get; set; } = true;
    public decimal? CoveragePercentOverride { get; set; }  // اگر درصد پوشش این خدمت متفاوت است
    public decimal? MaxAmount { get; set; }                 // حداکثر پوشش برای این خدمت
    public string? Notes { get; set; }

    public virtual InsuranceContract InsuranceContract { get; set; } = null!;
    public virtual Service Service { get; set; } = null!;
}