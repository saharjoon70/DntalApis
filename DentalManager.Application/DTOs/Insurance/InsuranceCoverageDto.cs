namespace DentalManager.Application.DTOs.Insurance;

public class InsuranceCoverageDto
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = "";
    public string ServiceCode { get; set; } = "";
    public bool IsCovered { get; set; }
    public decimal? CoveragePercentOverride { get; set; }
    public decimal? MaxAmount { get; set; }
    public string? Notes { get; set; }
}