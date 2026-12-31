using DentalManager.Application.DTOs.Lab;

namespace DentalManager.Application.Interfaces;

public interface ILabService
{
    // Laboratories
    Task<List<LaboratoryDto>> GetLaboratoriesAsync(bool includeInactive = true, string? search = null, CancellationToken ct = default);
    Task<LaboratoryDto> CreateLaboratoryAsync(LaboratoryUpsertDto dto, CancellationToken ct = default);
    Task<LaboratoryDto?> UpdateLaboratoryAsync(long id, LaboratoryUpsertDto dto, CancellationToken ct = default);
    Task<(bool Success, string? Error)> DeleteLaboratoryAsync(long id, CancellationToken ct = default);

    // Orders
    Task<LabOrderListResultDto> GetOrdersAsync(LabOrderQueryDto query, CancellationToken ct = default);
    Task<LabOrderDto?> GetOrderByIdAsync(long id, CancellationToken ct = default);
    Task<List<LabPatientPreviousOrderDto>> GetPatientPreviousOrdersAsync(long patientId, CancellationToken ct = default);
    Task<LabOrderDto> CreateOrderAsync(LabOrderUpsertDto dto, string? userId, CancellationToken ct = default);
    Task<LabOrderDto?> UpdateOrderAsync(long id, LabOrderUpsertDto dto, CancellationToken ct = default);
    Task<LabOrderDto?> UpdateOrderStatusAsync(long id, LabOrderStatusUpdateDto dto, CancellationToken ct = default);
    Task<bool> DeleteOrderAsync(long id, CancellationToken ct = default);
}
