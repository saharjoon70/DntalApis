using System.ComponentModel.DataAnnotations;

namespace DentalManager.Application.DTOs.Tariffs;

public class TariffGroupUpdateDto
{
    [MaxLength(100)] public string? Name { get; set; }
    public bool? IsDefault { get; set; }
    public bool? IsActive { get; set; }
    public int? SortOrder { get; set; }
}