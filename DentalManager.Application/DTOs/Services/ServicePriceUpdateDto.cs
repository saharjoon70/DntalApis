namespace DentalManager.Application.DTOs.Services;

public class ServicePriceUpdateDto
{
    public List<ServiceTariffCreateDto> Tariffs { get; set; } = new();
}