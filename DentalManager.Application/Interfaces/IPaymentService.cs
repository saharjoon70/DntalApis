using DentalManager.Application.DTOs.Payments;

namespace DentalManager.Application.Interfaces;

public interface IPaymentService
{
    Task<PatientPaymentBundleDto> GetPatientBundleAsync(long patientId, CancellationToken ct = default);
    Task<PaymentDto> CreatePaymentAsync(long patientId, CreatePaymentDto dto, CancellationToken ct = default);
    Task DeletePaymentAsync(long paymentId, CancellationToken ct = default);

    Task<ChequeDto> CreateChequeAsync(long patientId, CreateChequeDto dto, CancellationToken ct = default);
    Task<ChequeDto> UpdateChequeStatusAsync(long chequeId, string status, CancellationToken ct = default);

    Task<InstallmentDto> UpdateInstallmentStatusAsync(long installmentId, string status, CancellationToken ct = default);

    // مدیریت کارت‌های بانکی و دستگاه‌های پز مطب
    Task<List<ClinicPaymentAccountDto>> GetAccountsAsync(CancellationToken ct = default);
    Task<ClinicPaymentAccountDto> CreateAccountAsync(CreateClinicPaymentAccountDto dto, CancellationToken ct = default);
    Task SetDefaultAccountAsync(long accountId, CancellationToken ct = default);
    Task DeleteAccountAsync(long accountId, CancellationToken ct = default);
    Task SyncPatientInvoicesAsync(long patientId, CancellationToken ct = default);
}