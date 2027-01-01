namespace DentalManager.Application.DTOs.Equipment;

public class ClinicEquipmentDto
{
    public long Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "other";
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string? SerialNumber { get; set; }
    public string Status { get; set; } = "active";
    public string? Location { get; set; }
    public string? WarrantyUntil { get; set; }
    public string? PurchaseDate { get; set; }
    public decimal PurchasePrice { get; set; }
    public string? SupplierName { get; set; }
    public string? InvoiceNumber { get; set; }
    public string? Notes { get; set; }
    public int MovementsCount { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}

public class ClinicEquipmentUpsertDto
{
    public string? Code { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "other";
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string? SerialNumber { get; set; }
    public string Status { get; set; } = "active";
    public string? Location { get; set; }
    public string? WarrantyUntil { get; set; }
    public string? PurchaseDate { get; set; }
    public decimal PurchasePrice { get; set; }
    public string? SupplierName { get; set; }
    public string? InvoiceNumber { get; set; }
    public string? Notes { get; set; }
}

public class EquipmentMovementDto
{
    public long Id { get; set; }
    public string RecordNumber { get; set; } = "";
    public long EquipmentId { get; set; }
    public string EquipmentName { get; set; } = "";
    public string? EquipmentCode { get; set; }
    public string? EquipmentBrandModel { get; set; }
    public string? EquipmentSerial { get; set; }
    public string Type { get; set; } = "repair";
    public string Status { get; set; } = "sent";
    public string PartyName { get; set; } = "";
    public string? PartyPhone { get; set; }
    public string? HandedOverTo { get; set; }
    public string? HandedOverBy { get; set; }
    public string HandoverDate { get; set; } = "";
    public string? ExpectedReturnDate { get; set; }
    public string? ActualReturnDate { get; set; }
    public string? InvoiceNumber { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal DepositAmount { get; set; }
    public decimal FinalPaidAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public string PaymentDirection { get; set; } = "pay";
    public string? PaymentMethod { get; set; }
    public string PaymentStatus { get; set; } = "pending_quote";
    public string? IssueDescription { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class EquipmentMovementUpsertDto
{
    public long EquipmentId { get; set; }
    public string Type { get; set; } = "repair";
    public string Status { get; set; } = "sent";
    public string PartyName { get; set; } = "";
    public string? PartyPhone { get; set; }
    public string? HandedOverTo { get; set; }
    public string? HandedOverBy { get; set; }
    public string HandoverDate { get; set; } = "";
    public string? ExpectedReturnDate { get; set; }
    public string? ActualReturnDate { get; set; }
    public string? InvoiceNumber { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal DepositAmount { get; set; }
    public decimal FinalPaidAmount { get; set; }
    public string? PaymentMethod { get; set; }
    public string? IssueDescription { get; set; }
    public string? Notes { get; set; }
}

public class EquipmentMovementStatusDto
{
    public string Status { get; set; } = "received";
    public string? ActualReturnDate { get; set; }
}

public class EquipmentKpiDto
{
    public int TotalEquipments { get; set; }
    public int InRepairCount { get; set; }
    public int ActiveMovementsCount { get; set; }
    public decimal TotalPayableRemaining { get; set; }
    public decimal TotalReceivableRemaining { get; set; }
}

public class EquipmentBundleDto
{
    public List<ClinicEquipmentDto> Equipments { get; set; } = new();
    public List<EquipmentMovementDto> Movements { get; set; } = new();
    public EquipmentKpiDto Kpi { get; set; } = new();
}
