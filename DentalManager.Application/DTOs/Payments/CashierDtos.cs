using DentalManager.Domain.Entities;

namespace DentalManager.Application.DTOs.Payments;

public class CashierMethodBreakdownDto
{
    public byte MethodId { get; set; }
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public string Icon { get; set; } = "💰";
    public int Count { get; set; }
    public decimal Total { get; set; }
}

public class CashierSummaryDto
{
    public decimal TotalToday { get; set; }
    public int CountToday { get; set; }
    public decimal RefundTotalToday { get; set; }
    public int RefundCountToday { get; set; }
    public decimal NetToday { get; set; }
    public decimal DiscountToday { get; set; }

    public int DebtorsCount { get; set; }
    public decimal TotalDebtAmount { get; set; }

    public int PendingChequesCount { get; set; }
    public decimal PendingChequesAmount { get; set; }

    public int PendingInstallmentsCount { get; set; }
    public int OverdueInstallmentsCount { get; set; }
    public decimal PendingInstallmentsAmount { get; set; }

    public int ActiveDepositsCount { get; set; }
    public decimal ActiveDepositsTotal { get; set; }

    public List<CashierMethodBreakdownDto> MethodBreakdownToday { get; set; } = new();
    public List<CashierMethodBreakdownDto> RefundBreakdownToday { get; set; } = new();
}

public class SmsNotifyRequestDto
{
    public string? Phone { get; set; }
    public string? RecipientName { get; set; }
    public string? RecipientRole { get; set; }   // patient | doctor | admin | secretary
    public string? Template { get; set; }        // payment | refund | cheque | installment | debt_reminder | appointment | lab
    public string Message { get; set; } = "";
    public long? RelatedId { get; set; }
}

public class SmsNotifyResponseDto
{
    public bool Success { get; set; }
    public bool GatewayConnected { get; set; }
    public string Channel { get; set; } = "sms";
    public string Status { get; set; } = "queued_mock";
    public string Message { get; set; } = "";
}

public class AppNotificationDto
{
    public string Id { get; set; } = "";
    public string Category { get; set; } = "";   // appointment | lab | payment | refund | cheque | installment | debtor
    public string Severity { get; set; } = "info"; // info | success | warning | danger
    public string Title { get; set; } = "";
    public string Message { get; set; } = "";
    public bool Essential { get; set; }
    public long? PatientId { get; set; }
    public string? PatientName { get; set; }
    public string? Phone { get; set; }
    public bool SmsSuggested { get; set; }
    public string? DueDate { get; set; }
    public decimal? Amount { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Route { get; set; } = "/Payment-Transaction";
}

public class CashierTransactionQueryDto
{
    public string? Search { get; set; }
    public string? FromDate { get; set; }   // ISO yyyy-MM-dd
    public string? ToDate { get; set; }     // ISO yyyy-MM-dd
    public byte? MethodId { get; set; }
    public string? Kind { get; set; }       // all | income | refund | deposit
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class CashierPaymentItemDto : PaymentDto
{
    public long PatientId { get; set; }
    public string PatientName { get; set; } = "";
    public string PatientFileNo { get; set; } = "";
    public string PatientPhone { get; set; } = "";
}

public class CashierTransactionsResultDto
{
    public List<CashierPaymentItemDto> Items { get; set; } = new();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal TotalRefund { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal NetAmount { get; set; }
}

public class DebtorItemDto
{
    public long PatientId { get; set; }
    public string FullName { get; set; } = "";
    public string FileNo { get; set; } = "";
    public string Phone { get; set; } = "";
    public int UnpaidInvoiceCount { get; set; }
    public decimal TotalInvoiced { get; set; }
    public decimal TotalPaid { get; set; }
    public decimal TotalDebt { get; set; }
    public string? LastInvoiceDate { get; set; }
}

public class CashierDebtorsResultDto
{
    public List<DebtorItemDto> Items { get; set; } = new();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int DebtorsCount { get; set; }
    public decimal TotalDebt { get; set; }
}

public class CashierChequeItemDto : ChequeDto
{
    public long PatientId { get; set; }
    public string PatientName { get; set; } = "";
    public string PatientFileNo { get; set; } = "";
    public string PatientPhone { get; set; } = "";
}

public class CashierChequesResultDto
{
    public List<CashierChequeItemDto> Items { get; set; } = new();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int PendingCount { get; set; }
    public decimal PendingAmount { get; set; }
    public int PassedCount { get; set; }
    public int BouncedCount { get; set; }
}

public class CashierInstallmentItemDto : InstallmentDto
{
    public long PatientId { get; set; }
    public string PatientName { get; set; } = "";
    public string PatientFileNo { get; set; } = "";
    public string PatientPhone { get; set; } = "";
}

public class CashierInstallmentsResultDto
{
    public List<CashierInstallmentItemDto> Items { get; set; } = new();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int PendingCount { get; set; }
    public int OverdueCount { get; set; }
    public int PaidCount { get; set; }
    public decimal PendingAmount { get; set; }
}
