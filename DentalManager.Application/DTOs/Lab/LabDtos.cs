namespace DentalManager.Application.DTOs.Lab;

public class LaboratoryDto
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
    public int OrdersCount { get; set; }
    public int ActiveOrdersCount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal BalanceDue { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class LaboratoryUpsertDto
{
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
}

public class LabToothDto
{
    public string Number { get; set; } = "";
    public List<string> Surfaces { get; set; } = new();
}

public class LabBridgeComponentDto
{
    public string ToothNumber { get; set; } = "";
    public string Role { get; set; } = "abutment"; // abutment | pontic
}

public class LabOrderItemDto
{
    public long Id { get; set; }
    public string ServiceCode { get; set; } = "";
    public string ServiceTitle { get; set; } = "";
    public string? Category { get; set; }
    public string? Material { get; set; }
    public string? RestorationType { get; set; }
    public string? Arch { get; set; }
    public List<LabToothDto> Teeth { get; set; } = new();
    public List<LabBridgeComponentDto> BridgeComponents { get; set; } = new();
    public string? ShadeGuide { get; set; }
    public string? Shade { get; set; }
    public string? StumpShade { get; set; }
    public string? Margin { get; set; }
    public string? Occlusion { get; set; }
    public string? Thickness { get; set; }
    public string? SurfaceFinish { get; set; }
    public string? PonticDesign { get; set; }
    public string? ContactType { get; set; }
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
}

public class LabOrderItemUpsertDto
{
    public string ServiceCode { get; set; } = "";
    public string ServiceTitle { get; set; } = "";
    public string? Category { get; set; }
    public string? Material { get; set; }
    public string? RestorationType { get; set; }
    public string? Arch { get; set; }
    public List<LabToothDto> Teeth { get; set; } = new();
    public List<LabBridgeComponentDto> BridgeComponents { get; set; } = new();
    public string? ShadeGuide { get; set; }
    public string? Shade { get; set; }
    public string? StumpShade { get; set; }
    public string? Margin { get; set; }
    public string? Occlusion { get; set; }
    public string? Thickness { get; set; }
    public string? SurfaceFinish { get; set; }
    public string? PonticDesign { get; set; }
    public string? ContactType { get; set; }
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
}

public class LabOrderDto
{
    public long Id { get; set; }
    public string OrderNumber { get; set; } = "";

    public long PatientId { get; set; }
    public string PatientName { get; set; } = "";
    public string PatientFileNo { get; set; } = "";
    public string? PatientNationalCode { get; set; }
    public string? PatientPhone { get; set; }

    public long DoctorId { get; set; }
    public string DoctorName { get; set; } = "";
    public string? DoctorSpecialty { get; set; }
    public string? DoctorMedicalCode { get; set; }

    public long LaboratoryId { get; set; }
    public string LaboratoryName { get; set; } = "";
    public string? LaboratoryOwnerName { get; set; }
    public string? LaboratoryPhone { get; set; }
    public string? LaboratoryMobile { get; set; }
    public string? LaboratoryAddress { get; set; }

    public string OrderDate { get; set; } = "";
    public string DueDate { get; set; } = "";
    public string? DueTime { get; set; }
    public int? EstimatedTurnaroundDays { get; set; }
    public string? TryInDate { get; set; }
    public DateTime? SentAt { get; set; }
    public DateTime? ReadyAt { get; set; }
    public DateTime? DeliveredAt { get; set; }

    public short Status { get; set; }
    public string StatusLabel { get; set; } = "";
    public bool IsReady { get; set; }
    public bool IsOverdue { get; set; }
    public bool IsDueToday { get; set; }
    public string Priority { get; set; } = "normal";
    public string CaseType { get; set; } = "new";

    public string? ImpressionType { get; set; }
    public List<string> EnclosedItems { get; set; } = new();
    public string? EnclosureNotes { get; set; }
    public bool HasDigitalFiles { get; set; }
    public string? DigitalFileLink { get; set; }

    public bool IsRemake { get; set; }
    public long? OriginalOrderId { get; set; }
    public string? OriginalOrderNumber { get; set; }
    public string? RemakeReason { get; set; }

    public string? Notes { get; set; }
    public string? LabNotes { get; set; }

    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public string PaymentStatus { get; set; } = "unpaid";
    public string? PaymentMethod { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public List<LabOrderItemDto> Items { get; set; } = new();
}

public class LabOrderUpsertDto
{
    public long PatientId { get; set; }
    public long DoctorId { get; set; }
    public long LaboratoryId { get; set; }

    public string OrderDate { get; set; } = "";
    public string DueDate { get; set; } = "";
    public string? DueTime { get; set; }
    public int? EstimatedTurnaroundDays { get; set; }
    public string? TryInDate { get; set; }
    public short? Status { get; set; }
    public string Priority { get; set; } = "normal";
    public string CaseType { get; set; } = "new";

    public string? ImpressionType { get; set; }
    public List<string> EnclosedItems { get; set; } = new();
    public string? EnclosureNotes { get; set; }
    public bool HasDigitalFiles { get; set; }
    public string? DigitalFileLink { get; set; }

    public bool IsRemake { get; set; }
    public long? OriginalOrderId { get; set; }
    public string? RemakeReason { get; set; }

    public string? Notes { get; set; }
    public string? LabNotes { get; set; }

    public decimal? ManualTotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public string? PaymentMethod { get; set; }

    public List<LabOrderItemUpsertDto> Items { get; set; } = new();
}

public class LabOrderStatusUpdateDto
{
    public short Status { get; set; }
    public string? LabNotes { get; set; }
    public string? DueDate { get; set; }
    public string? DueTime { get; set; }
    public string? TryInDate { get; set; }
}

public class LabOrderQueryDto
{
    public string? Search { get; set; }
    public string? PatientName { get; set; }
    public long? PatientId { get; set; }
    public string? LabName { get; set; }
    public string? OwnerName { get; set; }
    public long? LaboratoryId { get; set; }
    public long? DoctorId { get; set; }
    public short? Status { get; set; }
    public string? ReadyState { get; set; } // all | ready | not_ready | overdue | due_today | delivered
    public string? Priority { get; set; }
    public string? FromDate { get; set; }   // orderDate from (Jalali or Gregorian)
    public string? ToDate { get; set; }     // orderDate to
    public string? DueFromDate { get; set; }
    public string? DueToDate { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class LabOrderListResultDto
{
    public List<LabOrderDto> Items { get; set; } = new();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }

    // KPI summary (global)
    public int TotalOrdersCount { get; set; }
    public int InProgressCount { get; set; }
    public int ReadyCount { get; set; }
    public int OverdueCount { get; set; }
    public int DueTodayCount { get; set; }
    public int DeliveredCount { get; set; }
    public decimal TotalOrdersAmount { get; set; }
    public decimal TotalPaidAmount { get; set; }
    public decimal TotalUnpaidAmount { get; set; }
}

public class LabPatientPreviousOrderDto
{
    public long Id { get; set; }
    public string OrderNumber { get; set; } = "";
    public string OrderDate { get; set; } = "";
    public string ServiceSummary { get; set; } = "";
    public string LaboratoryName { get; set; } = "";
}
