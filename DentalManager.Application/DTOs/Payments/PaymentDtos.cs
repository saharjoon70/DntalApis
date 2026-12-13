namespace DentalManager.Application.DTOs.Payments;

public class PatientPaymentBundleDto
{
    public decimal TotalServices { get; set; }
    public List<SessionInvoiceDto> Invoices { get; set; } = new();
    public List<PaymentDto> Payments { get; set; } = new();
    public List<ChequeDto> Cheques { get; set; } = new();
    public List<InstallmentDto> Installments { get; set; } = new();
    public List<ClinicPaymentAccountDto> Accounts { get; set; } = new();
}

public class InvoiceTreatmentItemDto
{
    public string RecordId { get; set; } = "";
    public int ToothNo { get; set; }
    public string Title { get; set; } = "";
    public decimal Cost { get; set; }
    public string Status { get; set; } = "done";
}

public class PaymentAllocationDto
{
    public string InvoiceKey { get; set; } = "";
    public string InvoiceTitle { get; set; } = "";
    public decimal Amount { get; set; }
    public decimal? Discount { get; set; }
}

public class PaymentDto
{
    public long Id { get; set; }
    public string Date { get; set; } = "";
    public string Time { get; set; } = "";
    public decimal Amount { get; set; }
    public string Method { get; set; } = "cash";
    public string Treatment { get; set; } = "";
    public string Invoice { get; set; } = "";
    public string? SessionId { get; set; }
    public List<PaymentAllocationDto> Allocations { get; set; } = new();
    public string? Note { get; set; }
    public decimal? Discount { get; set; }
    public string? DiscountReason { get; set; }
    public long? AccountId { get; set; }
    public string? AccountTitle { get; set; }
    public string? RefundTo { get; set; }
}

public class CreatePaymentDto
{
    public string Date { get; set; } = "";
    public string Time { get; set; } = "";
    public decimal Amount { get; set; }
    public string Method { get; set; } = "cash";
    public string Treatment { get; set; } = "";
    public string? SessionId { get; set; }
    public List<PaymentAllocationDto>? Allocations { get; set; }
    public string? Note { get; set; }
    public decimal? Discount { get; set; }
    public string? DiscountReason { get; set; }
    public long? AccountId { get; set; }
    public string? RefundTo { get; set; }

    public CreateChequeDto? DepositCheque { get; set; }
    public List<CreateInstallmentItemDto>? Installments { get; set; }
}

public class CreateInstallmentItemDto
{
    public int Number { get; set; }
    public int Total { get; set; }
    public decimal Amount { get; set; }
    public string DueDate { get; set; } = "";
}

public class ChequeDto
{
    public long Id { get; set; }
    public string Number { get; set; } = "";
    public string Bank { get; set; } = "";
    public decimal Amount { get; set; }
    public string DueDate { get; set; } = "";
    public string Status { get; set; } = "pending";
    public string? Note { get; set; }
}

public class CreateChequeDto
{
    public string Number { get; set; } = "";
    public string Bank { get; set; } = "";
    public decimal Amount { get; set; }
    public string DueDate { get; set; } = "";
    public string? Note { get; set; }
}

public class InstallmentDto
{
    public long Id { get; set; }
    public string PlanId { get; set; } = "";
    public string Treatment { get; set; } = "";
    public int Number { get; set; }
    public int Total { get; set; }
    public decimal Amount { get; set; }
    public string DueDate { get; set; } = "";
    public string Status { get; set; } = "pending";
}

public class ClinicPaymentAccountDto
{
    public long Id { get; set; }
    public string Number { get; set; } = "";
    public string Bank { get; set; } = "";
    public string Owner { get; set; } = "";
    public string Type { get; set; } = "card";
    public bool IsDefault { get; set; }
}

public class CreateClinicPaymentAccountDto
{
    public string Number { get; set; } = "";
    public string Bank { get; set; } = "";
    public string Owner { get; set; } = "";
    public string Type { get; set; } = "card";
    public bool IsDefault { get; set; }
}

public class UpdateStatusDto
{
    public string Status { get; set; } = "";
}

public class SessionInvoiceDto
{
    public long Id { get; set; }
    public string InvoiceNumber { get; set; } = "";
    public string InvoiceKey { get; set; } = "";
    public int SessionNumber { get; set; }
    public string Title { get; set; } = "";
    public string SessionDate { get; set; } = "";
    public string? SessionTime { get; set; }
    public string SessionStatus { get; set; } = "done";
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public string PaymentStatus { get; set; } = "unpaid"; // unpaid | partial | paid
    public List<InvoiceTreatmentItemDto> Items { get; set; } = new();
}