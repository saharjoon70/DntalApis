using DentalManager.Application.DTOs.Payments;
using DentalManager.Application.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace DentalManager.Core.Services;

public class PaymentService : IPaymentService
{
    private readonly DentalContext _ctx;
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    public PaymentService(DentalContext ctx) => _ctx = ctx;

    private static decimal GetEffectiveRecordCost(OdontogramRecord r)
    {
        if (r.PatientAmount.HasValue && r.PatientAmount.Value > 0m)
            return r.PatientAmount.Value;

        var discount = r.DiscountAmount ?? 0m;
        var insurance = r.InsuranceAmount ?? 0m;
        if (r.Price > 0m && (discount > 0m || insurance > 0m))
            return Math.Max(0m, r.Price - discount - insurance);

        return r.Price;
    }

    public async Task SyncPatientInvoicesAsync(long patientId, CancellationToken ct = default)
    {
        var sessions = await _ctx.TreatmentSessions
            .AsNoTracking()
            .Where(s => s.PatientFolderId == patientId && (s.Status == null || s.Status != "cancelled"))
            .OrderBy(s => s.SessionNumber)
            .ThenBy(s => s.CreatedAt)
            .ToListAsync(ct);

        var records = await _ctx.OdontogramRecords
            .AsNoTracking()
            .Where(r => r.PatientFolderId == patientId
                        && (r.Status == null || r.Status != "cancelled")
                        && r.Kind != "status"
                        && (r.Price > 0m || (r.PatientAmount ?? 0m) > 0m))
            .OrderBy(r => r.CreatedAt)
            .ToListAsync(ct);

        var payments = await _ctx.PatientPayments
            .AsNoTracking()
            .Where(p => p.PatientFolderId == patientId && p.Method != "refund")
            .ToListAsync(ct);

        var paidByInvoice = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        foreach (var p in payments)
        {
            if (!string.IsNullOrWhiteSpace(p.AllocationsJson))
            {
                try
                {
                    var allocs = JsonSerializer.Deserialize<List<PaymentAllocationDto>>(p.AllocationsJson, JsonOpts);
                    if (allocs != null && allocs.Count > 0)
                    {
                        foreach (var a in allocs)
                        {
                            if (!paidByInvoice.ContainsKey(a.InvoiceKey))
                                paidByInvoice[a.InvoiceKey] = 0m;
                            paidByInvoice[a.InvoiceKey] += a.Amount + (a.Discount ?? 0m);
                        }
                        continue;
                    }
                }
                catch { }
            }

            if (!string.IsNullOrWhiteSpace(p.SessionId))
            {
                if (!paidByInvoice.ContainsKey(p.SessionId))
                    paidByInvoice[p.SessionId] = 0m;
                paidByInvoice[p.SessionId] += p.Amount + (p.Discount ?? 0m);
            }
        }

        var existingInvoices = await _ctx.PatientInvoices
            .Include(i => i.Items)
            .Where(i => i.PatientFolderId == patientId)
            .ToListAsync(ct);

        var activeKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var sessionIds = new HashSet<string>(sessions.Select(s => s.Id), StringComparer.OrdinalIgnoreCase);
        int seq = existingInvoices.Count + 1;

        void UpsertInvoiceSnapshot(
            string invoiceKey,
            string? sessionId,
            int sessionNumber,
            string title,
            string date,
            string? time,
            decimal subTotal,
            decimal discountAmount,
            decimal insuranceAmount,
            decimal totalAmount,
            List<OdontogramRecord> itemRecords)
        {
            activeKeys.Add(invoiceKey);
            var paid = paidByInvoice.GetValueOrDefault(invoiceKey, 0m);
            var remaining = Math.Max(0m, totalAmount - paid);
            var status = remaining <= 0m && totalAmount > 0m
                ? "paid"
                : (paid > 0m ? "partial" : "unpaid");

            var inv = existingInvoices.FirstOrDefault(x =>
                string.Equals(x.InvoiceKey, invoiceKey, StringComparison.OrdinalIgnoreCase));

            if (inv == null)
            {
                inv = new PatientInvoice
                {
                    InvoiceNumber = $"INV-{patientId}-{seq++:D3}-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() % 1000}",
                    PatientFolderId = patientId,
                    InvoiceKey = invoiceKey,
                    CreatedAt = DateTime.UtcNow
                };
                _ctx.PatientInvoices.Add(inv);
            }

            inv.SessionId = sessionId;
            inv.SessionNumber = sessionNumber;
            inv.Title = title;
            inv.InvoiceDate = date;
            inv.InvoiceTime = time;
            inv.SubTotal = subTotal;
            inv.DiscountAmount = discountAmount;
            inv.InsuranceAmount = insuranceAmount;
            inv.TotalAmount = totalAmount;
            inv.PaidAmount = paid;
            inv.RemainingAmount = remaining;
            inv.Status = status;
            inv.UpdatedAt = DateTime.UtcNow;

            if (inv.Items.Count > 0)
                _ctx.PatientInvoiceItems.RemoveRange(inv.Items);

            inv.Items = itemRecords.Select(r => new PatientInvoiceItem
            {
                OdontogramRecordId = r.Id,
                ToothNo = r.ToothNo,
                Title = !string.IsNullOrWhiteSpace(r.TreatmentLabel)
                    ? r.TreatmentLabel
                    : (!string.IsNullOrWhiteSpace(r.PlanLabel) ? r.PlanLabel : "درمان"),
                BasePrice = r.Price,
                DiscountAmount = r.DiscountAmount ?? 0m,
                InsuranceAmount = r.InsuranceAmount ?? 0m,
                FinalAmount = GetEffectiveRecordCost(r),
                Status = r.Status ?? "done"
            }).ToList();
        }

        // ۱. فاکتور به ازای هر جلسه
        foreach (var sess in sessions)
        {
            var sessRecords = records.Where(r => r.SessionId == sess.Id).ToList();
            var rawTotal = sessRecords.Sum(GetEffectiveRecordCost);

            decimal sessionDiscount = 0m;
            decimal sessionInsurance = 0m;
            decimal sessionTotal = rawTotal;

            bool hasRecordAdjustments = sessRecords.Any(r =>
                (r.DiscountAmount ?? 0m) > 0m ||
                (r.InsuranceAmount ?? 0m) > 0m ||
                (r.PatientAmount ?? 0m) > 0m);

            if (!hasRecordAdjustments && sessionTotal > 0m)
            {
                if (sess.DiscountValue.HasValue && sess.DiscountValue.Value > 0m)
                {
                    sessionDiscount = sess.DiscountType == "percent"
                        ? Math.Round(sessionTotal * sess.DiscountValue.Value / 100m)
                        : sess.DiscountValue.Value;
                    sessionTotal = Math.Max(0m, sessionTotal - sessionDiscount);
                }

                if (sess.InsuranceValue.HasValue && sess.InsuranceValue.Value > 0m && sess.InsuranceType != "none")
                {
                    sessionInsurance = sess.InsuranceType == "percent"
                        ? Math.Round(sessionTotal * sess.InsuranceValue.Value / 100m)
                        : sess.InsuranceValue.Value;
                    sessionTotal = Math.Max(0m, sessionTotal - sessionInsurance);
                }
            }

            if (sessRecords.Count == 0 && sessionTotal <= 0m)
                continue;

            UpsertInvoiceSnapshot(
                invoiceKey: sess.Id,
                sessionId: sess.Id,
                sessionNumber: sess.SessionNumber,
                title: string.IsNullOrWhiteSpace(sess.Title) ? $"جلسه {sess.SessionNumber}" : sess.Title,
                date: sess.SessionDate,
                time: sess.SessionTime,
                subTotal: rawTotal,
                discountAmount: sessionDiscount,
                insuranceAmount: sessionInsurance,
                totalAmount: sessionTotal,
                itemRecords: sessRecords);
        }

        // ۲. درمان‌های ثبت‌شده بدون جلسه
        var unassignedRecords = records
            .Where(r => string.IsNullOrWhiteSpace(r.SessionId) || !sessionIds.Contains(r.SessionId))
            .ToList();

        if (unassignedRecords.Count > 0)
        {
            var totalUnassigned = unassignedRecords.Sum(GetEffectiveRecordCost);
            UpsertInvoiceSnapshot(
                invoiceKey: "unassigned",
                sessionId: null,
                sessionNumber: 0,
                title: "درمان‌های ثبت‌شده (خارج از جلسه)",
                date: unassignedRecords.First().Date,
                time: null,
                subTotal: totalUnassigned,
                discountAmount: 0m,
                insuranceAmount: 0m,
                totalAmount: totalUnassigned,
                itemRecords: unassignedRecords);
        }

        // حذف فاکتورهای خالی که پرداختی نداشته‌اند
        var staleInvoices = existingInvoices
            .Where(x => !activeKeys.Contains(x.InvoiceKey) && x.PaidAmount <= 0m)
            .ToList();

        if (staleInvoices.Count > 0)
            _ctx.PatientInvoices.RemoveRange(staleInvoices);

        await _ctx.SaveChangesAsync(ct);
    }

