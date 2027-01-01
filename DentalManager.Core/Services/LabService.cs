using System.Globalization;
using System.Text.Json;
using DentalManager.Application.DTOs.Lab;
using DentalManager.Application.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Core.Services;

public class LabService : ILabService
{
    private readonly DentalContext _ctx;
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    public LabService(DentalContext ctx)
    {
        _ctx = ctx;
    }

    // ═══════════════════ Helpers ═══════════════════

    private static string GetTodayJalaliDash()
    {
        var pc = new PersianCalendar();
        var now = DateTime.Now;
        return $"{pc.GetYear(now):0000}-{pc.GetMonth(now):00}-{pc.GetDayOfMonth(now):00}";
    }

    private static string NormalizeSearch(string? raw)
        => string.IsNullOrWhiteSpace(raw) ? "" : raw.Trim().Replace("ي", "ی").Replace("ك", "ک");

    private static string NormalizeJalaliDate(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return "";
        var clean = new string(raw.Trim().Select(ch => ch switch
        {
            >= '۰' and <= '۹' => (char)('0' + (ch - '۰')),
            >= '٠' and <= '٩' => (char)('0' + (ch - '٠')),
            '/' => '-',
            _ => ch
        }).ToArray());

        if (clean.Length > 10)
            clean = clean[..10];

        var parts = clean.Split('-');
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
                    return $"{pc.GetYear(dt):0000}-{pc.GetMonth(dt):00}-{pc.GetDayOfMonth(dt):00}";
                }
                return $"{y:0000}-{m:00}-{d:00}";
            }
            catch
            {
                return clean;
            }
        }
        return clean;
    }

    private static string GetStatusLabel(short status) => status switch
    {
        LabOrderStatus.Registered => "ثبت در مطب (ارسال‌نشده)",
        LabOrderStatus.Sent => "ارسال‌شده به لابراتوار",
        LabOrderStatus.InProgress => "نزد لابراتوار (پیگیری)",
        LabOrderStatus.TryIn => "مرحله پرو در مطب",
        LabOrderStatus.Ready => "رسیده به مطب (آماده بیمار)",
        LabOrderStatus.Delivered => "تحویل به بیمار",
        LabOrderStatus.NeedsRevision => "برگشتی برای اصلاح",
        LabOrderStatus.Cancelled => "لغو شده",
        _ => "نامشخص"
    };

    private static (decimal Total, decimal Discount, decimal Paid, decimal Remaining, string PaymentStatus) ComputeFinancials(
        IEnumerable<LabOrderItemUpsertDto> items,
        decimal? manualTotalAmount,
        decimal rawDiscount,
        decimal rawPaid)
    {
        var itemsSum = items.Sum(i => i.TotalPrice > 0 ? i.TotalPrice : Math.Max(0, i.UnitPrice * Math.Max(1, i.Quantity)));
        var total = manualTotalAmount.HasValue && manualTotalAmount.Value >= 0m
            ? manualTotalAmount.Value
            : itemsSum;
        var discount = Math.Clamp(rawDiscount, 0m, total);
        var payable = Math.Max(0m, total - discount);
        var paid = total <= 0m ? Math.Max(0m, rawPaid) : Math.Clamp(rawPaid, 0m, payable);
        var remaining = Math.Max(0m, payable - paid);
        var status = total <= 0m && paid <= 0m
            ? "pending_quote"
            : remaining <= 0m && payable > 0m
                ? "paid"
                : paid > 0m
                    ? "partial"
                    : "unpaid";
        return (total, discount, paid, remaining, status);
    }

    private async Task<string> GenerateOrderNumberAsync(string orderDateJalali, CancellationToken ct)
    {
        var yearPart = orderDateJalali.Length >= 4 ? orderDateJalali[..4] : GetTodayJalaliDash()[..4];
        var prefix = $"LAB-{yearPart}-";

        var existingNumbers = await _ctx.LabOrders
            .AsNoTracking()
            .Where(o => o.OrderNumber.StartsWith(prefix))
            .Select(o => o.OrderNumber)
            .ToListAsync(ct);

        var maxSeq = 0;
        foreach (var num in existingNumbers)
        {
            var suffix = num[prefix.Length..];
            if (int.TryParse(suffix, NumberStyles.Integer, CultureInfo.InvariantCulture, out var seq) && seq > maxSeq)
                maxSeq = seq;
        }

        return $"{prefix}{maxSeq + 1:0000}";
    }

    private static List<T> DeserializeList<T>(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new List<T>();
        try
        {
            return JsonSerializer.Deserialize<List<T>>(json, JsonOpts) ?? new List<T>();
        }
        catch
        {
            return new List<T>();
        }
    }

    private static LabOrderDto MapOrder(LabOrder o, string todayJalali)
    {
        var isClosed = o.Status == LabOrderStatus.Delivered || o.Status == LabOrderStatus.Cancelled;
        var isReady = o.Status == LabOrderStatus.Ready;
        var isOverdue = !isClosed && !isReady && !string.IsNullOrWhiteSpace(o.DueDate)
            && string.CompareOrdinal(o.DueDate, todayJalali) < 0;
        var isDueToday = !isClosed && !isReady && !string.IsNullOrWhiteSpace(o.DueDate)
            && string.CompareOrdinal(o.DueDate, todayJalali) == 0;

        return new LabOrderDto
        {
            Id = o.Id,
            OrderNumber = o.OrderNumber,
            PatientId = o.PatientFolderId,
            PatientName = $"{o.PatientFolder?.FirstName} {o.PatientFolder?.LastName}".Trim(),
            PatientFileNo = o.PatientFolder?.FileNo ?? "",
            PatientNationalCode = o.PatientFolder?.NationalCode,
            PatientPhone = o.PatientFolder?.Phone,
            DoctorId = o.DoctorId,
            DoctorName = $"{o.Doctor?.User?.FirstName} {o.Doctor?.User?.LastName}".Trim(),
            DoctorSpecialty = o.Doctor?.Specialty,
            DoctorMedicalCode = o.Doctor?.MedicalCode,
            LaboratoryId = o.LaboratoryId,
            LaboratoryName = o.Laboratory?.Name ?? "",
            LaboratoryOwnerName = o.Laboratory?.OwnerName,
            LaboratoryPhone = o.Laboratory?.Phone,
            LaboratoryMobile = o.Laboratory?.Mobile,
            LaboratoryAddress = o.Laboratory?.Address,
            OrderDate = o.OrderDate,
            DueDate = o.DueDate,
            DueTime = o.DueTime,
            EstimatedTurnaroundDays = o.EstimatedTurnaroundDays,
            TryInDate = o.TryInDate,
            SentAt = o.SentAt,
            ReadyAt = o.ReadyAt,
            DeliveredAt = o.DeliveredAt,
            Status = o.Status,
            StatusLabel = GetStatusLabel(o.Status),
            IsReady = isReady,
            IsOverdue = isOverdue,
            IsDueToday = isDueToday,
            Priority = o.Priority,
            CaseType = o.CaseType,
            ImpressionType = o.ImpressionType,
            EnclosedItems = DeserializeList<string>(o.EnclosedItemsJson),
            EnclosureNotes = o.EnclosureNotes,
            HasDigitalFiles = o.HasDigitalFiles,
            DigitalFileLink = o.DigitalFileLink,
            IsRemake = o.IsRemake,
            OriginalOrderId = o.OriginalOrderId,
            OriginalOrderNumber = o.OriginalOrder?.OrderNumber,
            RemakeReason = o.RemakeReason,
            Notes = o.Notes,
            LabNotes = o.LabNotes,
            TotalAmount = o.TotalAmount,
            DiscountAmount = o.DiscountAmount,
            PaidAmount = o.PaidAmount,
            RemainingAmount = o.RemainingAmount,
            PaymentStatus = o.PaymentStatus,
            PaymentMethod = o.PaymentMethod,
            CreatedAt = o.CreatedAt,
            UpdatedAt = o.UpdatedAt,
            Items = o.Items
                .OrderBy(i => i.SortOrder)
                .ThenBy(i => i.Id)
                .Select(i => new LabOrderItemDto
                {
                    Id = i.Id,
                    ServiceCode = i.ServiceCode,
                    ServiceTitle = i.ServiceTitle,
                    Category = i.Category,
                    Material = i.Material,
                    RestorationType = i.RestorationType,
                    Arch = i.Arch,
                    Teeth = DeserializeList<LabToothDto>(i.TeethJson),
                    BridgeComponents = DeserializeList<LabBridgeComponentDto>(i.BridgeComponentsJson),
                    ShadeGuide = i.ShadeGuide,
                    Shade = i.Shade,
                    StumpShade = i.StumpShade,
                    Margin = i.Margin,
                    Occlusion = i.Occlusion,
                    Thickness = i.Thickness,
                    SurfaceFinish = i.SurfaceFinish,
                    PonticDesign = i.PonticDesign,
                    ContactType = i.ContactType,
                    ImplantSystem = i.ImplantSystem,
                    ImplantConnection = i.ImplantConnection,
                    ImplantRetention = i.ImplantRetention,
                    AbutmentType = i.AbutmentType,
                    ImplantPlatform = i.ImplantPlatform,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity,
                    TotalPrice = i.TotalPrice,
                    PricingMethod = i.PricingMethod,
                    Notes = i.Notes,
                    SortOrder = i.SortOrder
                }).ToList()
        };
    }

    private static LabOrderItem BuildItemEntity(LabOrderItemUpsertDto d, int sortOrder)
    {
        var qty = Math.Max(1, d.Quantity);
        var total = d.TotalPrice > 0 ? d.TotalPrice : Math.Max(0, d.UnitPrice * qty);
        return new LabOrderItem
        {
            ServiceCode = d.ServiceCode.Trim(),
            ServiceTitle = string.IsNullOrWhiteSpace(d.ServiceTitle) ? d.ServiceCode.Trim() : d.ServiceTitle.Trim(),
            Category = d.Category?.Trim(),
            Material = d.Material?.Trim(),
            RestorationType = d.RestorationType?.Trim(),
            Arch = d.Arch?.Trim(),
            TeethJson = d.Teeth is { Count: > 0 } ? JsonSerializer.Serialize(d.Teeth, JsonOpts) : null,
            BridgeComponentsJson = d.BridgeComponents is { Count: > 0 } ? JsonSerializer.Serialize(d.BridgeComponents, JsonOpts) : null,
            ShadeGuide = d.ShadeGuide?.Trim(),
            Shade = d.Shade?.Trim(),
            StumpShade = d.StumpShade?.Trim(),
            Margin = d.Margin?.Trim(),
            Occlusion = d.Occlusion?.Trim(),
            Thickness = d.Thickness?.Trim(),
            SurfaceFinish = d.SurfaceFinish?.Trim(),
            PonticDesign = d.PonticDesign?.Trim(),
            ContactType = d.ContactType?.Trim(),
            ImplantSystem = d.ImplantSystem?.Trim(),
            ImplantConnection = d.ImplantConnection?.Trim(),
            ImplantRetention = d.ImplantRetention?.Trim(),
            AbutmentType = d.AbutmentType?.Trim(),
            ImplantPlatform = d.ImplantPlatform?.Trim(),
            UnitPrice = Math.Max(0m, d.UnitPrice),
            Quantity = qty,
            TotalPrice = total,
            PricingMethod = string.IsNullOrWhiteSpace(d.PricingMethod) ? "per_tooth" : d.PricingMethod.Trim(),
            Notes = d.Notes?.Trim(),
            SortOrder = sortOrder
        };
    }

    // ═══════════════════ Laboratories ═══════════════════

    public async Task<List<LaboratoryDto>> GetLaboratoriesAsync(
        bool includeInactive = true,
        string? search = null,
        CancellationToken ct = default)
    {
        var query = _ctx.Laboratories.AsNoTracking();
        if (!includeInactive)
            query = query.Where(l => l.IsActive);

        var term = NormalizeSearch(search);
        if (!string.IsNullOrEmpty(term))
        {
            query = query.Where(l =>
                l.Name.Contains(term) ||
                (l.OwnerName != null && l.OwnerName.Contains(term)) ||
                (l.Phone != null && l.Phone.Contains(term)) ||
                (l.Mobile != null && l.Mobile.Contains(term)) ||
                (l.Specialty != null && l.Specialty.Contains(term)));
        }

        return await query
            .OrderByDescending(l => l.IsActive)
            .ThenBy(l => l.Name)
            .Select(l => new LaboratoryDto
            {
                Id = l.Id,
                Name = l.Name,
                OwnerName = l.OwnerName,
                Phone = l.Phone,
                Mobile = l.Mobile,
                Address = l.Address,
                Email = l.Email,
                Specialty = l.Specialty,
                DefaultTurnaroundDays = l.DefaultTurnaroundDays,
                Notes = l.Notes,
                IsActive = l.IsActive,
                OrdersCount = l.Orders.Count,
                ActiveOrdersCount = l.Orders.Count(o => o.Status != LabOrderStatus.Delivered && o.Status != LabOrderStatus.Cancelled),
                TotalAmount = l.Orders.Where(o => o.Status != LabOrderStatus.Cancelled).Sum(o => (decimal?)o.TotalAmount) ?? 0m,
                PaidAmount = l.Orders.Where(o => o.Status != LabOrderStatus.Cancelled).Sum(o => (decimal?)o.PaidAmount) ?? 0m,
                BalanceDue = l.Orders.Where(o => o.Status != LabOrderStatus.Cancelled).Sum(o => (decimal?)o.RemainingAmount) ?? 0m,
                CreatedAt = l.CreatedAt
            })
            .ToListAsync(ct);
    }

    public async Task<LaboratoryDto> CreateLaboratoryAsync(LaboratoryUpsertDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new InvalidOperationException("نام لابراتوار الزامی است.");

        var entity = new Laboratory
        {
            Name = dto.Name.Trim(),
            OwnerName = dto.OwnerName?.Trim(),
            Phone = dto.Phone?.Trim(),
            Mobile = dto.Mobile?.Trim(),
            Address = dto.Address?.Trim(),
            Email = dto.Email?.Trim(),
            Specialty = dto.Specialty?.Trim(),
            DefaultTurnaroundDays = dto.DefaultTurnaroundDays > 0 ? Math.Min(dto.DefaultTurnaroundDays, 90) : 5,
            Notes = dto.Notes?.Trim(),
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        _ctx.Laboratories.Add(entity);
        await _ctx.SaveChangesAsync(ct);

        return new LaboratoryDto
        {
            Id = entity.Id,
            Name = entity.Name,
            OwnerName = entity.OwnerName,
            Phone = entity.Phone,
            Mobile = entity.Mobile,
            Address = entity.Address,
            Email = entity.Email,
            Specialty = entity.Specialty,
            DefaultTurnaroundDays = entity.DefaultTurnaroundDays,
            Notes = entity.Notes,
            IsActive = entity.IsActive,
            CreatedAt = entity.CreatedAt
        };
    }

    public async Task<LaboratoryDto?> UpdateLaboratoryAsync(long id, LaboratoryUpsertDto dto, CancellationToken ct = default)
    {
        var entity = await _ctx.Laboratories.FirstOrDefaultAsync(l => l.Id == id, ct);
        if (entity is null) return null;

        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new InvalidOperationException("نام لابراتوار الزامی است.");

        entity.Name = dto.Name.Trim();
        entity.OwnerName = dto.OwnerName?.Trim();
        entity.Phone = dto.Phone?.Trim();
        entity.Mobile = dto.Mobile?.Trim();
        entity.Address = dto.Address?.Trim();
        entity.Email = dto.Email?.Trim();
        entity.Specialty = dto.Specialty?.Trim();
        entity.DefaultTurnaroundDays = dto.DefaultTurnaroundDays > 0 ? Math.Min(dto.DefaultTurnaroundDays, 90) : 5;
        entity.Notes = dto.Notes?.Trim();
        entity.IsActive = dto.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;

        await _ctx.SaveChangesAsync(ct);

        var counts = await _ctx.LabOrders
            .AsNoTracking()
            .Where(o => o.LaboratoryId == id)
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Total = g.Count(),
                Active = g.Sum(x => x.Status != LabOrderStatus.Delivered && x.Status != LabOrderStatus.Cancelled ? 1 : 0)
            })
            .FirstOrDefaultAsync(ct);

        return new LaboratoryDto
        {
            Id = entity.Id,
            Name = entity.Name,
            OwnerName = entity.OwnerName,
            Phone = entity.Phone,
            Mobile = entity.Mobile,
            Address = entity.Address,
            Email = entity.Email,
            Specialty = entity.Specialty,
            DefaultTurnaroundDays = entity.DefaultTurnaroundDays,
            Notes = entity.Notes,
            IsActive = entity.IsActive,
            OrdersCount = counts?.Total ?? 0,
            ActiveOrdersCount = counts?.Active ?? 0,
            CreatedAt = entity.CreatedAt
        };
    }

    public async Task<(bool Success, string? Error)> DeleteLaboratoryAsync(long id, CancellationToken ct = default)
    {
        var entity = await _ctx.Laboratories.FirstOrDefaultAsync(l => l.Id == id, ct);
        if (entity is null) return (false, "لابراتوار یافت نشد.");

        var hasOrders = await _ctx.LabOrders.AnyAsync(o => o.LaboratoryId == id, ct);
        if (hasOrders)
            return (false, "این لابراتوار دارای سفارش ثبت‌شده است و قابل حذف نیست؛ می‌توانید آن را غیرفعال کنید.");

        _ctx.Laboratories.Remove(entity);
        await _ctx.SaveChangesAsync(ct);
        return (true, null);
    }

    // ═══════════════════ Orders ═══════════════════

    public async Task<LabOrderListResultDto> GetOrdersAsync(LabOrderQueryDto q, CancellationToken ct = default)
    {
        var page = Math.Max(1, q.Page);
        var pageSize = Math.Clamp(q.PageSize, 5, 100);
        var todayJalali = GetTodayJalaliDash();

        // KPIs (global, fast aggregate)
        var kpi = await _ctx.LabOrders
            .AsNoTracking()
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Total = g.Count(),
                InProgress = g.Sum(x =>
                    x.Status == LabOrderStatus.Registered ||
                    x.Status == LabOrderStatus.Sent ||
                    x.Status == LabOrderStatus.InProgress ||
                    x.Status == LabOrderStatus.TryIn ||
                    x.Status == LabOrderStatus.NeedsRevision ? 1 : 0),
                Ready = g.Sum(x => x.Status == LabOrderStatus.Ready ? 1 : 0),
                Delivered = g.Sum(x => x.Status == LabOrderStatus.Delivered ? 1 : 0),
                Overdue = g.Sum(x =>
                    x.Status != LabOrderStatus.Delivered &&
                    x.Status != LabOrderStatus.Cancelled &&
                    x.Status != LabOrderStatus.Ready &&
                    string.Compare(x.DueDate, todayJalali) < 0 ? 1 : 0),
                DueToday = g.Sum(x =>
                    x.Status != LabOrderStatus.Delivered &&
                    x.Status != LabOrderStatus.Cancelled &&
                    x.Status != LabOrderStatus.Ready &&
                    x.DueDate == todayJalali ? 1 : 0),
                TotalOrdersAmt = g.Sum(x => x.Status != LabOrderStatus.Cancelled ? (x.TotalAmount - x.DiscountAmount) : 0m),
                TotalPaidAmt = g.Sum(x => x.Status != LabOrderStatus.Cancelled ? x.PaidAmount : 0m),
                Unpaid = g.Sum(x => x.Status != LabOrderStatus.Cancelled ? x.RemainingAmount : 0m)
            })
            .FirstOrDefaultAsync(ct);

        var query = _ctx.LabOrders
            .AsNoTracking()
            .Include(o => o.PatientFolder)
            .Include(o => o.Doctor).ThenInclude(d => d.User)
            .Include(o => o.Laboratory)
            .Include(o => o.OriginalOrder)
            .Include(o => o.Items)
            .AsSplitQuery()
            .AsQueryable();

        if (q.PatientId.HasValue)
            query = query.Where(o => o.PatientFolderId == q.PatientId.Value);

        if (q.LaboratoryId.HasValue)
            query = query.Where(o => o.LaboratoryId == q.LaboratoryId.Value);

        if (q.DoctorId.HasValue)
            query = query.Where(o => o.DoctorId == q.DoctorId.Value);

        if (q.Status.HasValue)
            query = query.Where(o => o.Status == q.Status.Value);

        if (!string.IsNullOrWhiteSpace(q.Priority) && q.Priority != "all")
        {
            var pri = q.Priority.Trim().ToLowerInvariant();
            query = query.Where(o => o.Priority == pri);
        }

        if (!string.IsNullOrWhiteSpace(q.ReadyState) && q.ReadyState != "all")
        {
            var rs = q.ReadyState.Trim().ToLowerInvariant();
            query = rs switch
            {
                "ready" => query.Where(o => o.Status == LabOrderStatus.Ready),
                "not_ready" => query.Where(o =>
                    o.Status != LabOrderStatus.Ready &&
                    o.Status != LabOrderStatus.Delivered &&
                    o.Status != LabOrderStatus.Cancelled),
                "overdue" => query.Where(o =>
                    o.Status != LabOrderStatus.Ready &&
                    o.Status != LabOrderStatus.Delivered &&
                    o.Status != LabOrderStatus.Cancelled &&
                    string.Compare(o.DueDate, todayJalali) < 0),
                "due_today" => query.Where(o =>
                    o.Status != LabOrderStatus.Ready &&
                    o.Status != LabOrderStatus.Delivered &&
                    o.Status != LabOrderStatus.Cancelled &&
                    o.DueDate == todayJalali),
                "delivered" => query.Where(o => o.Status == LabOrderStatus.Delivered),
                _ => query
            };
        }

        var patientTerm = NormalizeSearch(q.PatientName);
        if (!string.IsNullOrEmpty(patientTerm))
        {
            query = query.Where(o =>
                (o.PatientFolder.FirstName + " " + o.PatientFolder.LastName).Contains(patientTerm) ||
                o.PatientFolder.FileNo.Contains(patientTerm) ||
                o.PatientFolder.Phone.Contains(patientTerm));
        }

        var labTerm = NormalizeSearch(q.LabName);
        if (!string.IsNullOrEmpty(labTerm))
            query = query.Where(o => o.Laboratory.Name.Contains(labTerm));

        var ownerTerm = NormalizeSearch(q.OwnerName);
        if (!string.IsNullOrEmpty(ownerTerm))
            query = query.Where(o => o.Laboratory.OwnerName != null && o.Laboratory.OwnerName.Contains(ownerTerm));

        var search = NormalizeSearch(q.Search);
        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(o =>
                o.OrderNumber.Contains(search) ||
                (o.PatientFolder.FirstName + " " + o.PatientFolder.LastName).Contains(search) ||
                o.PatientFolder.FileNo.Contains(search) ||
                o.PatientFolder.Phone.Contains(search) ||
                o.Laboratory.Name.Contains(search) ||
                (o.Laboratory.OwnerName != null && o.Laboratory.OwnerName.Contains(search)) ||
                (o.Notes != null && o.Notes.Contains(search)) ||
                o.Items.Any(i => i.ServiceTitle.Contains(search) || (i.Material != null && i.Material.Contains(search))));
        }

        var fromDate = NormalizeJalaliDate(q.FromDate);
        var toDate = NormalizeJalaliDate(q.ToDate);
        if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate) && string.CompareOrdinal(fromDate, toDate) > 0)
            (fromDate, toDate) = (toDate, fromDate);

        if (!string.IsNullOrEmpty(fromDate))
            query = query.Where(o => string.Compare(o.OrderDate, fromDate) >= 0);
        if (!string.IsNullOrEmpty(toDate))
            query = query.Where(o => string.Compare(o.OrderDate, toDate) <= 0);

        var dueFrom = NormalizeJalaliDate(q.DueFromDate);
        var dueTo = NormalizeJalaliDate(q.DueToDate);
        if (!string.IsNullOrEmpty(dueFrom) && !string.IsNullOrEmpty(dueTo) && string.CompareOrdinal(dueFrom, dueTo) > 0)
            (dueFrom, dueTo) = (dueTo, dueFrom);

        if (!string.IsNullOrEmpty(dueFrom))
            query = query.Where(o => string.Compare(o.DueDate, dueFrom) >= 0);
        if (!string.IsNullOrEmpty(dueTo))
            query = query.Where(o => string.Compare(o.DueDate, dueTo) <= 0);

        var total = await query.CountAsync(ct);
        var rows = await query
            .OrderByDescending(o => o.Status == LabOrderStatus.Ready)
            .ThenByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new LabOrderListResultDto
        {
            Items = rows.Select(o => MapOrder(o, todayJalali)).ToList(),
            Total = total,
            Page = page,
            PageSize = pageSize,
            TotalOrdersCount = kpi?.Total ?? 0,
            InProgressCount = kpi?.InProgress ?? 0,
            ReadyCount = kpi?.Ready ?? 0,
            OverdueCount = kpi?.Overdue ?? 0,
            DueTodayCount = kpi?.DueToday ?? 0,
            DeliveredCount = kpi?.Delivered ?? 0,
            TotalOrdersAmount = kpi?.TotalOrdersAmt ?? 0m,
            TotalPaidAmount = kpi?.TotalPaidAmt ?? 0m,
            TotalUnpaidAmount = kpi?.Unpaid ?? 0m
        };
    }

    public async Task<LabOrderDto?> GetOrderByIdAsync(long id, CancellationToken ct = default)
    {
        var order = await _ctx.LabOrders
            .AsNoTracking()
            .Include(o => o.PatientFolder)
            .Include(o => o.Doctor).ThenInclude(d => d.User)
            .Include(o => o.Laboratory)
            .Include(o => o.OriginalOrder)
            .Include(o => o.Items)
            .AsSplitQuery()
            .FirstOrDefaultAsync(o => o.Id == id, ct);

        return order is null ? null : MapOrder(order, GetTodayJalaliDash());
    }

    public async Task<List<LabPatientPreviousOrderDto>> GetPatientPreviousOrdersAsync(long patientId, CancellationToken ct = default)
    {
        var rows = await _ctx.LabOrders
            .AsNoTracking()
            .Where(o => o.PatientFolderId == patientId)
            .OrderByDescending(o => o.CreatedAt)
            .Take(20)
            .Select(o => new
            {
                o.Id,
                o.OrderNumber,
                o.OrderDate,
                LabName = o.Laboratory.Name,
                Titles = o.Items.Select(i => i.ServiceTitle).ToList()
            })
            .ToListAsync(ct);

        return rows.Select(r => new LabPatientPreviousOrderDto
        {
            Id = r.Id,
            OrderNumber = r.OrderNumber,
            OrderDate = r.OrderDate,
            LaboratoryName = r.LabName,
            ServiceSummary = r.Titles.Count > 0 ? string.Join("، ", r.Titles.Take(3)) : "—"
        }).ToList();
    }

    public async Task<LabOrderDto> CreateOrderAsync(LabOrderUpsertDto dto, string? userId, CancellationToken ct = default)
    {
        if (dto.Items == null || dto.Items.Count == 0)
            throw new InvalidOperationException("حداقل یک آیتم سفارش لابراتوار باید ثبت شود.");

        var orderDate = NormalizeJalaliDate(dto.OrderDate);
        if (string.IsNullOrWhiteSpace(orderDate))
            orderDate = GetTodayJalaliDash();

        var dueDate = NormalizeJalaliDate(dto.DueDate);
        if (string.IsNullOrWhiteSpace(dueDate))
            throw new InvalidOperationException("تاریخ آماده‌سازی / تحویل الزامی است.");

        if (string.CompareOrdinal(dueDate, orderDate) < 0)
            throw new InvalidOperationException("تاریخ تحویل نمی‌تواند قبل از تاریخ سفارش باشد.");

        var patientExists = await _ctx.PatientFolders.AnyAsync(p => p.Id == dto.PatientId, ct);
        if (!patientExists) throw new InvalidOperationException("بیمار انتخاب‌شده یافت نشد.");

        var doctorExists = await _ctx.Doctors.AnyAsync(d => d.Id == dto.DoctorId, ct);
        if (!doctorExists) throw new InvalidOperationException("پزشک انتخاب‌شده یافت نشد.");

        var labExists = await _ctx.Laboratories.AnyAsync(l => l.Id == dto.LaboratoryId, ct);
        if (!labExists) throw new InvalidOperationException("لابراتوار انتخاب‌شده یافت نشد.");

        var (total, discount, paid, remaining, payStatus) = ComputeFinancials(dto.Items, dto.ManualTotalAmount, dto.DiscountAmount, dto.PaidAmount);
        var orderNumber = await GenerateOrderNumberAsync(orderDate, ct);
        var status = dto.Status ?? LabOrderStatus.Registered;

        var entity = new LabOrder
        {
            OrderNumber = orderNumber,
            PatientFolderId = dto.PatientId,
            DoctorId = dto.DoctorId,
            LaboratoryId = dto.LaboratoryId,
            OrderDate = orderDate,
            DueDate = dueDate,
            DueTime = dto.DueTime?.Trim(),
            EstimatedTurnaroundDays = dto.EstimatedTurnaroundDays,
            TryInDate = string.IsNullOrWhiteSpace(dto.TryInDate) ? null : NormalizeJalaliDate(dto.TryInDate),
            Status = status,
            SentAt = status == LabOrderStatus.Sent ? DateTime.UtcNow : null,
            ReadyAt = status == LabOrderStatus.Ready ? DateTime.UtcNow : null,
            DeliveredAt = status == LabOrderStatus.Delivered ? DateTime.UtcNow : null,
            Priority = string.IsNullOrWhiteSpace(dto.Priority) ? "normal" : dto.Priority.Trim(),
            CaseType = dto.IsRemake ? "remake" : (string.IsNullOrWhiteSpace(dto.CaseType) ? "new" : dto.CaseType.Trim()),
            ImpressionType = dto.ImpressionType?.Trim(),
            EnclosedItemsJson = dto.EnclosedItems is { Count: > 0 } ? JsonSerializer.Serialize(dto.EnclosedItems, JsonOpts) : null,
            EnclosureNotes = dto.EnclosureNotes?.Trim(),
            HasDigitalFiles = dto.HasDigitalFiles,
            DigitalFileLink = dto.DigitalFileLink?.Trim(),
            IsRemake = dto.IsRemake,
            OriginalOrderId = dto.IsRemake ? dto.OriginalOrderId : null,
            RemakeReason = dto.IsRemake ? dto.RemakeReason?.Trim() : null,
            Notes = dto.Notes?.Trim(),
            LabNotes = dto.LabNotes?.Trim(),
            TotalAmount = total,
            DiscountAmount = discount,
            PaidAmount = paid,
            RemainingAmount = remaining,
            PaymentStatus = payStatus,
            PaymentMethod = string.IsNullOrWhiteSpace(dto.PaymentMethod) ? null : dto.PaymentMethod.Trim(),
            CreatedByUserId = userId,
            CreatedAt = DateTime.UtcNow,
            Items = dto.Items.Select((item, idx) => BuildItemEntity(item, idx)).ToList()
        };

        _ctx.LabOrders.Add(entity);
        await _ctx.SaveChangesAsync(ct);

        return (await GetOrderByIdAsync(entity.Id, ct))!;
    }

    public async Task<LabOrderDto?> UpdateOrderAsync(long id, LabOrderUpsertDto dto, CancellationToken ct = default)
    {
        var entity = await _ctx.LabOrders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

        if (entity is null) return null;

        if (dto.Items == null || dto.Items.Count == 0)
            throw new InvalidOperationException("حداقل یک آیتم سفارش لابراتوار باید ثبت شود.");

        var orderDate = NormalizeJalaliDate(dto.OrderDate);
        if (string.IsNullOrWhiteSpace(orderDate))
            orderDate = entity.OrderDate;

        var dueDate = NormalizeJalaliDate(dto.DueDate);
        if (string.IsNullOrWhiteSpace(dueDate))
            throw new InvalidOperationException("تاریخ آماده‌سازی / تحویل الزامی است.");

        if (string.CompareOrdinal(dueDate, orderDate) < 0)
            throw new InvalidOperationException("تاریخ تحویل نمی‌تواند قبل از تاریخ سفارش باشد.");

        var (total, discount, paid, remaining, payStatus) = ComputeFinancials(dto.Items, dto.ManualTotalAmount, dto.DiscountAmount, dto.PaidAmount);

        entity.PatientFolderId = dto.PatientId;
        entity.DoctorId = dto.DoctorId;
        entity.LaboratoryId = dto.LaboratoryId;
        entity.OrderDate = orderDate;
        entity.DueDate = dueDate;
        entity.DueTime = dto.DueTime?.Trim();
        entity.EstimatedTurnaroundDays = dto.EstimatedTurnaroundDays;
        entity.TryInDate = string.IsNullOrWhiteSpace(dto.TryInDate) ? null : NormalizeJalaliDate(dto.TryInDate);
        entity.Priority = string.IsNullOrWhiteSpace(dto.Priority) ? "normal" : dto.Priority.Trim();
        entity.CaseType = dto.IsRemake ? "remake" : (string.IsNullOrWhiteSpace(dto.CaseType) ? "new" : dto.CaseType.Trim());
        entity.ImpressionType = dto.ImpressionType?.Trim();
        entity.EnclosedItemsJson = dto.EnclosedItems is { Count: > 0 } ? JsonSerializer.Serialize(dto.EnclosedItems, JsonOpts) : null;
        entity.EnclosureNotes = dto.EnclosureNotes?.Trim();
        entity.HasDigitalFiles = dto.HasDigitalFiles;
        entity.DigitalFileLink = dto.DigitalFileLink?.Trim();
        entity.IsRemake = dto.IsRemake;
        entity.OriginalOrderId = dto.IsRemake ? dto.OriginalOrderId : null;
        entity.RemakeReason = dto.IsRemake ? dto.RemakeReason?.Trim() : null;
        entity.Notes = dto.Notes?.Trim();
        entity.LabNotes = dto.LabNotes?.Trim();
        entity.TotalAmount = total;
        entity.DiscountAmount = discount;
        entity.PaidAmount = paid;
        entity.RemainingAmount = remaining;
        entity.PaymentStatus = payStatus;
        entity.PaymentMethod = string.IsNullOrWhiteSpace(dto.PaymentMethod) ? null : dto.PaymentMethod.Trim();
        entity.UpdatedAt = DateTime.UtcNow;

        if (dto.Status.HasValue && dto.Status.Value != entity.Status)
        {
            ApplyStatusTimestamp(entity, dto.Status.Value);
            entity.Status = dto.Status.Value;
        }

        _ctx.LabOrderItems.RemoveRange(entity.Items);
        entity.Items = dto.Items.Select((item, idx) => BuildItemEntity(item, idx)).ToList();

        await _ctx.SaveChangesAsync(ct);
        return await GetOrderByIdAsync(entity.Id, ct);
    }

    public async Task<LabOrderDto?> UpdateOrderStatusAsync(long id, LabOrderStatusUpdateDto dto, CancellationToken ct = default)
    {
        var entity = await _ctx.LabOrders.FirstOrDefaultAsync(o => o.Id == id, ct);
        if (entity is null) return null;

        ApplyStatusTimestamp(entity, dto.Status);
        entity.Status = dto.Status;
        if (dto.LabNotes != null) entity.LabNotes = dto.LabNotes.Trim();
        if (!string.IsNullOrWhiteSpace(dto.DueDate)) entity.DueDate = NormalizeJalaliDate(dto.DueDate);
        if (dto.DueTime != null) entity.DueTime = dto.DueTime.Trim();
        if (dto.TryInDate != null) entity.TryInDate = string.IsNullOrWhiteSpace(dto.TryInDate) ? null : NormalizeJalaliDate(dto.TryInDate);
        entity.UpdatedAt = DateTime.UtcNow;

        await _ctx.SaveChangesAsync(ct);
        return await GetOrderByIdAsync(entity.Id, ct);
    }

    private static void ApplyStatusTimestamp(LabOrder entity, short newStatus)
    {
        var now = DateTime.UtcNow;
        if (newStatus == LabOrderStatus.Sent && !entity.SentAt.HasValue) entity.SentAt = now;
        if (newStatus == LabOrderStatus.Ready) entity.ReadyAt = now;
        if (newStatus == LabOrderStatus.Delivered)
        {
            if (!entity.ReadyAt.HasValue) entity.ReadyAt = now;
            entity.DeliveredAt = now;
        }
    }

    public async Task<bool> DeleteOrderAsync(long id, CancellationToken ct = default)
    {
        var entity = await _ctx.LabOrders.FirstOrDefaultAsync(o => o.Id == id, ct);
        if (entity is null) return false;

        // پاک‌کردن ارجاع‌های Remake قبل از حذف
        await _ctx.LabOrders
            .Where(o => o.OriginalOrderId == id)
            .ExecuteUpdateAsync(s => s.SetProperty(o => o.OriginalOrderId, (long?)null), ct);

        _ctx.LabOrders.Remove(entity);
        await _ctx.SaveChangesAsync(ct);
        return true;
    }
}
