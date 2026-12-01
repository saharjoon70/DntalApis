using DentalManager.Application.DTOs.Tariffs;

namespace DentalManager.Application.Interfaces;

public interface ITariffService
{
    Task<List<TariffGroupDto>> GetAllAsync(bool includeInactive = false, CancellationToken ct = default);
    Task<TariffGroupDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<TariffGroupDto> CreateAsync(TariffGroupCreateDto dto, CancellationToken ct = default);
    Task<TariffGroupDto> UpdateAsync(int id, TariffGroupUpdateDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}