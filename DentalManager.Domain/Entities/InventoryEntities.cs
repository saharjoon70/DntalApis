namespace DentalManager.Domain.Entities;

public class InventoryCategory
{
    public int Id { get; set; }
    public string Key { get; set; } = "";
    public string Label { get; set; } = "";
    public string Icon { get; set; } = "fa-solid fa-box";
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public class InventorySupplier
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? Notes { get; set; }
    public decimal Debt { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<InventoryEntry> Entries { get; set; } = new List<InventoryEntry>();
}

public class InventoryItem
{
    public long Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string CategoryKey { get; set; } = "other";
    public string Unit { get; set; } = "عدد";
    public decimal Stock { get; set; }
    public decimal MinStock { get; set; }
    public decimal UnitPrice { get; set; }
    public string? ExpiryDate { get; set; } // شمسی yyyy/MM/dd یا yyyy-MM-dd
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<InventoryEntryItem> EntryItems { get; set; } = new List<InventoryEntryItem>();
    public virtual ICollection<InventoryExit> Exits { get; set; } = new List<InventoryExit>();
    public virtual ICollection<InventoryStocktakingLine> StocktakingLines { get; set; } = new List<InventoryStocktakingLine>();
}

public class InventoryEntry
{
    public long Id { get; set; }
    public string InvoiceNumber { get; set; } = "";
    public long? SupplierId { get; set; }
    public string SupplierName { get; set; } = "";
    public string Date { get; set; } = ""; // شمسی
    public int ItemCount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal CreditAmount { get; set; }
    public string? PaymentSummary { get; set; }
    public string? Description { get; set; }
    public string? RecordedBy { get; set; }
    public string? RecordedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public virtual InventorySupplier? Supplier { get; set; }
    public virtual ICollection<InventoryEntryItem> Items { get; set; } = new List<InventoryEntryItem>();
    public virtual ICollection<InventoryEntryPayment> Payments { get; set; } = new List<InventoryEntryPayment>();
}

public class InventoryEntryItem
{
    public long Id { get; set; }
    public long EntryId { get; set; }
    public long InventoryItemId { get; set; }
    public string ItemName { get; set; } = "";
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public string? ExpiryDate { get; set; }

    public virtual InventoryEntry Entry { get; set; } = null!;
    public virtual InventoryItem InventoryItem { get; set; } = null!;
}

public class InventoryEntryPayment
{
    public long Id { get; set; }
    public long EntryId { get; set; }
    public string Method { get; set; } = "cash"; // cash | card | pos | cheque | credit
    public decimal Amount { get; set; }

    public virtual InventoryEntry Entry { get; set; } = null!;
}

public class InventoryExit
{
    public long Id { get; set; }
    public long InventoryItemId { get; set; }
    public string ItemName { get; set; } = "";
    public string Date { get; set; } = ""; // شمسی
    public decimal Quantity { get; set; }
    public string Type { get; set; } = "treatment"; // treatment | general | sale | waste
    public long? PatientFolderId { get; set; }
    public string? PatientName { get; set; }
    public string? Description { get; set; }
    public string? RecordedBy { get; set; }
    public string? RecordedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public virtual InventoryItem InventoryItem { get; set; } = null!;
    public virtual PatientFolder? PatientFolder { get; set; }
}

public class InventoryStocktaking
{
    public long Id { get; set; }
    public string Date { get; set; } = ""; // شمسی
    public string Responsible { get; set; } = "";
    public int ItemCount { get; set; }
    public int Discrepancies { get; set; }
    public string Status { get; set; } = "done";
    public string? Notes { get; set; }
    public string? RecordedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public virtual ICollection<InventoryStocktakingLine> Lines { get; set; } = new List<InventoryStocktakingLine>();
}

public class InventoryStocktakingLine
{
    public long Id { get; set; }
    public long StocktakingId { get; set; }
    public long InventoryItemId { get; set; }
    public string ItemName { get; set; } = "";
    public decimal SystemStock { get; set; }
    public decimal ActualStock { get; set; }
    public decimal Difference { get; set; }

    public virtual InventoryStocktaking Stocktaking { get; set; } = null!;
    public virtual InventoryItem InventoryItem { get; set; } = null!;
}
