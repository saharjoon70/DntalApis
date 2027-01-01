using System.Globalization;
using DentalManager.Application.DTOs.Equipment;
using DentalManager.Application.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Core.Services;

public class EquipmentService : IEquipmentService
{
    private readonly DentalContext _ctx;

    public EquipmentService(DentalContext ctx)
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
        => string.IsNullOrWhiteSpace(raw) ? "" : raw.Trim().Replace('-', '/');

    private static (decimal Total, decimal Deposit, decimal FinalPaid, decimal Paid, decimal Remaining, string PaymentStatus, string Direction)
        ComputePayment(string type, decimal rawTotal, decimal rawDeposit, decimal rawFinalPaid)
    {
        var total = Math.Max(0m, rawTotal);
        var deposit = Math.Max(0m, rawDeposit);
        var finalPaid = Math.Max(0m, rawFinalPaid);
        var paid = deposit + finalPaid;
        var remaining = total > 0m ? Math.Max(0m, total - paid) : 0m;
        var direction = type == "sale" ? "receive" : "pay";
        var status = total <= 0m && paid <= 0m
            ? "pending_quote"
            : total > 0m && remaining <= 0m
                ? "paid"
                : paid > 0m
                    ? "partial"
                    : "unpaid";
        return (total, deposit, finalPaid, paid, remaining, status, direction);
    }

    private static void SyncEquipmentStatusFromMovement(ClinicEquipment eq, EquipmentMovement mv)
    {
        if (mv.Status == "cancelled") return;

        if (mv.Type == "sale")
        {
            eq.Status = mv.Status is "completed" or "delivered" ? "sold" : eq.Status;
        }
        else if (mv.Type is "repair" or "service")
        {
            if (mv.Status is "sent" or "in_progress" or "ready")
                eq.Status = "in_repair";
            else if (mv.Status is "received" or "completed")
                eq.Status = "active";
        }
        else if (mv.Type == "purchase")
        {
            eq.Status = "active";
            if (mv.TotalAmount > 0m) eq.PurchasePrice = mv.TotalAmount;
            if (!string.IsNullOrWhiteSpace(mv.HandoverDate)) eq.PurchaseDate = mv.HandoverDate;
            if (!string.IsNullOrWhiteSpace(mv.PartyName)) eq.SupplierName = mv.PartyName;
            if (!string.IsNullOrWhiteSpace(mv.InvoiceNumber)) eq.InvoiceNumber = mv.InvoiceNumber;
        }

        eq.UpdatedAt = DateTime.UtcNow;
    }

    private async Task<string> GenerateEquipmentCodeAsync(CancellationToken ct)
    {
        var existing = await _ctx.ClinicEquipments
            .AsNoTracking()
            .Select(e => e.Code)
            .ToListAsync(ct);

        var maxNum = 1000;
        foreach (var code in existing)
        {
            if (code.StartsWith("EQ-") && int.TryParse(code[3..], NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) && n > maxNum)
                maxNum = n;
        }
        return $"EQ-{maxNum + 1}";
    }

    private async Task<string> GenerateRecordNumberAsync(CancellationToken ct)
    {
        var pc = new PersianCalendar();
        var year = pc.GetYear(DateTime.Now);
        var prefix = $"EQT-{year}-";

        var existing = await _ctx.EquipmentMovements
            .AsNoTracking()
            .Where(m => m.RecordNumber.StartsWith(prefix))
            .Select(m => m.RecordNumber)
            .ToListAsync(ct);

        var maxSeq = 0;
        foreach (var rec in existing)
        {
            if (int.TryParse(rec[prefix.Length..], NumberStyles.Integer, CultureInfo.InvariantCulture, out var seq) && seq > maxSeq)
                maxSeq = seq;
        }
        return $"{prefix}{maxSeq + 1:0000}";
    }

    private static ClinicEquipmentDto MapEquipment(ClinicEquipment e) => new()
    {
        Id = e.Id,
        Code = e.Code,
        Name = e.Name,
        Category = e.Category,
        Brand = e.Brand,
        Model = e.Model,
        SerialNumber = e.SerialNumber,
        Status = e.Status,
        Location = e.Location,
        WarrantyUntil = e.WarrantyUntil,
        PurchaseDate = e.PurchaseDate,
        PurchasePrice = e.PurchasePrice,
        SupplierName = e.SupplierName,
        InvoiceNumber = e.InvoiceNumber,
        Notes = e.Notes,
        MovementsCount = e.Movements?.Count ?? 0,
        IsActive = e.IsActive,
        CreatedAt = e.CreatedAt
    };

