using DentalManager.Application.DTOs.Shifts;

namespace DentalManager.Application.Interfaces;

public interface IShiftService
{
    Task<ShiftBoardDto> GetBoardAsync(CancellationToken ct = default);
    Task SaveBoardAsync(SaveShiftsRequestDto dto, CancellationToken ct = default);
    Task SaveDefinitionsAsync(List<ShiftDefinitionDto> definitions, CancellationToken ct = default);
    Task<List<DoctorDayShiftDto>> GetDoctorShiftsAsync(long? doctorId = null, CancellationToken ct = default);
}