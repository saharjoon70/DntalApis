namespace DentalManager.Domain.Entities;

public class ClinicEquipment
{
    public long Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "other";          // unit | autoclave | imaging | handpiece | compressor | suction | curing_light | scaler | lab_device | other
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string? SerialNumber { get; set; }
    public string Status { get; set; } = "active";           // active | in_repair | sold | retired
    public string? Location { get; set; }
    public string? WarrantyUntil { get; set; }               // شمسی yyyy/MM/dd
    public string? PurchaseDate { get; set; }                // شمسی yyyy/MM/dd
    public decimal PurchasePrice { get; set; }
    public string? SupplierName { get; set; }
    public string? InvoiceNumber { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<EquipmentMovement> Movements { get; set; } = new List<EquipmentMovement>();
}

public class EquipmentMovement
{
    public long Id { get; set; }
    public string RecordNumber { get; set; } = "";           // e.g. EQT-1405-0001
    public long EquipmentId { get; set; }
    public string EquipmentName { get; set; } = "";

    // purchase | sale | repair | service
    public string Type { get; set; } = "repair";

    // registered | sent | in_progress | ready | received | delivered | completed | cancelled
    public string Status { get; set; } = "sent";

    // طرف حساب (تعمیرکار / فروشنده / خریدار / شرکت) و تحویل
    public string PartyName { get; set; } = "";
    public string? PartyPhone { get; set; }
    public string? HandedOverTo { get; set; }                // به چه کسی / پیک تحویل داده شد
    public string? HandedOverBy { get; set; }                // چه کسی از مطب تحویل داد

    // زمان‌بندی (شمسی yyyy/MM/dd)
    public string HandoverDate { get; set; } = "";           // تاریخ تحویل دادن / خرید / فروش
    public string? ExpectedReturnDate { get; set; }          // موعد تحویل گرفتن / برگشت
    public string? ActualReturnDate { get; set; }            // تاریخ واقعی تحویل گرفتن

    // فاکتور و پرداخت (بیعانه، اول، آخر، روش پرداخت، مانده)
    public string? InvoiceNumber { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal DepositAmount { get; set; }               // بیعانه / پیش‌پرداخت اول
    public decimal FinalPaidAmount { get; set; }             // پرداخت مرحله آخر / تسویه
    public decimal PaidAmount { get; set; }                  // جمع پرداختی = Deposit + FinalPaid
    public decimal RemainingAmount { get; set; }             // مانده
    public string PaymentDirection { get; set; } = "pay";    // pay (هزینه مطب) | receive (دریافتی فروش)
    public string? PaymentMethod { get; set; }               // cash | card | pos | cheque | credit | mixed
    public string PaymentStatus { get; set; } = "pending_quote"; // pending_quote | unpaid | partial | paid

    public string? IssueDescription { get; set; }
    public string? Notes { get; set; }

    public string? CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public virtual ClinicEquipment Equipment { get; set; } = null!;
}