    private static EquipmentMovementDto MapMovement(EquipmentMovement m)
    {
        var eq = m.Equipment;
        var bm = string.Join(" ", new[] { eq?.Brand, eq?.Model }.Where(x => !string.IsNullOrWhiteSpace(x)));
        return new EquipmentMovementDto
        {
            Id = m.Id,
            RecordNumber = m.RecordNumber,
            EquipmentId = m.EquipmentId,
            EquipmentName = m.EquipmentName,
            EquipmentCode = eq?.Code,
            EquipmentBrandModel = string.IsNullOrWhiteSpace(bm) ? null : bm,
            EquipmentSerial = eq?.SerialNumber,
            Type = m.Type,
            Status = m.Status,
            PartyName = m.PartyName,
            PartyPhone = m.PartyPhone,
            HandedOverTo = m.HandedOverTo,
            HandedOverBy = m.HandedOverBy,
            HandoverDate = m.HandoverDate,
            ExpectedReturnDate = m.ExpectedReturnDate,
            ActualReturnDate = m.ActualReturnDate,
            InvoiceNumber = m.InvoiceNumber,
            TotalAmount = m.TotalAmount,
            DepositAmount = m.DepositAmount,
            FinalPaidAmount = m.FinalPaidAmount,
            PaidAmount = m.PaidAmount,
            RemainingAmount = m.RemainingAmount,
            PaymentDirection = m.PaymentDirection,
            PaymentMethod = m.PaymentMethod,
            PaymentStatus = m.PaymentStatus,
            IssueDescription = m.IssueDescription,
            Notes = m.Notes,
            CreatedAt = m.CreatedAt
        };
    }

    public async Task<EquipmentBundleDto> GetBundleAsync(CancellationToken ct = default)
    {
        var equipments = await _ctx.ClinicEquipments
            .AsNoTracking()
            .Include(e => e.Movements)
            .Where(e => e.IsActive)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync(ct);

        var movements = await _ctx.EquipmentMovements
            .AsNoTracking()
            .Include(m => m.Equipment)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync(ct);

        var kpi = new EquipmentKpiDto
        {
            TotalEquipments = equipments.Count(e => e.Status != "sold" && e.Status != "retired"),
            InRepairCount = equipments.Count(e => e.Status == "in_repair"),
            ActiveMovementsCount = movements.Count(m => m.Status is "registered" or "sent" or "in_progress" or "ready"),
            TotalPayableRemaining = movements
                .Where(m => m.Status != "cancelled" && m.PaymentDirection == "pay")
                .Sum(m => m.RemainingAmount),
            TotalReceivableRemaining = movements
                .Where(m => m.Status != "cancelled" && m.PaymentDirection == "receive")
                .Sum(m => m.RemainingAmount)
        };

        return new EquipmentBundleDto
        {
            Equipments = equipments.Select(MapEquipment).ToList(),
            Movements = movements.Select(MapMovement).ToList(),
            Kpi = kpi
        };
    }

