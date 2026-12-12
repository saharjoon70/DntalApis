using DentalManager.Application.DTOs.Odontogram;

namespace DentalManager.Application.Interfaces;

public interface IOdontogramService
{
    Task<PatientChartBundleDto> GetPatientBundleAsync(long patientId, CancellationToken ct = default);

    // Plans
    Task<TreatmentPlanDto> UpsertPlanAsync(long patientId, TreatmentPlanDto dto, CancellationToken ct = default);
    Task DeletePlanAsync(string planId, CancellationToken ct = default);

    // Sessions
    Task<TreatmentSessionDto> UpsertSessionAsync(long patientId, TreatmentSessionDto dto, CancellationToken ct = default);
    Task DeleteSessionAsync(string sessionId, CancellationToken ct = default);

    // Records
    Task<OdontogramRecordDto> UpsertRecordAsync(long patientId, OdontogramRecordDto dto, CancellationToken ct = default);
    Task DeleteRecordAsync(string recordId, CancellationToken ct = default);
}