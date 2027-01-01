using System.Globalization;
using DentalManager.Application.DTOs.Inventory;
using DentalManager.Application.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Core.Services;

public class InventoryService : IInventoryService
{
    private readonly DentalContext _ctx;

    public InventoryService(DentalContext ctx)
    {
        _ctx = ctx;
    }

    private static string GetTodayJalaliSlash()
    {
        var pc = new PersianCalendar();
        var now = DateTime.Now;
        return $"{pc.GetYear(now):0000}/{pc.GetMonth(now):00}/{pc.GetDayOfMonth(now):00}";
    }

    private static string NormalizeDate(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return GetTodayJalaliSlash();
        var clean = new string(raw.Trim().Select(ch => ch switch
        {
            >= '۰' and <= '۹' => (char)('0' + (ch - '۰')),
            >= '٠' and <= '٩' => (char)('0' + (ch - '٠')),
            '-' => '/',
            _ => ch
        }).ToArray());
        if (clean.Length > 10) clean = clean[..10];
        var parts = clean.Split('/');
        if (parts.Length == 3
            && int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var y)
            && int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var m)
            && int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var d))
        {
            try
            {
                if (y >= 1900 && y <= 2200)
                {
                    var dt = new DateTime(y, m, d);
                    var pc = new PersianCalendar();
                    return $"{pc.GetYear(dt):0000}/{pc.GetMonth(dt):00}/{pc.GetDayOfMonth(dt):00}";
                }
                return $"{y:0000}/{m:00}/{d:00}";
            }
            catch { return clean; }
        }
        return clean;
    }

    private static string PaymentMethodLabel(string method) => method switch
    {
        "cash" => "نقدی",
        "card" => "کارت به کارت",
        "pos" => "کارتخوان",
        "cheque" => "چک",
        "credit" => "نسیه",
        _ => method
    };

    private async Task<string> GenerateItemCodeAsync(string categoryKey, CancellationToken ct)
    {
        var prefix = (string.IsNullOrWhiteSpace(categoryKey) ? "MAT" : categoryKey.Trim().ToUpperInvariant());
        if (prefix.Length > 3) prefix = prefix[..3];
        prefix += "-";

        var existing = await _ctx.InventoryItems
            .AsNoTracking()
            .Where(i => i.Code.StartsWith(prefix))
            .Select(i => i.Code)
            .ToListAsync(ct);

        var maxSeq = 0;
        foreach (var c in existing)
        {
            var suffix = c[prefix.Length..];
            if (int.TryParse(suffix, NumberStyles.Integer, CultureInfo.InvariantCulture, out var seq) && seq > maxSeq)
                maxSeq = seq;
        }
        return $"{prefix}{maxSeq + 1:000}";
    }

    // ═══════════════════ Bundle ═══════════════════

    public async Task<InventoryBundleDto> GetBundleAsync(CancellationToken ct = default)
    {
        var categories = await _ctx.InventoryCategories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.SortOrder)
            .Select(c => new InventoryCategoryDto
            {
                Id = c.Id,
                Key = c.Key,
                Label = c.Label,
                Icon = c.Icon
            })
            .ToListAsync(ct);

        var items = await _ctx.InventoryItems
            .AsNoTracking()
            .Where(i => i.IsActive)
            .OrderBy(i => i.Name)
            .Select(i => new InventoryItemDto
            {
                Id = i.Id,
                Code = i.Code,
                Name = i.Name,
                Category = i.CategoryKey,
                Unit = i.Unit,
                Stock = i.Stock,
                MinStock = i.MinStock,
                UnitPrice = i.UnitPrice,
                ExpiryDate = i.ExpiryDate ?? "",
                IsActive = i.IsActive
            })
            .ToListAsync(ct);

        var entries = await _ctx.InventoryEntries
            .AsNoTracking()
            .OrderByDescending(e => e.CreatedAt)
            .Take(200)
            .Select(e => new InventoryEntryDto
            {
                Id = e.Id,
                InvoiceNumber = e.InvoiceNumber,
                SupplierId = e.SupplierId,
                Supplier = e.SupplierName,
                Date = e.Date,
                ItemCount = e.ItemCount,
                TotalAmount = e.TotalAmount,
                PaidAmount = e.PaidAmount,
                CreditAmount = e.CreditAmount,
                PaymentMethod = e.PaymentSummary ?? "",
                Description = e.Description,
                RecordedBy = e.RecordedBy ?? ""
            })
            .ToListAsync(ct);

        var exits = await _ctx.InventoryExits
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .Take(200)
            .Select(x => new InventoryExitDto
            {
                Id = x.Id,
                InventoryItemId = x.InventoryItemId,
                Date = x.Date,
                ItemName = x.ItemName,
                Quantity = x.Quantity,
                Type = x.Type,
                PatientId = x.PatientFolderId,
                PatientName = x.PatientName,
                Description = x.Description ?? "",
                RecordedBy = x.RecordedBy ?? ""
            })
            .ToListAsync(ct);

        var stockTakings = await _ctx.InventoryStocktakings
            .AsNoTracking()
            .OrderByDescending(s => s.CreatedAt)
            .Take(50)
            .Select(s => new InventoryStocktakingDto
            {
                Id = s.Id,
                Date = s.Date,
                Responsible = s.Responsible,
                ItemCount = s.ItemCount,
                Discrepancies = s.Discrepancies,
                Status = s.Status,
                Notes = s.Notes
            })
            .ToListAsync(ct);

        var suppliers = await _ctx.InventorySuppliers
            .AsNoTracking()
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .Select(s => new InventorySupplierDto
            {
                Id = s.Id,
                Name = s.Name,
                Phone = s.Phone ?? "",
                Email = s.Email ?? "",
                Address = s.Address ?? "",
                Notes = s.Notes,
                PurchaseCount = s.Entries.Count,
                Debt = s.Debt,
                IsActive = s.IsActive
            })
            .ToListAsync(ct);

        return new InventoryBundleDto
        {
            Categories = categories,
            Items = items,
            Entries = entries,
            Exits = exits,
            StockTakings = stockTakings,
            Suppliers = suppliers
        };
    }

    // ═══════════════════ Items ═══════════════════

    public async Task<InventoryItemDto> CreateItemAsync(InventoryItemUpsertDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new InvalidOperationException("نام کالا الزامی است.");

        var catKey = string.IsNullOrWhiteSpace(dto.Category) ? "other" : dto.Category.Trim();
        var code = string.IsNullOrWhiteSpace(dto.Code)
            ? await GenerateItemCodeAsync(catKey, ct)
            : dto.Code.Trim().ToUpperInvariant();

        var exists = await _ctx.InventoryItems.AnyAsync(i => i.Code == code, ct);
        if (exists) code = await GenerateItemCodeAsync(catKey, ct);

        var entity = new InventoryItem
        {
            Code = code,
            Name = dto.Name.Trim(),
            CategoryKey = catKey,
            Unit = string.IsNullOrWhiteSpace(dto.Unit) ? "عدد" : dto.Unit.Trim(),
            Stock = Math.Max(0m, dto.InitialStock ?? 0m),
            MinStock = Math.Max(0m, dto.MinStock),
            UnitPrice = Math.Max(0m, dto.UnitPrice),
            ExpiryDate = string.IsNullOrWhiteSpace(dto.ExpiryDate) ? null : NormalizeDate(dto.ExpiryDate),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _ctx.InventoryItems.Add(entity);
        await _ctx.SaveChangesAsync(ct);

        return new InventoryItemDto
        {
            Id = entity.Id,
            Code = entity.Code,
            Name = entity.Name,
            Category = entity.CategoryKey,
            Unit = entity.Unit,
            Stock = entity.Stock,
            MinStock = entity.MinStock,
            UnitPrice = entity.UnitPrice,
            ExpiryDate = entity.ExpiryDate ?? "",
            IsActive = entity.IsActive
        };
    }

    public async Task<InventoryItemDto?> UpdateItemAsync(long id, InventoryItemUpsertDto dto, CancellationToken ct = default)
    {
        var entity = await _ctx.InventoryItems.FirstOrDefaultAsync(i => i.Id == id, ct);
        if (entity is null) return null;

        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new InvalidOperationException("نام کالا الزامی است.");

        entity.Name = dto.Name.Trim();
        entity.CategoryKey = string.IsNullOrWhiteSpace(dto.Category) ? entity.CategoryKey : dto.Category.Trim();
        entity.Unit = string.IsNullOrWhiteSpace(dto.Unit) ? entity.Unit : dto.Unit.Trim();
        entity.MinStock = Math.Max(0m, dto.MinStock);
        entity.UnitPrice = Math.Max(0m, dto.UnitPrice);
        entity.ExpiryDate = string.IsNullOrWhiteSpace(dto.ExpiryDate) ? null : NormalizeDate(dto.ExpiryDate);
        entity.UpdatedAt = DateTime.UtcNow;

        await _ctx.SaveChangesAsync(ct);

        return new InventoryItemDto
        {
            Id = entity.Id,
            Code = entity.Code,
            Name = entity.Name,
            Category = entity.CategoryKey,
            Unit = entity.Unit,
            Stock = entity.Stock,
            MinStock = entity.MinStock,
            UnitPrice = entity.UnitPrice,
            ExpiryDate = entity.ExpiryDate ?? "",
            IsActive = entity.IsActive
        };
    }

    public async Task<(bool Success, string? Error)> DeleteItemAsync(long id, CancellationToken ct = default)
    {
        var entity = await _ctx.InventoryItems.FirstOrDefaultAsync(i => i.Id == id, ct);
        if (entity is null) return (false, "کالا یافت نشد.");

        var hasHistory = await _ctx.InventoryEntryItems.AnyAsync(x => x.InventoryItemId == id, ct)
            || await _ctx.InventoryExits.AnyAsync(x => x.InventoryItemId == id, ct)
            || await _ctx.InventoryStocktakingLines.AnyAsync(x => x.InventoryItemId == id, ct);

        if (hasHistory)
        {
            // حذف نرم برای حفظ تاریخچه مالی و انبار
            entity.IsActive = false;
            entity.UpdatedAt = DateTime.UtcNow;
            await _ctx.SaveChangesAsync(ct);
            return (true, null);
        }

        _ctx.InventoryItems.Remove(entity);
        await _ctx.SaveChangesAsync(ct);
        return (true, null);
    }

    // ═══════════════════ Suppliers ═══════════════════

    public async Task<InventorySupplierDto> CreateSupplierAsync(InventorySupplierUpsertDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new InvalidOperationException("نام تأمین‌کننده الزامی است.");

        var entity = new InventorySupplier
        {
            Name = dto.Name.Trim(),
            Phone = dto.Phone?.Trim(),
            Email = dto.Email?.Trim(),
            Address = dto.Address?.Trim(),
            Notes = dto.Notes?.Trim(),
            Debt = 0m,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _ctx.InventorySuppliers.Add(entity);
        await _ctx.SaveChangesAsync(ct);

        return new InventorySupplierDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Phone = entity.Phone ?? "",
            Email = entity.Email ?? "",
            Address = entity.Address ?? "",
            Notes = entity.Notes,
            PurchaseCount = 0,
            Debt = 0m,
            IsActive = true
        };
    }

    public async Task<InventorySupplierDto?> UpdateSupplierAsync(long id, InventorySupplierUpsertDto dto, CancellationToken ct = default)
    {
        var entity = await _ctx.InventorySuppliers.FirstOrDefaultAsync(s => s.Id == id, ct);
        if (entity is null) return null;

        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new InvalidOperationException("نام تأمین‌کننده الزامی است.");

        entity.Name = dto.Name.Trim();
        entity.Phone = dto.Phone?.Trim();
        entity.Email = dto.Email?.Trim();
        entity.Address = dto.Address?.Trim();
        entity.Notes = dto.Notes?.Trim();
        entity.UpdatedAt = DateTime.UtcNow;

        await _ctx.SaveChangesAsync(ct);

        var purchaseCount = await _ctx.InventoryEntries.CountAsync(e => e.SupplierId == id, ct);
        return new InventorySupplierDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Phone = entity.Phone ?? "",
            Email = entity.Email ?? "",
            Address = entity.Address ?? "",
            Notes = entity.Notes,
            PurchaseCount = purchaseCount,
            Debt = entity.Debt,
            IsActive = entity.IsActive
        };
    }

    public async Task<(bool Success, string? Error)> DeleteSupplierAsync(long id, CancellationToken ct = default)
    {
        var entity = await _ctx.InventorySuppliers.FirstOrDefaultAsync(s => s.Id == id, ct);
        if (entity is null) return (false, "تأمین‌کننده یافت نشد.");

        var hasEntries = await _ctx.InventoryEntries.AnyAsync(e => e.SupplierId == id, ct);
        if (hasEntries)
        {
            entity.IsActive = false;
            entity.UpdatedAt = DateTime.UtcNow;
            await _ctx.SaveChangesAsync(ct);
            return (true, null);
        }

        _ctx.InventorySuppliers.Remove(entity);
        await _ctx.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<List<InventoryEntryDto>> GetSupplierHistoryAsync(long supplierId, CancellationToken ct = default)
    {
        return await _ctx.InventoryEntries
            .AsNoTracking()
            .Where(e => e.SupplierId == supplierId)
            .OrderByDescending(e => e.CreatedAt)
            .Select(e => new InventoryEntryDto
            {
                Id = e.Id,
                InvoiceNumber = e.InvoiceNumber,
                SupplierId = e.SupplierId,
                Supplier = e.SupplierName,
                Date = e.Date,
                ItemCount = e.ItemCount,
                TotalAmount = e.TotalAmount,
                PaidAmount = e.PaidAmount,
                CreditAmount = e.CreditAmount,
                PaymentMethod = e.PaymentSummary ?? "",
                Description = e.Description,
                RecordedBy = e.RecordedBy ?? ""
            })
            .ToListAsync(ct);
    }

    // ═══════════════════ Stock-In (Entry) ═══════════════════

    public async Task<InventoryEntryDto> CreateEntryAsync(
        InventoryEntryCreateDto dto,
        string? userId,
        string? userName,
        CancellationToken ct = default)
    {
        var validLines = dto.Items.Where(l => (!string.IsNullOrWhiteSpace(l.ItemName) || l.InventoryItemId.HasValue) && l.Quantity > 0).ToList();
        if (validLines.Count == 0)
            throw new InvalidOperationException("حداقل یک قلم کالا با تعداد معتبر وارد کنید.");

        await using var tx = await _ctx.Database.BeginTransactionAsync(ct);

        InventorySupplier? supplier = null;
        if (dto.SupplierId.HasValue)
            supplier = await _ctx.InventorySuppliers.FirstOrDefaultAsync(s => s.Id == dto.SupplierId.Value, ct);
        else if (!string.IsNullOrWhiteSpace(dto.Supplier))
            supplier = await _ctx.InventorySuppliers.FirstOrDefaultAsync(s => s.Name == dto.Supplier.Trim(), ct);

        var activeItems = await _ctx.InventoryItems.ToListAsync(ct);
        var byId = activeItems.ToDictionary(i => i.Id);
        var byName = activeItems.GroupBy(i => i.Name.Trim()).ToDictionary(g => g.Key, g => g.First());

        var entry = new InventoryEntry
        {
            InvoiceNumber = string.IsNullOrWhiteSpace(dto.InvoiceNumber)
                ? $"INV-{DateTime.Now:yyMMddHHmmss}"
                : dto.InvoiceNumber.Trim(),
            SupplierId = supplier?.Id,
            SupplierName = supplier?.Name ?? (string.IsNullOrWhiteSpace(dto.Supplier) ? "نامشخص" : dto.Supplier.Trim()),
            Date = NormalizeDate(dto.Date),
            Description = dto.Description?.Trim(),
            RecordedBy = string.IsNullOrWhiteSpace(userName) ? "کاربر سیستم" : userName.Trim(),
            RecordedByUserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        decimal totalAmount = 0m;
        foreach (var line in validLines)
        {
            InventoryItem? item = null;
            if (line.InventoryItemId.HasValue && byId.TryGetValue(line.InventoryItemId.Value, out var foundById))
                item = foundById;
            else if (!string.IsNullOrWhiteSpace(line.ItemName) && byName.TryGetValue(line.ItemName.Trim(), out var foundByName))
                item = foundByName;

            if (item is null)
                throw new InvalidOperationException($"کالای «{line.ItemName}» در انبار یافت نشد.");

            var unitPrice = line.UnitPrice > 0 ? line.UnitPrice : item.UnitPrice;
            var lineTotal = line.Quantity * unitPrice;
            totalAmount += lineTotal;

            item.Stock += line.Quantity;
            if (line.UnitPrice > 0) item.UnitPrice = line.UnitPrice;
            if (!string.IsNullOrWhiteSpace(line.ExpiryDate))
                item.ExpiryDate = NormalizeDate(line.ExpiryDate);
            item.UpdatedAt = DateTime.UtcNow;

            entry.Items.Add(new InventoryEntryItem
            {
                InventoryItemId = item.Id,
                ItemName = item.Name,
                Quantity = line.Quantity,
                UnitPrice = unitPrice,
                TotalPrice = lineTotal,
                ExpiryDate = string.IsNullOrWhiteSpace(line.ExpiryDate) ? null : NormalizeDate(line.ExpiryDate)
            });
        }

        var validPayments = dto.Payments.Where(p => p.Amount > 0).ToList();
        decimal creditAmount = 0m;
        decimal paidAmount = 0m;
        var summaryParts = new List<string>();
        foreach (var p in validPayments)
        {
            var m = string.IsNullOrWhiteSpace(p.Method) ? "cash" : p.Method.Trim().ToLowerInvariant();
            entry.Payments.Add(new InventoryEntryPayment { Method = m, Amount = p.Amount });
            if (m == "credit") creditAmount += p.Amount;
            else paidAmount += p.Amount;
            summaryParts.Add($"{PaymentMethodLabel(m)}: {p.Amount:N0}");
        }

        entry.ItemCount = entry.Items.Count;
        entry.TotalAmount = totalAmount;
        entry.PaidAmount = paidAmount;
        entry.CreditAmount = creditAmount;
        entry.PaymentSummary = summaryParts.Count > 0 ? string.Join(" + ", summaryParts) : "ثبت‌نشده";

        if (supplier != null && creditAmount > 0)
        {
            supplier.Debt += creditAmount;
            supplier.UpdatedAt = DateTime.UtcNow;
        }

        _ctx.InventoryEntries.Add(entry);
        await _ctx.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return new InventoryEntryDto
        {
            Id = entry.Id,
            InvoiceNumber = entry.InvoiceNumber,
            SupplierId = entry.SupplierId,
            Supplier = entry.SupplierName,
            Date = entry.Date,
            ItemCount = entry.ItemCount,
            TotalAmount = entry.TotalAmount,
            PaidAmount = entry.PaidAmount,
            CreditAmount = entry.CreditAmount,
            PaymentMethod = entry.PaymentSummary ?? "",
            Description = entry.Description,
            RecordedBy = entry.RecordedBy ?? ""
        };
    }

    // ═══════════════════ Stock-Out (Exit) ═══════════════════

    public async Task<InventoryExitDto> CreateExitAsync(
        InventoryExitCreateDto dto,
        string? userId,
        string? userName,
        CancellationToken ct = default)
    {
        if (dto.Quantity <= 0)
            throw new InvalidOperationException("تعداد خروج باید بزرگ‌تر از صفر باشد.");

        InventoryItem? item = null;
        if (dto.InventoryItemId.HasValue)
            item = await _ctx.InventoryItems.FirstOrDefaultAsync(i => i.Id == dto.InventoryItemId.Value, ct);
        else if (!string.IsNullOrWhiteSpace(dto.ItemName))
            item = await _ctx.InventoryItems.FirstOrDefaultAsync(i => i.IsActive && i.Name == dto.ItemName.Trim(), ct);

        if (item is null)
            throw new InvalidOperationException("کالای انتخاب‌شده یافت نشد.");

        if (item.Stock < dto.Quantity)
            throw new InvalidOperationException($"موجودی کافی نیست (موجودی فعلی «{item.Name}»: {item.Stock:0.##} {item.Unit}).");

        string? patientName = dto.PatientName?.Trim();
        long? patientId = dto.PatientId;
        if (patientId.HasValue)
        {
            var pf = await _ctx.PatientFolders
                .AsNoTracking()
                .Where(p => p.Id == patientId.Value)
                .Select(p => new { p.FirstName, p.LastName })
                .FirstOrDefaultAsync(ct);
            if (pf != null) patientName = $"{pf.FirstName} {pf.LastName}".Trim();
            else patientId = null;
        }

        var type = string.IsNullOrWhiteSpace(dto.Type) ? "treatment" : dto.Type.Trim();
        var desc = dto.Description?.Trim() ?? "";
        if (type == "treatment" && !string.IsNullOrWhiteSpace(patientName) && !desc.Contains(patientName))
            desc = string.IsNullOrWhiteSpace(desc) ? $"بیمار: {patientName}" : $"بیمار: {patientName} — {desc}";

        await using var tx = await _ctx.Database.BeginTransactionAsync(ct);

        item.Stock -= dto.Quantity;
        item.UpdatedAt = DateTime.UtcNow;

        var entity = new InventoryExit
        {
            InventoryItemId = item.Id,
            ItemName = item.Name,
            Date = NormalizeDate(dto.Date),
            Quantity = dto.Quantity,
            Type = type,
            PatientFolderId = patientId,
            PatientName = patientName,
            Description = desc,
            RecordedBy = string.IsNullOrWhiteSpace(userName) ? "کاربر سیستم" : userName.Trim(),
            RecordedByUserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _ctx.InventoryExits.Add(entity);
        await _ctx.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return new InventoryExitDto
        {
            Id = entity.Id,
            InventoryItemId = entity.InventoryItemId,
            Date = entity.Date,
            ItemName = entity.ItemName,
            Quantity = entity.Quantity,
            Type = entity.Type,
            PatientId = entity.PatientFolderId,
            PatientName = entity.PatientName,
            Description = entity.Description ?? "",
            RecordedBy = entity.RecordedBy ?? ""
        };
    }

    // ═══════════════════ Stocktaking ═══════════════════

    public async Task<InventoryStocktakingDto> CreateStocktakingAsync(
        InventoryStocktakingCreateDto dto,
        string? userId,
        CancellationToken ct = default)
    {
        if (dto.Lines == null || dto.Lines.Count == 0)
            throw new InvalidOperationException("لیست اقلام انبارگردانی خالی است.");

        await using var tx = await _ctx.Database.BeginTransactionAsync(ct);

        var allItems = await _ctx.InventoryItems.ToListAsync(ct);
        var byId = allItems.ToDictionary(i => i.Id);
        var byName = allItems.GroupBy(i => i.Name.Trim()).ToDictionary(g => g.Key, g => g.First());

        var header = new InventoryStocktaking
        {
            Date = NormalizeDate(dto.Date),
            Responsible = string.IsNullOrWhiteSpace(dto.Responsible) ? "نامشخص" : dto.Responsible.Trim(),
            Status = "done",
            Notes = dto.Notes?.Trim(),
            RecordedByUserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        var discrepancies = 0;
        foreach (var l in dto.Lines)
        {
            InventoryItem? item = null;
            if (l.InventoryItemId.HasValue && byId.TryGetValue(l.InventoryItemId.Value, out var f1))
                item = f1;
            else if (!string.IsNullOrWhiteSpace(l.ItemName) && byName.TryGetValue(l.ItemName.Trim(), out var f2))
                item = f2;

            if (item is null) continue;

            var sys = item.Stock;
            var actual = Math.Max(0m, l.ActualStock);
            var diff = actual - sys;
            if (diff != 0m)
            {
                discrepancies++;
                item.Stock = actual;
                item.UpdatedAt = DateTime.UtcNow;
            }

            header.Lines.Add(new InventoryStocktakingLine
            {
                InventoryItemId = item.Id,
                ItemName = item.Name,
                SystemStock = sys,
                ActualStock = actual,
                Difference = diff
            });
        }

        header.ItemCount = header.Lines.Count;
        header.Discrepancies = discrepancies;

        _ctx.InventoryStocktakings.Add(header);
        await _ctx.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return new InventoryStocktakingDto
        {
            Id = header.Id,
            Date = header.Date,
            Responsible = header.Responsible,
            ItemCount = header.ItemCount,
            Discrepancies = header.Discrepancies,
            Status = header.Status,
            Notes = header.Notes,
            Lines = header.Lines.Select(x => new InventoryStocktakingLineDto
            {
                Id = x.Id,
                InventoryItemId = x.InventoryItemId,
                ItemName = x.ItemName,
                SystemStock = x.SystemStock,
                ActualStock = x.ActualStock,
                Difference = x.Difference
            }).ToList()
        };
    }

    public async Task<InventoryStocktakingDto?> GetStocktakingByIdAsync(long id, CancellationToken ct = default)
    {
        var s = await _ctx.InventoryStocktakings
            .AsNoTracking()
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (s is null) return null;

        return new InventoryStocktakingDto
        {
            Id = s.Id,
            Date = s.Date,
            Responsible = s.Responsible,
            ItemCount = s.ItemCount,
            Discrepancies = s.Discrepancies,
            Status = s.Status,
            Notes = s.Notes,
            Lines = s.Lines.Select(x => new InventoryStocktakingLineDto
            {
                Id = x.Id,
                InventoryItemId = x.InventoryItemId,
                ItemName = x.ItemName,
                SystemStock = x.SystemStock,
                ActualStock = x.ActualStock,
                Difference = x.Difference
            }).ToList()
        };
    }

    // ═══════════════════ Reports ═══════════════════

    public async Task<InventoryReportDto> GetReportAsync(string type, CancellationToken ct = default)
    {
        var t = (type ?? "value").Trim().ToLowerInvariant();
        switch (t)
        {
            case "value":
            {
                var items = await _ctx.InventoryItems.AsNoTracking().Where(i => i.IsActive).ToListAsync(ct);
                var rows = items
                    .Select(i => new InventoryReportRowDto
                    {
                        Label = i.Name,
                        SubLabel = $"{i.Code} — {i.Stock:0.##} {i.Unit}",
                        Value = i.Stock * i.UnitPrice,
                        Extra = $"قیمت واحد: {i.UnitPrice:N0}"
                    })
                    .OrderByDescending(r => r.Value)
                    .ToList();
                return new InventoryReportDto { Type = t, Title = "موجودی ارزش‌گذاری‌شده", SummaryValue = rows.Sum(r => r.Value), Rows = rows };
            }
            case "top-items":
            case "consumption":
            {
                var exits = await _ctx.InventoryExits.AsNoTracking().ToListAsync(ct);
                var rows = exits
                    .GroupBy(e => e.ItemName)
                    .Select(g => new InventoryReportRowDto
                    {
                        Label = g.Key,
                        SubLabel = $"{g.Count()} تراکنش خروج",
                        Value = g.Sum(x => x.Quantity)
                    })
                    .OrderByDescending(r => r.Value)
                    .Take(25)
                    .ToList();
                return new InventoryReportDto { Type = t, Title = t == "top-items" ? "پرمصرف‌ترین اقلام" : "گزارش مصرف اقلام", SummaryValue = rows.Sum(r => r.Value), Rows = rows };
            }
            case "low-items":
            {
                var items = await _ctx.InventoryItems.AsNoTracking().Where(i => i.IsActive && i.Stock <= i.MinStock).ToListAsync(ct);
                var rows = items
                    .OrderBy(i => i.Stock)
                    .Select(i => new InventoryReportRowDto
                    {
                        Label = i.Name,
                        SubLabel = $"حداقل مجاز: {i.MinStock:0.##} {i.Unit}",
                        Value = i.Stock,
                        Extra = i.Stock <= 0 ? "تمام‌شده" : "رو به اتمام"
                    })
                    .ToList();
                return new InventoryReportDto { Type = t, Title = "اقلام رو به اتمام و تمام‌شده", SummaryValue = rows.Count, Rows = rows };
            }
            case "waste":
            {
                var waste = await _ctx.InventoryExits.AsNoTracking().Where(e => e.Type == "waste").OrderByDescending(e => e.CreatedAt).ToListAsync(ct);
                var rows = waste.Select(w => new InventoryReportRowDto
                {
                    Label = w.ItemName,
                    SubLabel = $"{w.Date} — {w.Description}",
                    Value = w.Quantity
                }).ToList();
                return new InventoryReportDto { Type = t, Title = "گزارش ضایعات", SummaryValue = rows.Sum(r => r.Value), Rows = rows };
            }
            case "expiry":
            {
                var items = await _ctx.InventoryItems.AsNoTracking()
                    .Where(i => i.IsActive && i.ExpiryDate != null && i.ExpiryDate != "")
                    .OrderBy(i => i.ExpiryDate)
                    .ToListAsync(ct);
                var rows = items.Select(i => new InventoryReportRowDto
                {
                    Label = i.Name,
                    SubLabel = $"تاریخ انقضا: {i.ExpiryDate}",
                    Value = i.Stock,
                    Extra = i.Unit
                }).ToList();
                return new InventoryReportDto { Type = t, Title = "اقلام دارای تاریخ انقضا", SummaryValue = rows.Count, Rows = rows };
            }
            case "discrepancies":
            {
                var lines = await _ctx.InventoryStocktakingLines.AsNoTracking()
                    .Where(l => l.Difference != 0)
                    .Include(l => l.Stocktaking)
                    .OrderByDescending(l => l.Stocktaking.CreatedAt)
                    .Take(50)
                    .ToListAsync(ct);
                var rows = lines.Select(l => new InventoryReportRowDto
                {
                    Label = l.ItemName,
                    SubLabel = $"{l.Stocktaking.Date} — سیستم: {l.SystemStock:0.##} / واقعی: {l.ActualStock:0.##}",
                    Value = l.Difference
                }).ToList();
                return new InventoryReportDto { Type = t, Title = "گزارش مغایرت‌های انبارگردانی", SummaryValue = rows.Count, Rows = rows };
            }
            default:
            {
                var entriesCount = await _ctx.InventoryEntries.CountAsync(ct);
                var exitsCount = await _ctx.InventoryExits.CountAsync(ct);
                return new InventoryReportDto
                {
                    Type = t,
                    Title = "گردش کالا",
                    SummaryValue = entriesCount + exitsCount,
                    Rows = new List<InventoryReportRowDto>
                    {
                        new() { Label = "تعداد رسیدهای ورود", Value = entriesCount },
                        new() { Label = "تعداد حواله‌های خروج", Value = exitsCount }
                    }
                };
            }
        }
    }
}
