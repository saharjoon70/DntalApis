using DentalManager.Application.DTOs.Payments;
using DentalManager.Domain.Entities;

namespace DentalManager.Application.Interfaces;

public interface IPaymentService
{
    Task<PatientPaymentBundleDto> GetPatientBundleAsync(long patientId, CancellationToken ct = default);
    Task<PaymentDto> CreatePaymentAsync(long patientId, CreatePaymentDto dto, CancellationToken ct = default);
    Task DeletePaymentAsync(long paymentId, CancellationToken ct = default);

    Task<ChequeDto> CreateChequeAsync(long patientId, CreateChequeDto dto, CancellationToken ct = default);
    Task<ChequeDto> UpdateChequeStatusAsync(long chequeId, ChequeStatus status, CancellationToken ct = default);

    Task<InstallmentDto> UpdateInstallmentStatusAsync(long installmentId, InstallmentStatus status, CancellationToken ct = default);

    // مدیریت کارت‌های بانکی و دستگاه‌های پز مطب
    Task<List<ClinicPaymentAccountDto>> GetAccountsAsync(CancellationToken ct = default);
    Task<ClinicPaymentAccountDto> CreateAccountAsync(CreateClinicPaymentAccountDto dto, CancellationToken ct = default);
    Task SetDefaultAccountAsync(int accountId, CancellationToken ct = default);
    Task DeleteAccountAsync(int accountId, CancellationToken ct = default);

    // مدیریت بانک‌ها
    Task<List<BankDto>> GetBanksAsync(bool includeInactive = false, CancellationToken ct = default);
    Task<BankDto> CreateBankAsync(UpsertBankDto dto, CancellationToken ct = default);
    Task<BankDto> UpdateBankAsync(short id, UpsertBankDto dto, CancellationToken ct = default);
    Task DeleteBankAsync(short id, CancellationToken ct = default);

    // مدیریت روش‌های پرداخت
    Task<List<PaymentMethodDto>> GetPaymentMethodsAsync(bool includeInactive = false, CancellationToken ct = default);
    Task<PaymentMethodDto> CreatePaymentMethodAsync(UpsertPaymentMethodDto dto, CancellationToken ct = default);
    Task<PaymentMethodDto> UpdatePaymentMethodAsync(byte id, UpsertPaymentMethodDto dto, CancellationToken ct = default);
    Task DeletePaymentMethodAsync(byte id, CancellationToken ct = default);

    Task SyncPatientInvoicesAsync(long patientId, CancellationToken ct = default);

    // ═══ صندوق کلینیک (گزارش‌ها و عملیات خارج از پرونده) ═══
    Task<CashierSummaryDto> GetCashierSummaryAsync(CancellationToken ct = default);
    Task<CashierTransactionsResultDto> GetTransactionsAsync(CashierTransactionQueryDto q, CancellationToken ct = default);
    Task<CashierDebtorsResultDto> GetDebtorsAsync(string? search, int page = 1, int pageSize = 20, CancellationToken ct = default);
    Task<CashierChequesResultDto> GetAllChequesAsync(string? search, ChequeStatus? status, int page = 1, int pageSize = 20, CancellationToken ct = default);
    Task<CashierInstallmentsResultDto> GetAllInstallmentsAsync(string? search, InstallmentStatus? status, int page = 1, int pageSize = 20, CancellationToken ct = default);
    Task<List<AppNotificationDto>> GetFinancialNotificationsAsync(string? role, CancellationToken ct = default);
}