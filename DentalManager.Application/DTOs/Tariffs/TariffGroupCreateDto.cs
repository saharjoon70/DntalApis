using System.ComponentModel.DataAnnotations;

namespace DentalManager.Application.DTOs.Tariffs;

public class TariffGroupCreateDto
{
    [Required, MaxLength(50)] public string Code { get; set; } = null!;
    [Required, MaxLength(100)] public string Name { get; set; } = null!;
    public bool IsDefault { get; set; }
    public int SortOrder { get; set; }
}