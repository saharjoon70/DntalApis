namespace DentalManager.Application.DTOs.Insurance;

public class InsuranceContractDto
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public decimal CoveragePercent { get; set; }
    public decimal FranchisePercent { get; set; }
    public decimal? MaxCoveragePerService { get; set; }
    public decimal? MaxCoveragePerYear { get; set; }
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
    public int CoverageCount { get; set; }
}