    public async Task<ClinicEquipmentDto> CreateEquipmentAsync(ClinicEquipmentUpsertDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new InvalidOperationException("نام دستگاه الزامی است.");

        var code = string.IsNullOrWhiteSpace(dto.Code)
            ? await GenerateEquipmentCodeAsync(ct)
            : dto.Code.Trim();

        var exists = await _ctx.ClinicEquipments.AnyAsync(e => e.Code == code, ct);
        if (exists) code = await GenerateEquipmentCodeAsync(ct);

        var entity = new ClinicEquipment
        {
            Code = code,
            Name = dto.Name.Trim(),
            Category = string.IsNullOrWhiteSpace(dto.Category) ? "other" : dto.Category.Trim(),
            Brand = dto.Brand?.Trim(),
            Model = dto.Model?.Trim(),
            SerialNumber = dto.SerialNumber?.Trim(),
            Status = string.IsNullOrWhiteSpace(dto.Status) ? "active" : dto.Status.Trim(),
            Location = dto.Location?.Trim(),
            WarrantyUntil = NormalizeDate(dto.WarrantyUntil),
            PurchaseDate = NormalizeDate(dto.PurchaseDate),
            PurchasePrice = Math.Max(0m, dto.PurchasePrice),
            SupplierName = dto.SupplierName?.Trim(),
            InvoiceNumber = dto.InvoiceNumber?.Trim(),
            Notes = dto.Notes?.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _ctx.ClinicEquipments.Add(entity);
        await _ctx.SaveChangesAsync(ct);
        return MapEquipment(entity);
    }

    public async Task<ClinicEquipmentDto?> UpdateEquipmentAsync(long id, ClinicEquipmentUpsertDto dto, CancellationToken ct = default)
    {
        var entity = await _ctx.ClinicEquipments.Include(e => e.Movements).FirstOrDefaultAsync(e => e.Id == id, ct);
        if (entity is null) return null;

        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new InvalidOperationException("نام دستگاه الزامی است.");

        entity.Name = dto.Name.Trim();
        entity.Category = string.IsNullOrWhiteSpace(dto.Category) ? "other" : dto.Category.Trim();
        entity.Brand = dto.Brand?.Trim();
        entity.Model = dto.Model?.Trim();
        entity.SerialNumber = dto.SerialNumber?.Trim();
        entity.Status = string.IsNullOrWhiteSpace(dto.Status) ? entity.Status : dto.Status.Trim();
        entity.Location = dto.Location?.Trim();
        entity.WarrantyUntil = NormalizeDate(dto.WarrantyUntil);
        entity.PurchaseDate = NormalizeDate(dto.PurchaseDate);
        entity.PurchasePrice = Math.Max(0m, dto.PurchasePrice);
        entity.SupplierName = dto.SupplierName?.Trim();
        entity.InvoiceNumber = dto.InvoiceNumber?.Trim();
        entity.Notes = dto.Notes?.Trim();
        entity.UpdatedAt = DateTime.UtcNow;

        await _ctx.SaveChangesAsync(ct);
        return MapEquipment(entity);
    }

    public async Task<(bool Ok, string? Error)> DeleteEquipmentAsync(long id, CancellationToken ct = default)
    {
        var entity = await _ctx.ClinicEquipments.FirstOrDefaultAsync(e => e.Id == id, ct);
        if (entity is null) return (false, "دستگاه یافت نشد.");
        _ctx.ClinicEquipments.Remove(entity);
        await _ctx.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<EquipmentMovementDto> CreateMovementAsync(EquipmentMovementUpsertDto dto, string? userId, CancellationToken ct = default)
    {
        var eq = await _ctx.ClinicEquipments.FirstOrDefaultAsync(e => e.Id == dto.EquipmentId, ct);
        if (eq is null)
            throw new InvalidOperationException("دستگاه انتخاب‌شده یافت نشد.");

        if (string.IsNullOrWhiteSpace(dto.PartyName))
            throw new InvalidOperationException("نام طرف حساب / تعمیرکار / شرکت الزامی است.");

        var type = string.IsNullOrWhiteSpace(dto.Type) ? "repair" : dto.Type.Trim().ToLowerInvariant();
        var (total, deposit, finalPaid, paid, remaining, payStatus, direction) =
            ComputePayment(type, dto.TotalAmount, dto.DepositAmount, dto.FinalPaidAmount);

        var recNo = await GenerateRecordNumberAsync(ct);
        var entity = new EquipmentMovement
        {
            RecordNumber = recNo,
            EquipmentId = eq.Id,
            EquipmentName = eq.Name,
            Type = type,
            Status = string.IsNullOrWhiteSpace(dto.Status) ? (type is "repair" or "service" ? "sent" : "completed") : dto.Status.Trim(),
            PartyName = dto.PartyName.Trim(),
            PartyPhone = dto.PartyPhone?.Trim(),
            HandedOverTo = dto.HandedOverTo?.Trim(),
            HandedOverBy = dto.HandedOverBy?.Trim(),
            HandoverDate = string.IsNullOrWhiteSpace(dto.HandoverDate) ? GetTodayJalaliSlash() : NormalizeDate(dto.HandoverDate),
            ExpectedReturnDate = NormalizeDate(dto.ExpectedReturnDate),
            ActualReturnDate = NormalizeDate(dto.ActualReturnDate),
            InvoiceNumber = dto.InvoiceNumber?.Trim(),
            TotalAmount = total,
            DepositAmount = deposit,
            FinalPaidAmount = finalPaid,
            PaidAmount = paid,
            RemainingAmount = remaining,
            PaymentDirection = direction,
            PaymentMethod = string.IsNullOrWhiteSpace(dto.PaymentMethod) ? null : dto.PaymentMethod.Trim(),
            PaymentStatus = payStatus,
            IssueDescription = dto.IssueDescription?.Trim(),
            Notes = dto.Notes?.Trim(),
            CreatedByUserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _ctx.EquipmentMovements.Add(entity);
        SyncEquipmentStatusFromMovement(eq, entity);
        await _ctx.SaveChangesAsync(ct);

        entity.Equipment = eq;
        return MapMovement(entity);
    }

    public async Task<EquipmentMovementDto?> UpdateMovementAsync(long id, EquipmentMovementUpsertDto dto, CancellationToken ct = default)
    {
        var entity = await _ctx.EquipmentMovements.Include(m => m.Equipment).FirstOrDefaultAsync(m => m.Id == id, ct);
        if (entity is null) return null;

        var eq = await _ctx.ClinicEquipments.FirstOrDefaultAsync(e => e.Id == dto.EquipmentId, ct);
        if (eq is null)
            throw new InvalidOperationException("دستگاه انتخاب‌شده یافت نشد.");

        if (string.IsNullOrWhiteSpace(dto.PartyName))
            throw new InvalidOperationException("نام طرف حساب / تعمیرکار / شرکت الزامی است.");

        var type = string.IsNullOrWhiteSpace(dto.Type) ? entity.Type : dto.Type.Trim().ToLowerInvariant();
        var (total, deposit, finalPaid, paid, remaining, payStatus, direction) =
            ComputePayment(type, dto.TotalAmount, dto.DepositAmount, dto.FinalPaidAmount);

        entity.EquipmentId = eq.Id;
        entity.EquipmentName = eq.Name;
        entity.Type = type;
        entity.Status = string.IsNullOrWhiteSpace(dto.Status) ? entity.Status : dto.Status.Trim();
        entity.PartyName = dto.PartyName.Trim();
        entity.PartyPhone = dto.PartyPhone?.Trim();
        entity.HandedOverTo = dto.HandedOverTo?.Trim();
        entity.HandedOverBy = dto.HandedOverBy?.Trim();
        entity.HandoverDate = string.IsNullOrWhiteSpace(dto.HandoverDate) ? entity.HandoverDate : NormalizeDate(dto.HandoverDate);
        entity.ExpectedReturnDate = NormalizeDate(dto.ExpectedReturnDate);
        entity.ActualReturnDate = NormalizeDate(dto.ActualReturnDate);
        entity.InvoiceNumber = dto.InvoiceNumber?.Trim();
        entity.TotalAmount = total;
        entity.DepositAmount = deposit;
        entity.FinalPaidAmount = finalPaid;
        entity.PaidAmount = paid;
        entity.RemainingAmount = remaining;
        entity.PaymentDirection = direction;
        entity.PaymentMethod = string.IsNullOrWhiteSpace(dto.PaymentMethod) ? null : dto.PaymentMethod.Trim();
        entity.PaymentStatus = payStatus;
        entity.IssueDescription = dto.IssueDescription?.Trim();
        entity.Notes = dto.Notes?.Trim();
        entity.UpdatedAt = DateTime.UtcNow;

        SyncEquipmentStatusFromMovement(eq, entity);
        await _ctx.SaveChangesAsync(ct);

        entity.Equipment = eq;
        return MapMovement(entity);
    }

    public async Task<EquipmentMovementDto?> UpdateMovementStatusAsync(long id, EquipmentMovementStatusDto dto, CancellationToken ct = default)
    {
        var entity = await _ctx.EquipmentMovements.Include(m => m.Equipment).FirstOrDefaultAsync(m => m.Id == id, ct);
        if (entity is null) return null;

        entity.Status = string.IsNullOrWhiteSpace(dto.Status) ? entity.Status : dto.Status.Trim();
        if (!string.IsNullOrWhiteSpace(dto.ActualReturnDate))
            entity.ActualReturnDate = NormalizeDate(dto.ActualReturnDate);
        else if (entity.Status is "received" or "completed" && string.IsNullOrWhiteSpace(entity.ActualReturnDate))
            entity.ActualReturnDate = GetTodayJalaliSlash();

        entity.UpdatedAt = DateTime.UtcNow;
        if (entity.Equipment != null)
            SyncEquipmentStatusFromMovement(entity.Equipment, entity);

        await _ctx.SaveChangesAsync(ct);
        return MapMovement(entity);
    }

    public async Task<bool> DeleteMovementAsync(long id, CancellationToken ct = default)
    {
        var entity = await _ctx.EquipmentMovements.FirstOrDefaultAsync(m => m.Id == id, ct);
        if (entity is null) return false;
        _ctx.EquipmentMovements.Remove(entity);
        await _ctx.SaveChangesAsync(ct);
        return true;
    }
}
