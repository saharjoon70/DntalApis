using DentalManager.Domain.Entities;

namespace DentalManager.Application.DTOs.Payments;

public class BankDto
{
    public short Id { get; set; }
    public string Name { get; set; } = "";
    public string Code { get; set; } = "";
    public string LogoUrl { get; set; } = ""; // /bank/{Code}.png
    public string Color { get; set; } = "#0ea5b7";
    public bool IsActive { get; set; }
    public byte SortOrder { get; set; }
}

public class UpsertBankDto
{
    public string Name { get; set; } = "";
    public string Code { get; set; } = "";
    public string? Color { get; set; }
    public bool IsActive { get; set; } = true;
    public byte SortOrder { get; set; } = 0;
}

public class PaymentMethodDto
{
    public byte Id { get; set; }
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public string Icon { get; set; } = "💰";
    public string ReceiptPrefix { get; set; } = "FAC";
    public PaymentAccountType? RequiredAccountType { get; set; }
    public bool RequiresCheque { get; set; }
    public bool CreatesInstallments { get; set; }
    public bool IsRefund { get; set; }
    public bool IsDeposit { get; set; }
    public bool AllowInInvoicePayment { get; set; }
    public bool AllowInDeposit { get; set; }
    public bool IsActive { get; set; }
    public byte SortOrder { get; set; }
}

public class UpsertPaymentMethodDto
{
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public string Icon { get; set; } = "💰";
    public string ReceiptPrefix { get; set; } = "FAC";
    public PaymentAccountType? RequiredAccountType { get; set; }
    public bool RequiresCheque { get; set; }
    public bool CreatesInstallments { get; set; }
    public bool IsRefund { get; set; }
    public bool IsDeposit { get; set; }
    public bool AllowInInvoicePayment { get; set; } = true;
    public bool AllowInDeposit { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public byte SortOrder { get; set; } = 0;
}

public class PatientPaymentBundleDto
{
    public decimal TotalServices { get; set; }
    public List<SessionInvoiceDto> Invoices { get; set; } = new();
    public List<PaymentDto> Payments { get; set; } = new();
    public List<ChequeDto> Cheques { get; set; } = new();
    public List<InstallmentDto> Installments { get; set; } = new();
    public List<ClinicPaymentAccountDto> Accounts { get; set; } = new();
    public List<BankDto> Banks { get; set; } = new();
    public List<PaymentMethodDto> PaymentMethods { get; set; } = new();
}

public class InvoiceTreatmentItemDto
{
    public string RecordId { get; set; } = "";
    public byte ToothNo { get; set; }
    public string Title { get; set; } = "";
    public decimal Cost { get; set; }
}

public class SessionInvoiceDto
{
    public long Id { get; set; }
    public string InvoiceNumber { get; set; } = "";
    public string InvoiceKey { get; set; } = "";
    public short SessionNumber { get; set; }
    public string Title { get; set; } = "";
    public string SessionDate { get; set; } = "";
    public string? SessionTime { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public InvoiceStatus PaymentStatus { get; set; } = InvoiceStatus.Unpaid;
    public List<InvoiceTreatmentItemDto> Items { get; set; } = new();
}

public class PaymentAllocationDto
{
    public long InvoiceId { get; set; }
    public string InvoiceNumber { get; set; } = "";
    public string InvoiceTitle { get; set; } = "";
    public decimal Amount { get; set; }
    public decimal DiscountAmount { get; set; }
}

public class CreatePaymentAllocationDto
{
    public long InvoiceId { get; set; }
    public decimal Amount { get; set; }
    public decimal DiscountAmount { get; set; }
}

public class PaymentDto
{
    public long Id { get; set; }
    public string ReceiptNumber { get; set; } = "";
    public string Date { get; set; } = "";
    public string Time { get; set; } = "";
    public DateTime PaidAt { get; set; }
    public decimal Amount { get; set; }

    public byte PaymentMethodId { get; set; }
    public string PaymentMethodCode { get; set; } = "";
    public string PaymentMethodTitle { get; set; } = "";
    public string PaymentMethodIcon { get; set; } = "💰";
    public bool IsRefund { get; set; }
    public bool IsDeposit { get; set; }

    public string Treatment { get; set; } = "";
    public List<PaymentAllocationDto> Allocations { get; set; } = new();
    public string? Note { get; set; }

    public decimal? Discount { get; set; }
    public int? DiscountPresetId { get; set; }
    public string? DiscountTitle { get; set; }

    public int? AccountId { get; set; }
    public string? AccountTitle { get; set; }
    public string? AccountBankLogoUrl { get; set; }

    public string? RefundTo { get; set; }
}

public class CreatePaymentDto
{
    public string Date { get; set; } = "";
    public string Time { get; set; } = "";
    public decimal Amount { get; set; }
    public byte PaymentMethodId { get; set; }
    public string Treatment { get; set; } = "";
    public List<CreatePaymentAllocationDto>? Allocations { get; set; }
    public string? Note { get; set; }

    public decimal? Discount { get; set; }
    public int? DiscountPresetId { get; set; }
    public string? DiscountNote { get; set; }

    public int? AccountId { get; set; }
    public string? RefundTo { get; set; }

    public CreateChequeDto? DepositCheque { get; set; }
    public List<CreateInstallmentItemDto>? Installments { get; set; }
}

public class CreateInstallmentItemDto
{
    public byte Number { get; set; }
    public byte Total { get; set; }
    public decimal Amount { get; set; }
    public string DueDate { get; set; } = "";
}

public class ChequeDto
{
    public long Id { get; set; }
    public string Number { get; set; } = "";
    public short BankId { get; set; }
    public string BankName { get; set; } = "";
    public string BankLogoUrl { get; set; } = "";
    public string BankColor { get; set; } = "#0ea5b7";
    public decimal Amount { get; set; }
    public string DueDate { get; set; } = "";
    public ChequeStatus Status { get; set; } = ChequeStatus.Pending;
    public string? Note { get; set; }
}

public class CreateChequeDto
{
    public string Number { get; set; } = "";
    public short BankId { get; set; }
    public decimal Amount { get; set; }
    public string DueDate { get; set; } = "";
    public string? Note { get; set; }
}

public class InstallmentDto
{
    public long Id { get; set; }
    public string PlanId { get; set; } = "";
    public string Treatment { get; set; } = "";
    public byte Number { get; set; }
    public byte Total { get; set; }
    public decimal Amount { get; set; }
    public string DueDate { get; set; } = "";
    public InstallmentStatus Status { get; set; } = InstallmentStatus.Pending;
}

public class ClinicPaymentAccountDto
{
    public int Id { get; set; }
    public short BankId { get; set; }
    public string BankName { get; set; } = "";
    public string BankLogoUrl { get; set; } = "";
    public string BankColor { get; set; } = "#0ea5b7";
    public string Number { get; set; } = "";
    public string Owner { get; set; } = "";
    public PaymentAccountType Type { get; set; } = PaymentAccountType.Card;
    public bool IsDefault { get; set; }
}

public class CreateClinicPaymentAccountDto
{
    public short BankId { get; set; }
    public string Number { get; set; } = "";
    public string Owner { get; set; } = "";
    public PaymentAccountType Type { get; set; } = PaymentAccountType.Card;
    public bool IsDefault { get; set; }
}

public class UpdateChequeStatusDto
{
    public ChequeStatus Status { get; set; }
}

public class UpdateInstallmentStatusDto
{
    public InstallmentStatus Status { get; set; }
}