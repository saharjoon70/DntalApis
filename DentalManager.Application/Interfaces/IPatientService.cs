using DentalManager.Application.DTOs.Patients;

namespace DentalManager.Application.Interfaces;

public interface IPatientService
{
    Task<List<PatientQuickSearchDto>> QuickSearchAsync(string? q, CancellationToken ct = default);
    Task<PatientListResult> GetListAsync(PatientQueryDto query, CancellationToken ct = default);
    Task<PatientDto?> GetByIdAsync(long id, CancellationToken ct = default);
    Task<PatientDto> CreateAsync(PatientCreateDto dto, CancellationToken ct = default);
    Task<PatientDto> UpdateAsync(long id, PatientUpdateDto dto, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
    Task<PatientDto> ToggleActiveAsync(long id, CancellationToken ct = default);
    Task<CheckDuplicateResultDto> CheckDuplicateAsync(CheckDuplicateRequestDto dto, CancellationToken ct = default);
    Task<PatientSidebarResultDto> GetSidebarAsync(string? search, int page = 1, int pageSize = 40, CancellationToken ct = default);
}