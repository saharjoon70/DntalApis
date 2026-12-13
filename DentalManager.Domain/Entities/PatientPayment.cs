namespace DentalManager.Domain.Entities;

public class PatientInvoice
{
    public long Id { get; set; }
    public string InvoiceNumber { get; set; } = "";   // مثال: INV-12-001
    public long PatientFolderId { get; set; }
    public string InvoiceKey { get; set; } = "";      // شناسه جلسه (sess_...) یا "unassigned"
    public string? SessionId { get; set; }
    public int SessionNumber { get; set; }
    public string Title { get; set; } = "";
    public string InvoiceDate { get; set; } = "";
    public string? InvoiceTime { get; set; }

    public decimal SubTotal { get; set; }           // جمع خام درمان‌های فاکتور
    public decimal DiscountAmount { get; set; }     // تخفیف سطح جلسه
    public decimal InsuranceAmount { get; set; }    // سهم بیمه سطح جلسه
    public decimal TotalAmount { get; set; }        // مبلغ قابل پرداخت نهایی فاکتور
    public decimal PaidAmount { get; set; }         // مبلغ پرداخت‌شده تا این لحظه
    public decimal RemainingAmount { get; set; }    // مانده بدهی فاکتور
    public string Status { get; set; } = "unpaid";  // unpaid | partial | paid

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public PatientFolder PatientFolder { get; set; } = null!;
    public ICollection<PatientInvoiceItem> Items { get; set; } = new List<PatientInvoiceItem>();
}

public class PatientInvoiceItem
{
    public long Id { get; set; }
    public long PatientInvoiceId { get; set; }
    public string OdontogramRecordId { get; set; } = "";
    public int ToothNo { get; set; }
    public string Title { get; set; } = "";
    public decimal BasePrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal InsuranceAmount { get; set; }
    public decimal FinalAmount { get; set; }
    public string Status { get; set; } = "done";

    public PatientInvoice PatientInvoice { get; set; } = null!;
}

public class PatientPayment
{
    public long Id { get; set; }
    public long PatientFolderId { get; set; }
    public string Date { get; set; } = "";
    public string Time { get; set; } = "";
    public decimal Amount { get; set; }
    public string Method { get; set; } = "cash";    // cash | card | transfer | installment | cheque | deposit | refund
    public string Treatment { get; set; } = "";
    public string Invoice { get; set; } = "";
    public string? Note { get; set; }

    public string? SessionId { get; set; }
    public string? AllocationsJson { get; set; }

    public decimal? Discount { get; set; }
    public string? DiscountReason { get; set; }

    public long? AccountId { get; set; }
    public string? AccountTitleSnapshot { get; set; }

    public string? RefundTo { get; set; }

    public long? RelatedChequeId { get; set; }
    public long? RelatedInstallmentId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public PatientFolder PatientFolder { get; set; } = null!;
    public ClinicPaymentAccount? Account { get; set; }
}

public class PatientCheque
{
    public long Id { get; set; }
    public long PatientFolderId { get; set; }
    public string Number { get; set; } = "";
    public string Bank { get; set; } = "";
    public decimal Amount { get; set; }
    public string DueDate { get; set; } = "";
    public string Status { get; set; } = "pending"; // pending | passed | bounced
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public PatientFolder PatientFolder { get; set; } = null!;
}

public class PatientInstallment
{
    public long Id { get; set; }
    public long PatientFolderId { get; set; }
    public string PlanId { get; set; } = "";
    public string Treatment { get; set; } = "";
    public int Number { get; set; }
    public int Total { get; set; }
    public decimal Amount { get; set; }
    public string DueDate { get; set; } = "";
    public string Status { get; set; } = "pending"; // pending | paid | overdue
    public long? PaidPaymentId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public PatientFolder PatientFolder { get; set; } = null!;
}

public class ClinicPaymentAccount
{
    public long Id { get; set; }
    public string Number { get; set; } = "";
    public string Bank { get; set; } = "";
    public string Owner { get; set; } = "";
    public string Type { get; set; } = "card";      // card | pos
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}