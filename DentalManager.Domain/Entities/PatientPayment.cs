namespace DentalManager.Domain.Entities;

public class PatientInvoice
{
    public long Id { get; set; }
    public string InvoiceNumber { get; set; } = "";
    public long PatientFolderId { get; set; }
    public string InvoiceKey { get; set; } = "";      // sess_... یا "unassigned"
    public string? SessionId { get; set; }
    public short SessionNumber { get; set; }
    public string Title { get; set; } = "";
    public string InvoiceDate { get; set; } = "";
    public string? InvoiceTime { get; set; }

    public decimal SubTotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal InsuranceAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public InvoiceStatus Status { get; set; } = InvoiceStatus.Unpaid;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public PatientFolder PatientFolder { get; set; } = null!;
    public ICollection<PatientInvoiceItem> Items { get; set; } = new List<PatientInvoiceItem>();
    public ICollection<PatientPaymentAllocation> Allocations { get; set; } = new List<PatientPaymentAllocation>();
}

public class PatientInvoiceItem
{
    public long Id { get; set; }
    public long PatientInvoiceId { get; set; }
    public string OdontogramRecordId { get; set; } = "";
    public byte ToothNo { get; set; }
    public string Title { get; set; } = "";
    public decimal BasePrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal InsuranceAmount { get; set; }
    public decimal FinalAmount { get; set; }

    public PatientInvoice PatientInvoice { get; set; } = null!;
}

public class ClinicPaymentAccount
{
    public int Id { get; set; }
    public short BankId { get; set; }
    public string Number { get; set; } = "";          // شماره کارت یا شماره ترمینال پز
    public string Owner { get; set; } = "";           // نام صاحب حساب / دستگاه
    public PaymentAccountType Type { get; set; } = PaymentAccountType.Card;
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Bank Bank { get; set; } = null!;
}

public class PatientCheque
{
    public long Id { get; set; }
    public long PatientFolderId { get; set; }
    public short BankId { get; set; }
    public string Number { get; set; } = "";
    public decimal Amount { get; set; }
    public string DueDate { get; set; } = "";
    public ChequeStatus Status { get; set; } = ChequeStatus.Pending;
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public PatientFolder PatientFolder { get; set; } = null!;
    public Bank Bank { get; set; } = null!;
}

public class PatientInstallment
{
    public long Id { get; set; }
    public long PatientFolderId { get; set; }
    public string PlanId { get; set; } = "";
    public string Treatment { get; set; } = "";
    public byte Number { get; set; }
    public byte Total { get; set; }
    public decimal Amount { get; set; }
    public string DueDate { get; set; } = "";
    public InstallmentStatus Status { get; set; } = InstallmentStatus.Pending;
    public long? PaidPaymentId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public PatientFolder PatientFolder { get; set; } = null!;
}

public class PatientPayment
{
    public long Id { get; set; }
    public long PatientFolderId { get; set; }
    public byte PaymentMethodId { get; set; }
    public int? AccountId { get; set; }
    public int? DiscountPresetId { get; set; }
    public long? RelatedChequeId { get; set; }
    public long? RelatedInstallmentId { get; set; }

    public string ReceiptNumber { get; set; } = "";
    public string Date { get; set; } = "";
    public string Time { get; set; } = "";
    public decimal Amount { get; set; }
    public decimal? Discount { get; set; }
    public string? DiscountNote { get; set; }         // فقط در حالت تخفیف دستی
    public string Treatment { get; set; } = "";
    public string? Note { get; set; }
    public string? RefundTo { get; set; }

    public DateTime PaidAt { get; set; } = DateTime.UtcNow; // کلید اصلی گزارش‌گیری بازه زمانی

    public PatientFolder PatientFolder { get; set; } = null!;
    public PaymentMethod PaymentMethod { get; set; } = null!;
    public ClinicPaymentAccount? Account { get; set; }
    public DiscountPreset? DiscountPreset { get; set; }
    public PatientCheque? RelatedCheque { get; set; }
    public PatientInstallment? RelatedInstallment { get; set; }
    public ICollection<PatientPaymentAllocation> Allocations { get; set; } = new List<PatientPaymentAllocation>();
}

public class PatientPaymentAllocation
{
    public long Id { get; set; }
    public long PatientPaymentId { get; set; }
    public long PatientInvoiceId { get; set; }
    public decimal Amount { get; set; }
    public decimal DiscountAmount { get; set; }

    public PatientPayment Payment { get; set; } = null!;
    public PatientInvoice Invoice { get; set; } = null!;
}