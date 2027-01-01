using DentalManager.Application.DTOs.Inventory;

namespace DentalManager.Application.Interfaces;

public interface IInventoryService
{
    Task<InventoryBundleDto> GetBundleAsync(CancellationToken ct = default);

    // Items
    Task<InventoryItemDto> CreateItemAsync(InventoryItemUpsertDto dto, CancellationToken ct = default);
    Task<InventoryItemDto?> UpdateItemAsync(long id, InventoryItemUpsertDto dto, CancellationToken ct = default);
    Task<(bool Success, string? Error)> DeleteItemAsync(long id, CancellationToken ct = default);

    // Suppliers
    Task<InventorySupplierDto> CreateSupplierAsync(InventorySupplierUpsertDto dto, CancellationToken ct = default);
    Task<InventorySupplierDto?> UpdateSupplierAsync(long id, InventorySupplierUpsertDto dto, CancellationToken ct = default);
    Task<(bool Success, string? Error)> DeleteSupplierAsync(long id, CancellationToken ct = default);
    Task<List<InventoryEntryDto>> GetSupplierHistoryAsync(long supplierId, CancellationToken ct = default);

    // Entries / Exits / Stocktaking
    Task<InventoryEntryDto> CreateEntryAsync(InventoryEntryCreateDto dto, string? userId, string? userName, CancellationToken ct = default);
    Task<InventoryExitDto> CreateExitAsync(InventoryExitCreateDto dto, string? userId, string? userName, CancellationToken ct = default);
    Task<InventoryStocktakingDto> CreateStocktakingAsync(InventoryStocktakingCreateDto dto, string? userId, CancellationToken ct = default);
    Task<InventoryStocktakingDto?> GetStocktakingByIdAsync(long id, CancellationToken ct = default);

    // Reports
    Task<InventoryReportDto> GetReportAsync(string type, CancellationToken ct = default);
}
