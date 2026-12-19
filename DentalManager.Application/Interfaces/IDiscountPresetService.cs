using DentalManager.Application.DTOs.Discounts;

namespace DentalManager.Application.Interfaces;

public interface IDiscountPresetService
{
    Task<List<DiscountPresetDto>> GetListAsync(bool includeInactive = false, CancellationToken ct = default);
    Task<DiscountPresetDto> CreateAsync(DiscountPresetCreateDto dto, CancellationToken ct = default);
    Task<DiscountPresetDto> UpdateAsync(int id, DiscountPresetUpdateDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}