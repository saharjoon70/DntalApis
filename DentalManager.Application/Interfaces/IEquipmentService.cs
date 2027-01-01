using DentalManager.Application.DTOs.Equipment;

namespace DentalManager.Application.Interfaces;

public interface IEquipmentService
{
    Task<EquipmentBundleDto> GetBundleAsync(CancellationToken ct = default);

    Task<ClinicEquipmentDto> CreateEquipmentAsync(ClinicEquipmentUpsertDto dto, CancellationToken ct = default);
    Task<ClinicEquipmentDto?> UpdateEquipmentAsync(long id, ClinicEquipmentUpsertDto dto, CancellationToken ct = default);
    Task<(bool Ok, string? Error)> DeleteEquipmentAsync(long id, CancellationToken ct = default);

    Task<EquipmentMovementDto> CreateMovementAsync(EquipmentMovementUpsertDto dto, string? userId, CancellationToken ct = default);
    Task<EquipmentMovementDto?> UpdateMovementAsync(long id, EquipmentMovementUpsertDto dto, CancellationToken ct = default);
    Task<EquipmentMovementDto?> UpdateMovementStatusAsync(long id, EquipmentMovementStatusDto dto, CancellationToken ct = default);
    Task<bool> DeleteMovementAsync(long id, CancellationToken ct = default);
}
