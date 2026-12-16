using DentalManager.Application.DTOs.Appointments;

namespace DentalManager.Application.Interfaces;

public interface IAppointmentService
{
    Task<List<AppointmentDto>> GetListAsync(AppointmentQueryDto q, CancellationToken ct = default);
    Task<AppointmentDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<AppointmentDto> CreateAsync(AppointmentCreateDto dto, CancellationToken ct = default);
    Task<AppointmentDto> UpdateAsync(int id, AppointmentUpdateDto dto, CancellationToken ct = default);
    Task<AppointmentDto> ChangeStatusAsync(int id, AppointmentStatusChangeDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    Task<AppointmentDto> CheckInAsync(int id, CancellationToken ct = default);
}