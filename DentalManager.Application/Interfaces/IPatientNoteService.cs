using DentalManager.Application.DTOs.PatientNotes;

namespace DentalManager.Application.Interfaces;

public interface IPatientNoteService
{
    Task<List<PatientNoteDto>> GetByPatientAsync(long patientId, CancellationToken ct = default);
    Task<PatientNoteDto> CreateAsync(long patientId, PatientNoteCreateDto dto, string? currentUserName, CancellationToken ct = default);
    Task<PatientNoteDto> UpdateAsync(long patientId, int noteId, PatientNoteUpdateDto dto, CancellationToken ct = default);
    Task DeleteAsync(long patientId, int noteId, CancellationToken ct = default);
}