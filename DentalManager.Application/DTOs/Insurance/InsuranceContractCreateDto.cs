using System.ComponentModel.DataAnnotations;

namespace DentalManager.Application.DTOs.Insurance;

public class InsuranceContractCreateDto
{
    [Required, MaxLength(50)] public string Code { get; set; } = null!;
    [Required, MaxLength(200)] public string Name { get; set; } = null!;
    public decimal CoveragePercent { get; set; }
    public decimal FranchisePercent { get; set; }
    public decimal? MaxCoveragePerService { get; set; }
    public decimal? MaxCoveragePerYear { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
}