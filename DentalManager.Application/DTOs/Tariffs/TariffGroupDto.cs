namespace DentalManager.Application.DTOs.Tariffs;

public class TariffGroupDto
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
    public int ServiceCount { get; set; }
}