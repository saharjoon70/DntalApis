namespace DentalManager.Application.DTOs.Inventory;

public class InventoryCategoryDto
{
    public int Id { get; set; }
    public string Key { get; set; } = "";
    public string Label { get; set; } = "";
    public string Icon { get; set; } = "fa-solid fa-box";
}

public class InventorySupplierDto
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string Address { get; set; } = "";
    public string? Notes { get; set; }
    public int PurchaseCount { get; set; }
    public decimal Debt { get; set; }
    public bool IsActive { get; set; } = true;
}

public class InventorySupplierUpsertDto
{
    public string Name { get; set; } = "";
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? Notes { get; set; }
}

public class InventoryItemDto
{
    public long Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "other";
    public string Unit { get; set; } = "عدد";
    public decimal Stock { get; set; }
    public decimal MinStock { get; set; }
    public decimal UnitPrice { get; set; }
    public string ExpiryDate { get; set; } = "";
    public bool IsActive { get; set; } = true;
}

public class InventoryItemUpsertDto
{
    public string? Code { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "other";
    public string Unit { get; set; } = "عدد";
    public decimal MinStock { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal? InitialStock { get; set; }
    public string? ExpiryDate { get; set; }
}

public class InventoryEntryItemInputDto
{
    public long? InventoryItemId { get; set; }
    public string ItemName { get; set; } = "";
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string? ExpiryDate { get; set; }
}

public class InventoryEntryPaymentInputDto
{
    public string Method { get; set; } = "cash"; // cash | card | pos | cheque | credit
    public decimal Amount { get; set; }
}

public class InventoryEntryCreateDto
{
    public long? SupplierId { get; set; }
    public string Supplier { get; set; } = "";
    public string? InvoiceNumber { get; set; }
    public string Date { get; set; } = "";
    public string? Description { get; set; }
    public List<InventoryEntryPaymentInputDto> Payments { get; set; } = new();
    public List<InventoryEntryItemInputDto> Items { get; set; } = new();
}

public class InventoryEntryDto
{
    public long Id { get; set; }
    public string InvoiceNumber { get; set; } = "";
    public long? SupplierId { get; set; }
    public string Supplier { get; set; } = "";
    public string Date { get; set; } = "";
    public int ItemCount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal CreditAmount { get; set; }
    public string PaymentMethod { get; set; } = "";
    public string? Description { get; set; }
    public string RecordedBy { get; set; } = "";
}

public class InventoryExitCreateDto
{
    public long? InventoryItemId { get; set; }
    public string ItemName { get; set; } = "";
    public decimal Quantity { get; set; }
    public string Type { get; set; } = "treatment"; // treatment | general | sale | waste
    public long? PatientId { get; set; }
    public string? PatientName { get; set; }
    public string? Description { get; set; }
    public string Date { get; set; } = "";
}

public class InventoryExitDto
{
    public long Id { get; set; }
    public long InventoryItemId { get; set; }
    public string Date { get; set; } = "";
    public string ItemName { get; set; } = "";
    public decimal Quantity { get; set; }
    public string Type { get; set; } = "treatment";
    public long? PatientId { get; set; }
    public string? PatientName { get; set; }
    public string Description { get; set; } = "";
    public string RecordedBy { get; set; } = "";
}

public class InventoryStocktakingLineInputDto
{
    public long? InventoryItemId { get; set; }
    public string ItemName { get; set; } = "";
    public decimal SystemStock { get; set; }
    public decimal ActualStock { get; set; }
}

public class InventoryStocktakingCreateDto
{
    public string Responsible { get; set; } = "";
    public string Date { get; set; } = "";
    public string? Notes { get; set; }
    public List<InventoryStocktakingLineInputDto> Lines { get; set; } = new();
}

public class InventoryStocktakingLineDto
{
    public long Id { get; set; }
    public long InventoryItemId { get; set; }
    public string ItemName { get; set; } = "";
    public decimal SystemStock { get; set; }
    public decimal ActualStock { get; set; }
    public decimal Difference { get; set; }
}

public class InventoryStocktakingDto
{
    public long Id { get; set; }
    public string Date { get; set; } = "";
    public string Responsible { get; set; } = "";
    public int ItemCount { get; set; }
    public int Discrepancies { get; set; }
    public string Status { get; set; } = "done";
    public string? Notes { get; set; }
    public List<InventoryStocktakingLineDto> Lines { get; set; } = new();
}

public class InventoryBundleDto
{
    public List<InventoryCategoryDto> Categories { get; set; } = new();
    public List<InventoryItemDto> Items { get; set; } = new();
    public List<InventoryEntryDto> Entries { get; set; } = new();
    public List<InventoryExitDto> Exits { get; set; } = new();
    public List<InventoryStocktakingDto> StockTakings { get; set; } = new();
    public List<InventorySupplierDto> Suppliers { get; set; } = new();
}

public class InventoryReportRowDto
{
    public string Label { get; set; } = "";
    public string SubLabel { get; set; } = "";
    public decimal Value { get; set; }
    public string? Extra { get; set; }
}

public class InventoryReportDto
{
    public string Type { get; set; } = "";
    public string Title { get; set; } = "";
    public decimal SummaryValue { get; set; }
    public List<InventoryReportRowDto> Rows { get; set; } = new();
}
