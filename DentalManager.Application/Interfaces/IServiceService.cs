using DentalManager.Application.DTOs.Services;

namespace DentalManager.Application.Interfaces;

public interface IServiceService
{
    // List & Get
    Task<ServiceListResult> GetListAsync(ServiceQueryDto query, CancellationToken ct = default);
    Task<ServiceDto?> GetByIdAsync(int id, CancellationToken ct = default);

    // CRUD
    Task<ServiceDto> CreateAsync(ServiceCreateDto dto, CancellationToken ct = default);
    Task<ServiceDto> UpdateAsync(int id, ServiceUpdateDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);

    // Categories
    Task<List<ServiceCategoryDto>> GetCategoriesAsync(CancellationToken ct = default);

    // قیمت‌ها
    Task<ServiceDto> UpdatePricesAsync(int id, ServicePriceUpdateDto dto, CancellationToken ct = default);
    Task<int> BulkPriceUpdateAsync(BulkPriceUpdateDto dto, CancellationToken ct = default);
}