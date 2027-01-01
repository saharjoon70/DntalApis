namespace DentalManager.Domain.Entities;

public static class LabOrderStatus
{
    public const short Registered = 0;    // ثبت‌شده (در انتظار ارسال)
    public const short Sent = 1;          // ارسال‌شده به لابراتوار
    public const short InProgress = 2;    // در حال ساخت
    public const short TryIn = 3;         // مرحله پرو / امتحان
    public const short Ready = 4;         // آماده تحویل
    public const short Delivered = 5;     // تحویل‌شده
    public const short NeedsRevision = 6; // نیاز به اصلاح / بازگشت به لابراتوار
    public const short Cancelled = 7;     // لغو شده
}

public class Laboratory
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public string? OwnerName { get; set; }
    public string? Phone { get; set; }
    public string? Mobile { get; set; }
    public string? Address { get; set; }
    public string? Email { get; set; }
    public string? Specialty { get; set; }
    public int DefaultTurnaroundDays { get; set; } = 5;
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<LabOrder> Orders { get; set; } = new List<LabOrder>();
}

public class LabOrder
{
    public long Id { get; set; }
    public string OrderNumber { get; set; } = "";

    public long PatientFolderId { get; set; }
    public long DoctorId { get; set; }
    public long LaboratoryId { get; set; }

    // زمان‌بندی و مهلت آماده‌سازی
    public string OrderDate { get; set; } = "";            // شمسی yyyy-MM-dd
    public string DueDate { get; set; } = "";              // تاریخ تحویل مورد انتظار (شمسی yyyy-MM-dd)
    public string? DueTime { get; set; }                   // ساعت آماده‌سازی HH:mm
    public int? EstimatedTurnaroundDays { get; set; }      // مدت آماده‌سازی (روز)
    public string? TryInDate { get; set; }                 // تاریخ جلسه پرو / امتحان
    public DateTime? SentAt { get; set; }
    public DateTime? ReadyAt { get; set; }
    public DateTime? DeliveredAt { get; set; }

    // وضعیت، اولویت و نوع پرونده
    public short Status { get; set; } = LabOrderStatus.Registered;
    public string Priority { get; set; } = "normal";       // normal | urgent | very_urgent
    public string CaseType { get; set; } = "new";          // new | remake | repair | shade_change | try_in

    // استانداردهای قالب و اقلام ارسالی
    public string? ImpressionType { get; set; }            // alginate | silicone | polyether | digital_scan | both
    public string? EnclosedItemsJson { get; set; }         // JSON array of enclosed item codes
    public string? EnclosureNotes { get; set; }
    public bool HasDigitalFiles { get; set; }
    public string? DigitalFileLink { get; set; }

    // Remake
    public bool IsRemake { get; set; }
    public long? OriginalOrderId { get; set; }
    public string? RemakeReason { get; set; }

    // توضیحات
    public string? Notes { get; set; }
    public string? LabNotes { get; set; }

    // مالی
    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public string PaymentStatus { get; set; } = "unpaid";  // unpaid | partial | paid
    public string? PaymentMethod { get; set; }             // cash | card | pos | cheque | credit | mixed

    // ممیزی
    public string? CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation
    public virtual PatientFolder PatientFolder { get; set; } = null!;
    public virtual Doctor Doctor { get; set; } = null!;
    public virtual Laboratory Laboratory { get; set; } = null!;
    public virtual LabOrder? OriginalOrder { get; set; }
    public virtual ICollection<LabOrderItem> Items { get; set; } = new List<LabOrderItem>();
}

public class LabOrderItem
{
    public long Id { get; set; }
    public long LabOrderId { get; set; }

    public string ServiceCode { get; set; } = "";
    public string ServiceTitle { get; set; } = "";
    public string? Category { get; set; }
    public string? Material { get; set; }
    public string? RestorationType { get; set; }
    public string? Arch { get; set; }                      // upper | lower | both

    public string? TeethJson { get; set; }                 // JSON SelectedTooth[]
    public string? BridgeComponentsJson { get; set; }      // JSON BridgeComponent[]

    public string? ShadeGuide { get; set; }
    public string? Shade { get; set; }
    public string? StumpShade { get; set; }
    public string? Margin { get; set; }
    public string? Occlusion { get; set; }
    public string? Thickness { get; set; }
    public string? SurfaceFinish { get; set; }             // high_gloss | satin | matte | natural
    public string? PonticDesign { get; set; }              // ridge_lap | modified_ridge_lap | ovate | hygienic | conical
    public string? ContactType { get; set; }               // normal | tight | light | open

    public string? ImplantSystem { get; set; }
    public string? ImplantConnection { get; set; }
    public string? ImplantRetention { get; set; }
    public string? AbutmentType { get; set; }
    public string? ImplantPlatform { get; set; }

    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal TotalPrice { get; set; }
    public string PricingMethod { get; set; } = "per_tooth";
    public string? Notes { get; set; }
    public int SortOrder { get; set; }

    public virtual LabOrder LabOrder { get; set; } = null!;
}