    public async Task<PatientPaymentBundleDto> GetPatientBundleAsync(long patientId, CancellationToken ct = default)
    {
        // همگام‌سازی جدول PatientInvoices با جلسات و درمان‌های بیمار
        await SyncPatientInvoicesAsync(patientId, ct);

        var dbInvoices = await _ctx.PatientInvoices
            .AsNoTracking()
            .Include(i => i.Items)
            .Where(i => i.PatientFolderId == patientId)
            .OrderBy(i => i.SessionNumber == 0 ? int.MaxValue : i.SessionNumber)
            .ThenBy(i => i.Id)
            .ToListAsync(ct);

        var payments = await _ctx.PatientPayments
            .AsNoTracking()
            .Where(p => p.PatientFolderId == patientId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(ct);

        var cheques = await _ctx.PatientCheques
            .AsNoTracking()
            .Where(c => c.PatientFolderId == patientId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(ct);

        var installments = await _ctx.PatientInstallments
            .AsNoTracking()
            .Where(i => i.PatientFolderId == patientId)
            .OrderBy(i => i.CreatedAt)
            .ThenBy(i => i.Number)
            .ToListAsync(ct);

        var accounts = await _ctx.ClinicPaymentAccounts
            .AsNoTracking()
            .Where(a => a.IsActive)
            .OrderByDescending(a => a.IsDefault)
            .ThenBy(a => a.Id)
            .ToListAsync(ct);

        var invoiceDtos = dbInvoices.Select(inv => new SessionInvoiceDto
        {
            Id = inv.Id,
            InvoiceNumber = inv.InvoiceNumber,
            InvoiceKey = inv.InvoiceKey,
            SessionNumber = inv.SessionNumber,
            Title = inv.Title,
            SessionDate = inv.InvoiceDate,
            SessionTime = inv.InvoiceTime,
            SessionStatus = "done",
            TotalAmount = inv.TotalAmount,
            PaidAmount = inv.PaidAmount,
            RemainingAmount = inv.RemainingAmount,
            PaymentStatus = inv.Status,
            Items = inv.Items.Select(it => new InvoiceTreatmentItemDto
            {
                RecordId = it.OdontogramRecordId,
                ToothNo = it.ToothNo,
                Title = it.Title,
                Cost = it.FinalAmount,
                Status = it.Status
            }).ToList()
        }).ToList();

        return new PatientPaymentBundleDto
        {
            TotalServices = invoiceDtos.Sum(i => i.TotalAmount),
            Invoices = invoiceDtos,
            Payments = payments.Select(MapPayment).ToList(),
            Cheques = cheques.Select(MapCheque).ToList(),
            Installments = installments.Select(MapInstallment).ToList(),
            Accounts = accounts.Select(MapAccount).ToList()
        };
    }

    public async Task<PaymentDto> CreatePaymentAsync(long patientId, CreatePaymentDto dto, CancellationToken ct = default)
    {
        string? accountSnapshot = null;
        if (dto.AccountId.HasValue)
        {
            var acc = await _ctx.ClinicPaymentAccounts
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == dto.AccountId.Value, ct);

            if (acc != null)
                accountSnapshot = $"{acc.Bank} — {acc.Number} ({acc.Owner})";
        }

        long? createdChequeId = null;
        if (dto.DepositCheque != null)
        {
            var chq = new PatientCheque
            {
                PatientFolderId = patientId,
                Number = dto.DepositCheque.Number,
                Bank = string.IsNullOrWhiteSpace(dto.DepositCheque.Bank) ? "—" : dto.DepositCheque.Bank,
                Amount = dto.Amount,
                DueDate = string.IsNullOrWhiteSpace(dto.DepositCheque.DueDate) ? "—" : dto.DepositCheque.DueDate,
                Status = "pending",
                Note = dto.DepositCheque.Note,
                CreatedAt = DateTime.UtcNow
            };
            _ctx.PatientCheques.Add(chq);
            await _ctx.SaveChangesAsync(ct);
            createdChequeId = chq.Id;
        }

        var prefix = dto.Method switch
        {
            "deposit" => "DEP",
            "refund" => "RFD",
            "installment" => "INS",
            "cheque" => "CHQ",
            _ => "FAC"
        };

        var entity = new PatientPayment
        {
            PatientFolderId = patientId,
            Date = dto.Date,
            Time = dto.Time,
            Amount = dto.Amount,
            Method = dto.Method,
            Treatment = dto.Treatment,
            Invoice = $"{prefix}-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() % 1000000}",
            SessionId = dto.SessionId,
            AllocationsJson = dto.Allocations?.Count > 0
                ? JsonSerializer.Serialize(dto.Allocations, JsonOpts)
                : null,
            Note = dto.Note,
            Discount = dto.Discount,
            DiscountReason = dto.DiscountReason,
            AccountId = dto.AccountId,
            AccountTitleSnapshot = accountSnapshot,
            RefundTo = dto.RefundTo,
            RelatedChequeId = createdChequeId,
            CreatedAt = DateTime.UtcNow
        };

        _ctx.PatientPayments.Add(entity);

        if (dto.Method == "installment" && dto.Installments?.Count > 0)
        {
            var planId = $"plan_{Guid.NewGuid():N}";
            foreach (var item in dto.Installments)
            {
                _ctx.PatientInstallments.Add(new PatientInstallment
                {
                    PatientFolderId = patientId,
                    PlanId = planId,
                    Treatment = dto.Treatment,
                    Number = item.Number,
                    Total = item.Total,
                    Amount = item.Amount,
                    DueDate = item.DueDate,
                    Status = "pending",
                    CreatedAt = DateTime.UtcNow
                });
            }
        }

        await _ctx.SaveChangesAsync(ct);
        await SyncPatientInvoicesAsync(patientId, ct);

        return MapPayment(entity);
    }

    public async Task DeletePaymentAsync(long paymentId, CancellationToken ct = default)
    {
        var entity = await _ctx.PatientPayments.FirstOrDefaultAsync(p => p.Id == paymentId, ct);
        if (entity != null)
        {
            var patientId = entity.PatientFolderId;
            _ctx.PatientPayments.Remove(entity);
            await _ctx.SaveChangesAsync(ct);
            await SyncPatientInvoicesAsync(patientId, ct);
        }
    }

    public async Task<ChequeDto> CreateChequeAsync(long patientId, CreateChequeDto dto, CancellationToken ct = default)
    {
        var entity = new PatientCheque
        {
            PatientFolderId = patientId,
            Number = dto.Number,
            Bank = string.IsNullOrWhiteSpace(dto.Bank) ? "—" : dto.Bank,
            Amount = dto.Amount,
            DueDate = string.IsNullOrWhiteSpace(dto.DueDate) ? "—" : dto.DueDate,
            Status = "pending",
            Note = dto.Note,
            CreatedAt = DateTime.UtcNow
        };

        _ctx.PatientCheques.Add(entity);
        await _ctx.SaveChangesAsync(ct);
        return MapCheque(entity);
    }

    public async Task<ChequeDto> UpdateChequeStatusAsync(long chequeId, string status, CancellationToken ct = default)
    {
        var entity = await _ctx.PatientCheques.FirstOrDefaultAsync(c => c.Id == chequeId, ct)
            ?? throw new KeyNotFoundException($"Cheque {chequeId} not found");

        entity.Status = status;
        entity.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync(ct);
        return MapCheque(entity);
    }

    public async Task<InstallmentDto> UpdateInstallmentStatusAsync(long installmentId, string status, CancellationToken ct = default)
    {
        var entity = await _ctx.PatientInstallments.FirstOrDefaultAsync(i => i.Id == installmentId, ct)
            ?? throw new KeyNotFoundException($"Installment {installmentId} not found");

        entity.Status = status;
        entity.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync(ct);
        return MapInstallment(entity);
    }

    public async Task<List<ClinicPaymentAccountDto>> GetAccountsAsync(CancellationToken ct = default)
    {
        return await _ctx.ClinicPaymentAccounts
            .AsNoTracking()
            .Where(a => a.IsActive)
            .OrderByDescending(a => a.IsDefault)
            .ThenBy(a => a.Id)
            .Select(a => MapAccount(a))
            .ToListAsync(ct);
    }

    public async Task<ClinicPaymentAccountDto> CreateAccountAsync(CreateClinicPaymentAccountDto dto, CancellationToken ct = default)
    {
        if (dto.IsDefault)
        {
            var sameTypeAccounts = await _ctx.ClinicPaymentAccounts
                .Where(a => a.Type == dto.Type && a.IsDefault)
                .ToListAsync(ct);
            foreach (var a in sameTypeAccounts) a.IsDefault = false;
        }

        var entity = new ClinicPaymentAccount
        {
            Number = dto.Number.Trim(),
            Bank = dto.Bank.Trim(),
            Owner = dto.Owner.Trim(),
            Type = dto.Type,
            IsDefault = dto.IsDefault,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _ctx.ClinicPaymentAccounts.Add(entity);
        await _ctx.SaveChangesAsync(ct);
        return MapAccount(entity);
    }

    public async Task SetDefaultAccountAsync(long accountId, CancellationToken ct = default)
    {
        var target = await _ctx.ClinicPaymentAccounts.FirstOrDefaultAsync(a => a.Id == accountId, ct)
            ?? throw new KeyNotFoundException($"Account {accountId} not found");

        var sameType = await _ctx.ClinicPaymentAccounts
            .Where(a => a.Type == target.Type)
            .ToListAsync(ct);

        foreach (var a in sameType)
            a.IsDefault = a.Id == accountId;

        await _ctx.SaveChangesAsync(ct);
    }

    public async Task DeleteAccountAsync(long accountId, CancellationToken ct = default)
    {
        var target = await _ctx.ClinicPaymentAccounts.FirstOrDefaultAsync(a => a.Id == accountId, ct);
        if (target != null)
        {
            target.IsActive = false;
            await _ctx.SaveChangesAsync(ct);
        }
    }

    private static PaymentDto MapPayment(PatientPayment p)
    {
        List<PaymentAllocationDto> allocations = new();
        if (!string.IsNullOrWhiteSpace(p.AllocationsJson))
        {
            try
            {
                allocations = JsonSerializer.Deserialize<List<PaymentAllocationDto>>(p.AllocationsJson, JsonOpts) ?? new();
            }
            catch { }
        }

        return new PaymentDto
        {
            Id = p.Id,
            Date = p.Date,
            Time = p.Time,
            Amount = p.Amount,
            Method = p.Method,
            Treatment = p.Treatment,
            Invoice = p.Invoice,
            SessionId = p.SessionId,
            Allocations = allocations,
            Note = p.Note,
            Discount = p.Discount,
            DiscountReason = p.DiscountReason,
            AccountId = p.AccountId,
            AccountTitle = p.AccountTitleSnapshot,
            RefundTo = p.RefundTo
        };
    }

    private static ChequeDto MapCheque(PatientCheque c) => new()
    {
        Id = c.Id,
        Number = c.Number,
        Bank = c.Bank,
        Amount = c.Amount,
        DueDate = c.DueDate,
        Status = c.Status,
        Note = c.Note
    };

    private static InstallmentDto MapInstallment(PatientInstallment i) => new()
    {
        Id = i.Id,
        PlanId = i.PlanId,
        Treatment = i.Treatment,
        Number = i.Number,
        Total = i.Total,
        Amount = i.Amount,
        DueDate = i.DueDate,
        Status = i.Status
    };

    private static ClinicPaymentAccountDto MapAccount(ClinicPaymentAccount a) => new()
    {
        Id = a.Id,
        Number = a.Number,
        Bank = a.Bank,
        Owner = a.Owner,
        Type = a.Type,
        IsDefault = a.IsDefault
    };
}