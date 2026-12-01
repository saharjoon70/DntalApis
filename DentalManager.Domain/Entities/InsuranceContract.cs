namespace DentalManager.Domain.Entities;

/// <summary>قرارداد بیمه — تامین اجتماعی، سلامت، ...</summary>
public class InsuranceContract
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;       // "social_security", "health", ...
    public string Name { get; set; } = null!;       // "تامین اجتماعی"
    public decimal CoveragePercent { get; set; }    // 70 → ۷۰٪
    public decimal FranchisePercent { get; set; }   // 30 → ۳۰٪ فرانشیز
    public decimal? MaxCoveragePerService { get; set; }
    public decimal? MaxCoveragePerYear { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }

    public virtual ICollection<InsuranceServiceCoverage> Coverages { get; set; }
        = new List<InsuranceServiceCoverage>();
}