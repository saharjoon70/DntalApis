using System.ComponentModel.DataAnnotations;

namespace DentalManager.Application.DTOs.Insurance;

public class InsuranceContractUpdateDto
{
    [MaxLength(200)] public string? Name { get; set; }
    public decimal? CoveragePercent { get; set; }
    public decimal? FranchisePercent { get; set; }
    public decimal? MaxCoveragePerService { get; set; }
    public decimal? MaxCoveragePerYear { get; set; }
    public bool? IsActive { get; set; }
    public int? SortOrder { get; set; }
}