using System.Globalization;
using DentalManager.Application.DTOs.Payments;
using DentalManager.Application.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Core.Services;

public class PaymentService : IPaymentService
{
    private readonly DentalContext _ctx;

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

        var existingInvoices = await _ctx.PatientInvoices
            .Include(i => i.Items)
            .Where(i => i.PatientFolderId == patientId)
            .ToListAsync(ct);

        // جمع پرداخت‌شده هر فاکتور مستقیم از جدول رابطه‌ای PatientPaymentAllocations
        var paidByInvoiceId = await _ctx.PatientPaymentAllocations
            .AsNoTracking()
            .Where(a => a.Payment.PatientFolderId == patientId && !a.Payment.PaymentMethod.IsRefund)
            .GroupBy(a => a.PatientInvoiceId)
            .Select(g => new { InvoiceId = g.Key, Paid = g.Sum(x => x.Amount + x.DiscountAmount) })
            .ToDictionaryAsync(x => x.InvoiceId, x => x.Paid, ct);

        var existingByKey = existingInvoices.ToDictionary(x => x.InvoiceKey, StringComparer.OrdinalIgnoreCase);
        var recordsBySession = records
            .Where(r => !string.IsNullOrWhiteSpace(r.SessionId))
            .GroupBy(r => r.SessionId!, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);

        var activeKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var sessionIds = new HashSet<string>(sessions.Select(s => s.Id), StringComparer.OrdinalIgnoreCase);
        int seq = existingInvoices.Count + 1;
        bool hasChanges = false;

        void UpsertInvoiceSnapshot(
            string invoiceKey,
            string? sessionId,
            short sessionNumber,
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

            existingByKey.TryGetValue(invoiceKey, out var inv);

            var paid = inv != null ? paidByInvoiceId.GetValueOrDefault(inv.Id, 0m) : 0m;
            var remaining = Math.Max(0m, totalAmount - paid);
            var status = remaining <= 0m && totalAmount > 0m
                ? InvoiceStatus.Paid
                : (paid > 0m ? InvoiceStatus.Partial : InvoiceStatus.Unpaid);

            bool isNew = inv == null;
            if (isNew)
            {
                inv = new PatientInvoice
                {
                    InvoiceNumber = $"INV-{patientId}-{seq++:D3}-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() % 1000}",
                    PatientFolderId = patientId,
                    InvoiceKey = invoiceKey,
                    CreatedAt = DateTime.UtcNow
                };
                _ctx.PatientInvoices.Add(inv);
                existingByKey[invoiceKey] = inv;
                hasChanges = true;
            }

            bool headerChanged = isNew
                || inv!.SessionId != sessionId
                || inv.SessionNumber != sessionNumber
                || inv.Title != title
                || inv.InvoiceDate != date
                || inv.InvoiceTime != time
                || inv.SubTotal != subTotal
                || inv.DiscountAmount != discountAmount
                || inv.InsuranceAmount != insuranceAmount
                || inv.TotalAmount != totalAmount
                || inv.PaidAmount != paid
                || inv.RemainingAmount != remaining
                || inv.Status != status;

            if (headerChanged)
            {
                inv!.SessionId = sessionId;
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
                hasChanges = true;
            }

            bool itemsChanged = isNew || inv!.Items.Count != itemRecords.Count;
            if (!itemsChanged)
            {
                var existingItems = inv!.Items as List<PatientInvoiceItem> ?? inv.Items.ToList();
                for (int i = 0; i < itemRecords.Count; i++)
                {
                    var r = itemRecords[i];
                    var ex = existingItems[i];
                    var toothNo = (byte)Math.Clamp(r.ToothNo, 0, 255);
                    var itemTitle = !string.IsNullOrWhiteSpace(r.TreatmentLabel)
                        ? r.TreatmentLabel
                        : (!string.IsNullOrWhiteSpace(r.PlanLabel) ? r.PlanLabel : "درمان");
                    var disc = r.DiscountAmount ?? 0m;
                    var ins = r.InsuranceAmount ?? 0m;
                    var final = GetEffectiveRecordCost(r);

                    if (ex.OdontogramRecordId != r.Id
                        || ex.ToothNo != toothNo
                        || ex.Title != itemTitle
                        || ex.BasePrice != r.Price
                        || ex.DiscountAmount != disc
                        || ex.InsuranceAmount != ins
                        || ex.FinalAmount != final)
                    {
                        itemsChanged = true;
                        break;
                    }
                }
            }

            if (itemsChanged)
            {
                if (inv!.Items.Count > 0)
                    _ctx.PatientInvoiceItems.RemoveRange(inv.Items);

                inv.Items = itemRecords.Select(r => new PatientInvoiceItem
                {
                    OdontogramRecordId = r.Id,
                    ToothNo = (byte)Math.Clamp(r.ToothNo, 0, 255),
                    Title = !string.IsNullOrWhiteSpace(r.TreatmentLabel)
                        ? r.TreatmentLabel
                        : (!string.IsNullOrWhiteSpace(r.PlanLabel) ? r.PlanLabel : "درمان"),
                    BasePrice = r.Price,
                    DiscountAmount = r.DiscountAmount ?? 0m,
                    InsuranceAmount = r.InsuranceAmount ?? 0m,
                    FinalAmount = GetEffectiveRecordCost(r)
                }).ToList();
                hasChanges = true;
            }
        }

        // ۱. فاکتور به ازای هر جلسه
        foreach (var sess in sessions)
        {
            var sessRecords = recordsBySession.TryGetValue(sess.Id, out var matched)
                ? matched
                : new List<OdontogramRecord>();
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
                sessionNumber: (short)sess.SessionNumber,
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

        // حذف فاکتورهای خالی که هیچ تخصیص پرداختی نداشته‌اند
        var staleInvoices = existingInvoices
            .Where(x => !activeKeys.Contains(x.InvoiceKey) && !paidByInvoiceId.ContainsKey(x.Id))
            .ToList();

        if (staleInvoices.Count > 0)
        {
            _ctx.PatientInvoices.RemoveRange(staleInvoices);
            hasChanges = true;
        }

        if (hasChanges)
            await _ctx.SaveChangesAsync(ct);
    }

    public async Task<PatientPaymentBundleDto> GetPatientBundleAsync(long patientId, CancellationToken ct = default)
    {
        await SyncPatientInvoicesAsync(patientId, ct);

        var dbInvoices = await _ctx.PatientInvoices
            .AsNoTracking()
            .Include(i => i.Items)
            .Where(i => i.PatientFolderId == patientId)
            .OrderBy(i => i.SessionNumber == 0 ? short.MaxValue : i.SessionNumber)
            .ThenBy(i => i.Id)
            .ToListAsync(ct);

        var payments = await _ctx.PatientPayments
            .AsNoTracking()
            .AsSplitQuery()
            .Include(p => p.PaymentMethod)
            .Include(p => p.Account)!.ThenInclude(a => a!.Bank)
            .Include(p => p.DiscountPreset)
            .Include(p => p.Allocations).ThenInclude(al => al.Invoice)
            .Where(p => p.PatientFolderId == patientId)
            .OrderByDescending(p => p.PaidAt)
            .ToListAsync(ct);

        var cheques = await _ctx.PatientCheques
            .AsNoTracking()
            .Include(c => c.Bank)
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
            .Include(a => a.Bank)
            .Where(a => a.IsActive)
            .OrderByDescending(a => a.IsDefault)
            .ThenBy(a => a.Id)
            .ToListAsync(ct);

        var banks = await _ctx.Banks
            .AsNoTracking()
            .Where(b => b.IsActive)
            .OrderBy(b => b.SortOrder)
            .ThenBy(b => b.Id)
            .ToListAsync(ct);

        var methods = await _ctx.PaymentMethods
            .AsNoTracking()
            .Where(m => m.IsActive)
            .OrderBy(m => m.SortOrder)
            .ThenBy(m => m.Id)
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
            TotalAmount = inv.TotalAmount,
            PaidAmount = inv.PaidAmount,
            RemainingAmount = inv.RemainingAmount,
            PaymentStatus = inv.Status,
            Items = inv.Items.Select(it => new InvoiceTreatmentItemDto
            {
                RecordId = it.OdontogramRecordId,
                ToothNo = it.ToothNo,
                Title = it.Title,
                Cost = it.FinalAmount
            }).ToList()
        }).ToList();

        return new PatientPaymentBundleDto
        {
            TotalServices = invoiceDtos.Sum(i => i.TotalAmount),
            Invoices = invoiceDtos,
            Payments = payments.Select(MapPayment).ToList(),
            Cheques = cheques.Select(MapCheque).ToList(),
            Installments = installments.Select(MapInstallment).ToList(),
            Accounts = accounts.Select(MapAccount).ToList(),
            Banks = banks.Select(MapBank).ToList(),
            PaymentMethods = methods.Select(MapMethod).ToList()
        };
    }

    public async Task<PaymentDto> CreatePaymentAsync(long patientId, CreatePaymentDto dto, CancellationToken ct = default)
    {
        var method = await _ctx.PaymentMethods
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == dto.PaymentMethodId && m.IsActive, ct)
            ?? throw new InvalidOperationException("روش پرداخت معتبر نیست.");

        if (dto.Amount > 0m && method.RequiredAccountType.HasValue)
        {
            if (!dto.AccountId.HasValue)
                throw new InvalidOperationException("انتخاب حساب بانکی یا دستگاه پز الزامی است.");

            var accountValid = await _ctx.ClinicPaymentAccounts.AnyAsync(
                a => a.Id == dto.AccountId.Value && a.IsActive && a.Type == method.RequiredAccountType.Value,
                ct);

            if (!accountValid)
                throw new InvalidOperationException("حساب بانکی یا دستگاه پز انتخاب‌شده معتبر نیست.");
        }

        PatientCheque? createdCheque = null;
        if (dto.DepositCheque != null)
        {
            var bankExists = await _ctx.Banks.AnyAsync(b => b.Id == dto.DepositCheque.BankId && b.IsActive, ct);
            if (!bankExists)
                throw new InvalidOperationException("بانک انتخاب‌شده برای چک معتبر نیست.");

            createdCheque = new PatientCheque
            {
                PatientFolderId = patientId,
                BankId = dto.DepositCheque.BankId,
                Number = dto.DepositCheque.Number.Trim(),
                Amount = dto.Amount,
                DueDate = string.IsNullOrWhiteSpace(dto.DepositCheque.DueDate) ? "—" : dto.DepositCheque.DueDate.Trim(),
                Status = ChequeStatus.Pending,
                Note = dto.DepositCheque.Note?.Trim(),
                CreatedAt = DateTime.UtcNow
            };
            _ctx.PatientCheques.Add(createdCheque);
        }

        var receiptNo = $"{method.ReceiptPrefix}-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() % 10000000}";

        var entity = new PatientPayment
        {
            PatientFolderId = patientId,
            PaymentMethodId = method.Id,
            AccountId = dto.AccountId,
            DiscountPresetId = dto.DiscountPresetId,
            Discount = dto.Discount,
            DiscountNote = dto.DiscountPresetId.HasValue ? null : dto.DiscountNote?.Trim(),
            ReceiptNumber = receiptNo,
            Date = dto.Date,
            Time = dto.Time,
            Amount = dto.Amount,
            Treatment = dto.Treatment,
            Note = dto.Note?.Trim(),
            RefundTo = dto.RefundTo?.Trim(),
            RelatedCheque = createdCheque,
            PaidAt = DateTime.UtcNow
        };

        if (dto.Allocations?.Count > 0)
        {
            foreach (var al in dto.Allocations)
            {
                if (al.Amount <= 0m && al.DiscountAmount <= 0m) continue;
                entity.Allocations.Add(new PatientPaymentAllocation
                {
                    PatientInvoiceId = al.InvoiceId,
                    Amount = al.Amount,
                    DiscountAmount = al.DiscountAmount
                });
            }
        }

        _ctx.PatientPayments.Add(entity);

        if (method.CreatesInstallments && dto.Installments?.Count > 0)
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
                    Status = InstallmentStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                });
            }
        }

        await _ctx.SaveChangesAsync(ct);
        await SyncPatientInvoicesAsync(patientId, ct);

        var loaded = await _ctx.PatientPayments
            .AsNoTracking()
            .Include(p => p.PaymentMethod)
            .Include(p => p.Account)!.ThenInclude(a => a!.Bank)
            .Include(p => p.DiscountPreset)
            .Include(p => p.Allocations).ThenInclude(al => al.Invoice)
            .FirstAsync(p => p.Id == entity.Id, ct);

        return MapPayment(loaded);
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
        var bank = await _ctx.Banks.AsNoTracking().FirstOrDefaultAsync(b => b.Id == dto.BankId && b.IsActive, ct)
            ?? throw new InvalidOperationException("لطفاً بانک معتبر انتخاب کنید.");

        var entity = new PatientCheque
        {
            PatientFolderId = patientId,
            BankId = bank.Id,
            Number = dto.Number.Trim(),
            Amount = dto.Amount,
            DueDate = string.IsNullOrWhiteSpace(dto.DueDate) ? "—" : dto.DueDate.Trim(),
            Status = ChequeStatus.Pending,
            Note = dto.Note?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _ctx.PatientCheques.Add(entity);
        await _ctx.SaveChangesAsync(ct);
        entity.Bank = bank;
        return MapCheque(entity);
    }

    public async Task<ChequeDto> UpdateChequeStatusAsync(long chequeId, ChequeStatus status, CancellationToken ct = default)
    {
        var entity = await _ctx.PatientCheques
            .Include(c => c.Bank)
            .FirstOrDefaultAsync(c => c.Id == chequeId, ct)
            ?? throw new KeyNotFoundException($"Cheque {chequeId} not found");

        entity.Status = status;
        entity.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync(ct);
        return MapCheque(entity);
    }

    public async Task<InstallmentDto> UpdateInstallmentStatusAsync(long installmentId, InstallmentStatus status, CancellationToken ct = default)
    {
        var entity = await _ctx.PatientInstallments.FirstOrDefaultAsync(i => i.Id == installmentId, ct)
            ?? throw new KeyNotFoundException($"Installment {installmentId} not found");

        entity.Status = status;
        entity.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync(ct);
        return MapInstallment(entity);
    }

    // ═══ Accounts (Card / POS) ═══
    public async Task<List<ClinicPaymentAccountDto>> GetAccountsAsync(CancellationToken ct = default)
    {
        var list = await _ctx.ClinicPaymentAccounts
            .AsNoTracking()
            .Include(a => a.Bank)
            .Where(a => a.IsActive)
            .OrderByDescending(a => a.IsDefault)
            .ThenBy(a => a.Id)
            .ToListAsync(ct);

        return list.Select(MapAccount).ToList();
    }

    public async Task<ClinicPaymentAccountDto> CreateAccountAsync(CreateClinicPaymentAccountDto dto, CancellationToken ct = default)
    {
        var bank = await _ctx.Banks.AsNoTracking().FirstOrDefaultAsync(b => b.Id == dto.BankId && b.IsActive, ct)
            ?? throw new InvalidOperationException("بانک انتخاب‌شده معتبر نیست.");

        if (dto.IsDefault)
        {
            var sameType = await _ctx.ClinicPaymentAccounts
                .Where(a => a.Type == dto.Type && a.IsDefault && a.IsActive)
                .ToListAsync(ct);
            foreach (var a in sameType) a.IsDefault = false;
        }

        var entity = new ClinicPaymentAccount
        {
            BankId = bank.Id,
            Number = dto.Number.Trim(),
            Owner = dto.Owner.Trim(),
            Type = dto.Type,
            IsDefault = dto.IsDefault,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _ctx.ClinicPaymentAccounts.Add(entity);
        await _ctx.SaveChangesAsync(ct);
        entity.Bank = bank;
        return MapAccount(entity);
    }

    public async Task SetDefaultAccountAsync(int accountId, CancellationToken ct = default)
    {
        var target = await _ctx.ClinicPaymentAccounts
            .FirstOrDefaultAsync(a => a.Id == accountId && a.IsActive, ct)
            ?? throw new KeyNotFoundException($"Account {accountId} not found");

        var sameType = await _ctx.ClinicPaymentAccounts
            .Where(a => a.Type == target.Type && a.IsActive)
            .ToListAsync(ct);

        foreach (var a in sameType)
            a.IsDefault = a.Id == accountId;

        await _ctx.SaveChangesAsync(ct);
    }

    public async Task DeleteAccountAsync(int accountId, CancellationToken ct = default)
    {
        var target = await _ctx.ClinicPaymentAccounts.FirstOrDefaultAsync(a => a.Id == accountId, ct);
        if (target != null)
        {
            target.IsActive = false;
            target.IsDefault = false;
            await _ctx.SaveChangesAsync(ct);
        }
    }

    // ═══ Banks ═══
    public async Task<List<BankDto>> GetBanksAsync(bool includeInactive = false, CancellationToken ct = default)
    {
        var query = _ctx.Banks.AsNoTracking().AsQueryable();
        if (!includeInactive) query = query.Where(b => b.IsActive);

        var items = await query.OrderBy(b => b.SortOrder).ThenBy(b => b.Id).ToListAsync(ct);
        return items.Select(MapBank).ToList();
    }

    public async Task<BankDto> CreateBankAsync(UpsertBankDto dto, CancellationToken ct = default)
    {
        var name = dto.Name.Trim();
        var code = dto.Code.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(code))
            throw new InvalidOperationException("نام و کد لاتین بانک الزامی است.");

        var entity = new Bank
        {
            Name = name,
            Code = code,
            Color = string.IsNullOrWhiteSpace(dto.Color) ? "#0ea5b7" : dto.Color.Trim(),
            IsActive = dto.IsActive,
            SortOrder = dto.SortOrder,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _ctx.Banks.Add(entity);
        await _ctx.SaveChangesAsync(ct);
        return MapBank(entity);
    }

    public async Task<BankDto> UpdateBankAsync(short id, UpsertBankDto dto, CancellationToken ct = default)
    {
        var entity = await _ctx.Banks.FirstOrDefaultAsync(b => b.Id == id, ct)
            ?? throw new KeyNotFoundException($"Bank {id} not found");

        entity.Name = dto.Name.Trim();
        entity.Code = dto.Code.Trim().ToLowerInvariant();
        if (!string.IsNullOrWhiteSpace(dto.Color)) entity.Color = dto.Color.Trim();
        entity.IsActive = dto.IsActive;
        entity.SortOrder = dto.SortOrder;
        entity.UpdatedAt = DateTime.UtcNow;

        await _ctx.SaveChangesAsync(ct);
        return MapBank(entity);
    }

    public async Task DeleteBankAsync(short id, CancellationToken ct = default)
    {
        var entity = await _ctx.Banks.FirstOrDefaultAsync(b => b.Id == id, ct)
            ?? throw new KeyNotFoundException($"Bank {id} not found");
        entity.IsActive = false;
        entity.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync(ct);
    }

    // ═══ Payment Methods ═══
    public async Task<List<PaymentMethodDto>> GetPaymentMethodsAsync(bool includeInactive = false, CancellationToken ct = default)
    {
        var query = _ctx.PaymentMethods.AsNoTracking().AsQueryable();
        if (!includeInactive) query = query.Where(m => m.IsActive);

        var items = await query.OrderBy(m => m.SortOrder).ThenBy(m => m.Id).ToListAsync(ct);
        return items.Select(MapMethod).ToList();
    }

    public async Task<PaymentMethodDto> CreatePaymentMethodAsync(UpsertPaymentMethodDto dto, CancellationToken ct = default)
    {
        var entity = new PaymentMethod
        {
            Code = dto.Code.Trim().ToLowerInvariant(),
            Title = dto.Title.Trim(),
            Icon = string.IsNullOrWhiteSpace(dto.Icon) ? "💰" : dto.Icon.Trim(),
            ReceiptPrefix = string.IsNullOrWhiteSpace(dto.ReceiptPrefix) ? "FAC" : dto.ReceiptPrefix.Trim().ToUpperInvariant(),
            RequiredAccountType = dto.RequiredAccountType,
            RequiresCheque = dto.RequiresCheque,
            CreatesInstallments = dto.CreatesInstallments,
            IsRefund = dto.IsRefund,
            IsDeposit = dto.IsDeposit,
            AllowInInvoicePayment = dto.AllowInInvoicePayment,
            AllowInDeposit = dto.AllowInDeposit,
            IsActive = dto.IsActive,
            SortOrder = dto.SortOrder,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _ctx.PaymentMethods.Add(entity);
        await _ctx.SaveChangesAsync(ct);
        return MapMethod(entity);
    }

    public async Task<PaymentMethodDto> UpdatePaymentMethodAsync(byte id, UpsertPaymentMethodDto dto, CancellationToken ct = default)
    {
        var entity = await _ctx.PaymentMethods.FirstOrDefaultAsync(m => m.Id == id, ct)
            ?? throw new KeyNotFoundException($"PaymentMethod {id} not found");

        entity.Code = dto.Code.Trim().ToLowerInvariant();
        entity.Title = dto.Title.Trim();
        entity.Icon = string.IsNullOrWhiteSpace(dto.Icon) ? "💰" : dto.Icon.Trim();
        entity.ReceiptPrefix = string.IsNullOrWhiteSpace(dto.ReceiptPrefix) ? "FAC" : dto.ReceiptPrefix.Trim().ToUpperInvariant();
        entity.RequiredAccountType = dto.RequiredAccountType;
        entity.RequiresCheque = dto.RequiresCheque;
        entity.CreatesInstallments = dto.CreatesInstallments;
        entity.IsRefund = dto.IsRefund;
        entity.IsDeposit = dto.IsDeposit;
        entity.AllowInInvoicePayment = dto.AllowInInvoicePayment;
        entity.AllowInDeposit = dto.AllowInDeposit;
        entity.IsActive = dto.IsActive;
        entity.SortOrder = dto.SortOrder;
        entity.UpdatedAt = DateTime.UtcNow;

        await _ctx.SaveChangesAsync(ct);
        return MapMethod(entity);
    }

    public async Task DeletePaymentMethodAsync(byte id, CancellationToken ct = default)
    {
        var entity = await _ctx.PaymentMethods.FirstOrDefaultAsync(m => m.Id == id, ct)
            ?? throw new KeyNotFoundException($"PaymentMethod {id} not found");
        entity.IsActive = false;
        entity.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync(ct);
    }

    // ═══ Mappers ═══
    private static string BuildLogoUrl(string? code)
        => string.IsNullOrWhiteSpace(code) ? "" : $"/bank/{code.Trim().ToLowerInvariant()}.png";

    private static BankDto MapBank(Bank b) => new()
    {
        Id = b.Id,
        Name = b.Name,
        Code = b.Code,
        LogoUrl = BuildLogoUrl(b.Code),
        Color = b.Color,
        IsActive = b.IsActive,
        SortOrder = b.SortOrder
    };

    private static PaymentMethodDto MapMethod(PaymentMethod m) => new()
    {
        Id = m.Id,
        Code = m.Code,
        Title = m.Title,
        Icon = m.Icon,
        ReceiptPrefix = m.ReceiptPrefix,
        RequiredAccountType = m.RequiredAccountType,
        RequiresCheque = m.RequiresCheque,
        CreatesInstallments = m.CreatesInstallments,
        IsRefund = m.IsRefund,
        IsDeposit = m.IsDeposit,
        AllowInInvoicePayment = m.AllowInInvoicePayment,
        AllowInDeposit = m.AllowInDeposit,
        IsActive = m.IsActive,
        SortOrder = m.SortOrder
    };

    private static PaymentDto MapPayment(PatientPayment p)
    {
        string? accountTitle = null;
        string? accountLogo = null;
        if (p.Account != null)
        {
            var kind = p.Account.Type == PaymentAccountType.Pos ? "پز" : "کارت";
            accountTitle = $"{kind} بانک {p.Account.Bank.Name} — {p.Account.Number} (به نام {p.Account.Owner})";
            accountLogo = BuildLogoUrl(p.Account.Bank.Code);
        }

        return new PaymentDto
        {
            Id = p.Id,
            ReceiptNumber = p.ReceiptNumber,
            Date = p.Date,
            Time = p.Time,
            PaidAt = p.PaidAt,
            Amount = p.Amount,
            PaymentMethodId = p.PaymentMethodId,
            PaymentMethodCode = p.PaymentMethod.Code,
            PaymentMethodTitle = p.PaymentMethod.Title,
            PaymentMethodIcon = p.PaymentMethod.Icon,
            IsRefund = p.PaymentMethod.IsRefund,
            IsDeposit = p.PaymentMethod.IsDeposit,
            Treatment = p.Treatment,
            Allocations = p.Allocations.Select(a => new PaymentAllocationDto
            {
                InvoiceId = a.PatientInvoiceId,
                InvoiceNumber = a.Invoice?.InvoiceNumber ?? "",
                InvoiceTitle = a.Invoice?.Title ?? "",
                Amount = a.Amount,
                DiscountAmount = a.DiscountAmount
            }).ToList(),
            Note = p.Note,
            Discount = p.Discount,
            DiscountPresetId = p.DiscountPresetId,
            DiscountTitle = p.DiscountPreset?.Title ?? p.DiscountNote,
            AccountId = p.AccountId,
            AccountTitle = accountTitle,
            AccountBankLogoUrl = accountLogo,
            RefundTo = p.RefundTo
        };
    }

    private static ChequeDto MapCheque(PatientCheque c) => new()
    {
        Id = c.Id,
        Number = c.Number,
        BankId = c.BankId,
        BankName = c.Bank?.Name ?? "",
        BankLogoUrl = BuildLogoUrl(c.Bank?.Code),
        BankColor = c.Bank?.Color ?? "#0ea5b7",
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
        BankId = a.BankId,
        BankName = a.Bank?.Name ?? "",
        BankLogoUrl = BuildLogoUrl(a.Bank?.Code),
        BankColor = a.Bank?.Color ?? "#0ea5b7",
        Number = a.Number,
        Owner = a.Owner,
        Type = a.Type,
        IsDefault = a.IsDefault
    };

    // ═══════════════════════════════════════════════
    // صندوق کلینیک (گزارش‌ها و عملیات خارج از پرونده)
    // ═══════════════════════════════════════════════
    public async Task<CashierSummaryDto> GetCashierSummaryAsync(CancellationToken ct = default)
    {
        var nowLocal = DateTimeOffset.Now;
        var todayStartUtc = new DateTimeOffset(nowLocal.Date, nowLocal.Offset).UtcDateTime;
        var tomorrowStartUtc = new DateTimeOffset(nowLocal.Date.AddDays(1), nowLocal.Offset).UtcDateTime;

        // ۱. دریافت و بازگشت امروز به تفکیک روش پرداخت (۱ کوئری)
        var todayByMethod = await _ctx.PatientPayments
            .AsNoTracking()
            .Where(p => p.PaidAt >= todayStartUtc && p.PaidAt < tomorrowStartUtc)
            .GroupBy(p => new
            {
                p.PaymentMethodId,
                p.PaymentMethod.Code,
                p.PaymentMethod.Title,
                p.PaymentMethod.Icon,
                p.PaymentMethod.IsRefund
            })
            .Select(g => new
            {
                g.Key.PaymentMethodId,
                g.Key.Code,
                g.Key.Title,
                g.Key.Icon,
                g.Key.IsRefund,
                Count = g.Count(),
                Total = g.Sum(x => x.Amount),
                Discount = g.Sum(x => x.Discount ?? 0m)
            })
            .ToListAsync(ct);

        var totalToday = todayByMethod.Where(x => !x.IsRefund).Sum(x => x.Total);
        var countToday = todayByMethod.Where(x => !x.IsRefund).Sum(x => x.Count);
        var refundTotalToday = todayByMethod.Where(x => x.IsRefund).Sum(x => x.Total);
        var refundCountToday = todayByMethod.Where(x => x.IsRefund).Sum(x => x.Count);
        var discountToday = todayByMethod.Sum(x => x.Discount);

        // ۲. بیعانه‌های ثبت‌شده
        var depositStats = await _ctx.PatientPayments
            .AsNoTracking()
            .Where(p => p.PaymentMethod.IsDeposit)
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Count = g.Count(),
                Total = g.Sum(x => x.Amount)
            })
            .FirstOrDefaultAsync(ct);

        // ۳. بدهکاران (بیمارانی که فاکتور با مانده > 0 دارند)
        var debtorsCount = await _ctx.PatientInvoices
            .AsNoTracking()
            .Where(i => i.RemainingAmount > 0m)
            .Select(i => i.PatientFolderId)
            .Distinct()
            .CountAsync(ct);

        var totalDebtAmount = await _ctx.PatientInvoices
            .AsNoTracking()
            .Where(i => i.RemainingAmount > 0m)
            .SumAsync(i => (decimal?)i.RemainingAmount, ct) ?? 0m;

        // ۴. چک‌های در انتظار وصول
        var chequeStats = await _ctx.PatientCheques
            .AsNoTracking()
            .Where(c => c.Status == ChequeStatus.Pending)
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Count = g.Count(),
                Amount = g.Sum(x => x.Amount)
            })
            .FirstOrDefaultAsync(ct);

        // ۵. اقساط در انتظار / معوق
        var instStats = await _ctx.PatientInstallments
            .AsNoTracking()
            .Where(i => i.Status == InstallmentStatus.Pending || i.Status == InstallmentStatus.Overdue)
            .GroupBy(_ => 1)
            .Select(g => new
            {
                PendingCount = g.Sum(x => x.Status == InstallmentStatus.Pending ? 1 : 0),
                OverdueCount = g.Sum(x => x.Status == InstallmentStatus.Overdue ? 1 : 0),
                Amount = g.Sum(x => x.Amount)
            })
            .FirstOrDefaultAsync(ct);

        var breakdown = todayByMethod
            .Where(x => !x.IsRefund)
            .OrderByDescending(x => x.Total)
            .Select(x => new CashierMethodBreakdownDto
            {
                MethodId = x.PaymentMethodId,
                Code = x.Code,
                Title = x.Title,
                Icon = x.Icon,
                Count = x.Count,
                Total = x.Total
            })
            .ToList();

        var refundBreakdown = todayByMethod
            .Where(x => x.IsRefund)
            .OrderByDescending(x => x.Total)
            .Select(x => new CashierMethodBreakdownDto
            {
                MethodId = x.PaymentMethodId,
                Code = x.Code,
                Title = x.Title,
                Icon = x.Icon,
                Count = x.Count,
                Total = x.Total
            })
            .ToList();

        return new CashierSummaryDto
        {
            TotalToday = totalToday,
            CountToday = countToday,
            RefundTotalToday = refundTotalToday,
            RefundCountToday = refundCountToday,
            NetToday = totalToday - refundTotalToday,
            DiscountToday = discountToday,
            DebtorsCount = debtorsCount,
            TotalDebtAmount = totalDebtAmount,
            PendingChequesCount = chequeStats?.Count ?? 0,
            PendingChequesAmount = chequeStats?.Amount ?? 0m,
            PendingInstallmentsCount = instStats?.PendingCount ?? 0,
            OverdueInstallmentsCount = instStats?.OverdueCount ?? 0,
            PendingInstallmentsAmount = instStats?.Amount ?? 0m,
            ActiveDepositsCount = depositStats?.Count ?? 0,
            ActiveDepositsTotal = depositStats?.Total ?? 0m,
            MethodBreakdownToday = breakdown,
            RefundBreakdownToday = refundBreakdown
        };
    }

    public async Task<CashierTransactionsResultDto> GetTransactionsAsync(
        CashierTransactionQueryDto q,
        CancellationToken ct = default)
    {
        var page = Math.Max(1, q.Page);
        var pageSize = Math.Clamp(q.PageSize, 5, 100);
        var offset = DateTimeOffset.Now.Offset;

        var query = _ctx.PatientPayments
            .AsNoTracking()
            .AsQueryable();

        if (q.MethodId.HasValue)
            query = query.Where(p => p.PaymentMethodId == q.MethodId.Value);

        var kind = q.Kind?.Trim().ToLowerInvariant();
        if (kind == "income")
            query = query.Where(p => !p.PaymentMethod.IsRefund && !p.PaymentMethod.IsDeposit);
        else if (kind == "refund")
            query = query.Where(p => p.PaymentMethod.IsRefund);
        else if (kind == "deposit")
            query = query.Where(p => p.PaymentMethod.IsDeposit);

        DateTime? fromDt = null;
        DateTime? toDt = null;

        if (!string.IsNullOrWhiteSpace(q.FromDate) && TryParseFilterDate(q.FromDate, out var parsedFrom))
            fromDt = parsedFrom;

        if (!string.IsNullOrWhiteSpace(q.ToDate) && TryParseFilterDate(q.ToDate, out var parsedTo))
            toDt = parsedTo;

        // اگر کاربر اشتباهاً تاریخ شروع را بعد از پایان انتخاب کرد، بازه به‌صورت خودکار مرتب شود
        if (fromDt.HasValue && toDt.HasValue && fromDt.Value > toDt.Value)
            (fromDt, toDt) = (toDt, fromDt);

        if (fromDt.HasValue)
        {
            var fromUnspecified = DateTime.SpecifyKind(fromDt.Value.Date, DateTimeKind.Unspecified);
            var fromUtc = new DateTimeOffset(fromUnspecified, offset).UtcDateTime;
            query = query.Where(p => p.PaidAt >= fromUtc);
        }

        if (toDt.HasValue)
        {
            var toExclusiveUnspecified = DateTime.SpecifyKind(toDt.Value.Date.AddDays(1), DateTimeKind.Unspecified);
            var toExclusiveUtc = new DateTimeOffset(toExclusiveUnspecified, offset).UtcDateTime;
            query = query.Where(p => p.PaidAt < toExclusiveUtc);
        }

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var term = q.Search.Trim().Replace("ي", "ی").Replace("ك", "ک");
            query = query.Where(p =>
                p.ReceiptNumber.Contains(term) ||
                p.Treatment.Contains(term) ||
                (p.Note != null && p.Note.Contains(term)) ||
                (p.PatientFolder.FirstName + " " + p.PatientFolder.LastName).Contains(term) ||
                p.PatientFolder.Phone.Contains(term) ||
                p.PatientFolder.FileNo.Contains(term));
        }

        var totals = await query
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Total = g.Count(),
                TotalAmount = g.Sum(x => !x.PaymentMethod.IsRefund ? x.Amount : 0m),
                TotalRefund = g.Sum(x => x.PaymentMethod.IsRefund ? x.Amount : 0m),
                TotalDiscount = g.Sum(x => x.Discount ?? 0m)
            })
            .FirstOrDefaultAsync(ct);

        var rows = await query
            .OrderByDescending(p => p.PaidAt)
            .ThenByDescending(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new
            {
                p.Id,
                p.PatientFolderId,
                PatientName = (p.PatientFolder.FirstName + " " + p.PatientFolder.LastName).Trim(),
                PatientFileNo = p.PatientFolder.FileNo,
                PatientPhone = p.PatientFolder.Phone,
                p.ReceiptNumber,
                p.Date,
                p.Time,
                p.PaidAt,
                p.Amount,
                p.PaymentMethodId,
                PaymentMethodCode = p.PaymentMethod.Code,
                PaymentMethodTitle = p.PaymentMethod.Title,
                PaymentMethodIcon = p.PaymentMethod.Icon,
                IsRefund = p.PaymentMethod.IsRefund,
                IsDeposit = p.PaymentMethod.IsDeposit,
                p.Treatment,
                p.Note,
                p.Discount,
                p.DiscountPresetId,
                DiscountTitle = p.DiscountPreset != null ? p.DiscountPreset.Title : p.DiscountNote,
                p.AccountId,
                AccountType = p.Account != null ? (PaymentAccountType?)p.Account.Type : null,
                AccountBankName = p.Account != null ? p.Account.Bank.Name : null,
                AccountBankCode = p.Account != null ? p.Account.Bank.Code : null,
                AccountNumber = p.Account != null ? p.Account.Number : null,
                AccountOwner = p.Account != null ? p.Account.Owner : null,
                p.RefundTo,
                Allocations = p.Allocations.Select(a => new PaymentAllocationDto
                {
                    InvoiceId = a.PatientInvoiceId,
                    InvoiceNumber = a.Invoice != null ? a.Invoice.InvoiceNumber : "",
                    InvoiceTitle = a.Invoice != null ? a.Invoice.Title : "",
                    Amount = a.Amount,
                    DiscountAmount = a.DiscountAmount
                }).ToList()
            })
            .ToListAsync(ct);

        var items = rows.Select(r =>
        {
            string? accountTitle = null;
            string? accountLogo = null;
            if (r.AccountId.HasValue && r.AccountBankName != null)
            {
                var kindLabel = r.AccountType == PaymentAccountType.Pos ? "پز" : "کارت";
                accountTitle = $"{kindLabel} بانک {r.AccountBankName} — {r.AccountNumber} (به نام {r.AccountOwner})";
                accountLogo = BuildLogoUrl(r.AccountBankCode);
            }

            return new CashierPaymentItemDto
            {
                Id = r.Id,
                PatientId = r.PatientFolderId,
                PatientName = r.PatientName,
                PatientFileNo = r.PatientFileNo,
                PatientPhone = r.PatientPhone,
                ReceiptNumber = r.ReceiptNumber,
                Date = r.Date,
                Time = r.Time,
                PaidAt = r.PaidAt,
                Amount = r.Amount,
                PaymentMethodId = r.PaymentMethodId,
                PaymentMethodCode = r.PaymentMethodCode,
                PaymentMethodTitle = r.PaymentMethodTitle,
                PaymentMethodIcon = r.PaymentMethodIcon,
                IsRefund = r.IsRefund,
                IsDeposit = r.IsDeposit,
                Treatment = r.Treatment,
                Allocations = r.Allocations,
                Note = r.Note,
                Discount = r.Discount,
                DiscountPresetId = r.DiscountPresetId,
                DiscountTitle = r.DiscountTitle,
                AccountId = r.AccountId,
                AccountTitle = accountTitle,
                AccountBankLogoUrl = accountLogo,
                RefundTo = r.RefundTo
            };
        }).ToList();

        var totalAmount = totals?.TotalAmount ?? 0m;
        var totalRefund = totals?.TotalRefund ?? 0m;

        return new CashierTransactionsResultDto
        {
            Items = items,
            Total = totals?.Total ?? 0,
            Page = page,
            PageSize = pageSize,
            TotalAmount = totalAmount,
            TotalRefund = totalRefund,
            TotalDiscount = totals?.TotalDiscount ?? 0m,
            NetAmount = totalAmount - totalRefund
        };
    }

    private static bool TryParseFilterDate(string? raw, out DateTime gregorianDate)
    {
        gregorianDate = default;
        if (string.IsNullOrWhiteSpace(raw)) return false;

        // تبدیل ارقام فارسی و عربی به انگلیسی و یکدست‌سازی جداکننده
        var normalized = new string(raw.Trim().Select(ch => ch switch
        {
            >= '۰' and <= '۹' => (char)('0' + (ch - '۰')),
            >= '٠' and <= '٩' => (char)('0' + (ch - '٠')),
            '/' => '-',
            _ => ch
        }).ToArray());

        if (normalized.Length > 10)
            normalized = normalized[..10];

        var parts = normalized.Split('-');
        if (parts.Length == 3
            && int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var y)
            && int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var m)
            && int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var d))
        {
            try
            {
                if (y >= 1200 && y <= 1600)
                {
                    var pc = new PersianCalendar();
                    gregorianDate = pc.ToDateTime(y, m, d, 0, 0, 0, 0);
                    return true;
                }
                gregorianDate = new DateTime(y, m, d);
                return true;
            }
            catch
            {
                return false;
            }
        }

        return DateTime.TryParse(normalized, CultureInfo.InvariantCulture, DateTimeStyles.None, out gregorianDate);
    }

    public async Task<CashierDebtorsResultDto> GetDebtorsAsync(
        string? search,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 5, 100);

        var grouped = _ctx.PatientInvoices
            .AsNoTracking()
            .GroupBy(i => new
            {
                i.PatientFolderId,
                i.PatientFolder.FirstName,
                i.PatientFolder.LastName,
                i.PatientFolder.FileNo,
                i.PatientFolder.Phone
            })
            .Select(g => new DebtorItemDto
            {
                PatientId = g.Key.PatientFolderId,
                FullName = (g.Key.FirstName + " " + g.Key.LastName).Trim(),
                FileNo = g.Key.FileNo,
                Phone = g.Key.Phone,
                UnpaidInvoiceCount = g.Sum(x => x.RemainingAmount > 0m ? 1 : 0),
                TotalInvoiced = g.Sum(x => x.TotalAmount),
                TotalPaid = g.Sum(x => x.PaidAmount),
                TotalDebt = g.Sum(x => x.RemainingAmount),
                LastInvoiceDate = g.Max(x => x.InvoiceDate)
            })
            .Where(d => d.TotalDebt > 0m);

        var globalDebtorsCount = await _ctx.PatientInvoices
            .AsNoTracking()
            .Where(i => i.RemainingAmount > 0m)
            .Select(i => i.PatientFolderId)
            .Distinct()
            .CountAsync(ct);

        var globalTotalDebt = await _ctx.PatientInvoices
            .AsNoTracking()
            .Where(i => i.RemainingAmount > 0m)
            .SumAsync(i => (decimal?)i.RemainingAmount, ct) ?? 0m;

        var filtered = grouped;
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().Replace("ي", "ی").Replace("ك", "ک");
            filtered = filtered.Where(d =>
                d.FullName.Contains(term) ||
                d.FileNo.Contains(term) ||
                d.Phone.Contains(term));
        }

        var total = await filtered.CountAsync(ct);
        var items = await filtered
            .OrderByDescending(d => d.TotalDebt)
            .ThenBy(d => d.PatientId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new CashierDebtorsResultDto
        {
            Items = items,
            Total = total,
            Page = page,
            PageSize = pageSize,
            DebtorsCount = globalDebtorsCount,
            TotalDebt = globalTotalDebt
        };
    }

    public async Task<CashierChequesResultDto> GetAllChequesAsync(
        string? search,
        ChequeStatus? status,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 5, 100);

        var stats = await _ctx.PatientCheques
            .AsNoTracking()
            .GroupBy(_ => 1)
            .Select(g => new
            {
                PendingCount = g.Sum(x => x.Status == ChequeStatus.Pending ? 1 : 0),
                PendingAmount = g.Sum(x => x.Status == ChequeStatus.Pending ? x.Amount : 0m),
                PassedCount = g.Sum(x => x.Status == ChequeStatus.Passed ? 1 : 0),
                BouncedCount = g.Sum(x => x.Status == ChequeStatus.Bounced ? 1 : 0)
            })
            .FirstOrDefaultAsync(ct);

        var query = _ctx.PatientCheques
            .AsNoTracking()
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(c => c.Status == status.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().Replace("ي", "ی").Replace("ك", "ک");
            query = query.Where(c =>
                c.Number.Contains(term) ||
                c.Bank.Name.Contains(term) ||
                (c.Note != null && c.Note.Contains(term)) ||
                (c.PatientFolder.FirstName + " " + c.PatientFolder.LastName).Contains(term) ||
                c.PatientFolder.Phone.Contains(term) ||
                c.PatientFolder.FileNo.Contains(term));
        }

        var total = await query.CountAsync(ct);
        var rows = await query
            .OrderBy(c => c.Status == ChequeStatus.Pending ? 0 : c.Status == ChequeStatus.Bounced ? 1 : 2)
            .ThenByDescending(c => c.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new
            {
                c.Id,
                c.PatientFolderId,
                PatientName = (c.PatientFolder.FirstName + " " + c.PatientFolder.LastName).Trim(),
                PatientFileNo = c.PatientFolder.FileNo,
                PatientPhone = c.PatientFolder.Phone,
                c.Number,
                c.BankId,
                BankName = c.Bank.Name,
                BankCode = c.Bank.Code,
                BankColor = c.Bank.Color,
                c.Amount,
                c.DueDate,
                c.Status,
                c.Note
            })
            .ToListAsync(ct);

        var items = rows.Select(c => new CashierChequeItemDto
        {
            Id = c.Id,
            PatientId = c.PatientFolderId,
            PatientName = c.PatientName,
            PatientFileNo = c.PatientFileNo,
            PatientPhone = c.PatientPhone,
            Number = c.Number,
            BankId = c.BankId,
            BankName = c.BankName,
            BankLogoUrl = BuildLogoUrl(c.BankCode),
            BankColor = c.BankColor,
            Amount = c.Amount,
            DueDate = c.DueDate,
            Status = c.Status,
            Note = c.Note
        }).ToList();

        return new CashierChequesResultDto
        {
            Items = items,
            Total = total,
            Page = page,
            PageSize = pageSize,
            PendingCount = stats?.PendingCount ?? 0,
            PendingAmount = stats?.PendingAmount ?? 0m,
            PassedCount = stats?.PassedCount ?? 0,
            BouncedCount = stats?.BouncedCount ?? 0
        };
    }

    public async Task<CashierInstallmentsResultDto> GetAllInstallmentsAsync(
        string? search,
        InstallmentStatus? status,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 5, 100);

        var stats = await _ctx.PatientInstallments
            .AsNoTracking()
            .GroupBy(_ => 1)
            .Select(g => new
            {
                PendingCount = g.Sum(x => x.Status == InstallmentStatus.Pending ? 1 : 0),
                OverdueCount = g.Sum(x => x.Status == InstallmentStatus.Overdue ? 1 : 0),
                PaidCount = g.Sum(x => x.Status == InstallmentStatus.Paid ? 1 : 0),
                PendingAmount = g.Sum(x =>
                    x.Status == InstallmentStatus.Pending || x.Status == InstallmentStatus.Overdue
                        ? x.Amount
                        : 0m)
            })
            .FirstOrDefaultAsync(ct);

        var query = _ctx.PatientInstallments
            .AsNoTracking()
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(i => i.Status == status.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().Replace("ي", "ی").Replace("ك", "ک");
            query = query.Where(i =>
                i.Treatment.Contains(term) ||
                i.PlanId.Contains(term) ||
                (i.PatientFolder.FirstName + " " + i.PatientFolder.LastName).Contains(term) ||
                i.PatientFolder.Phone.Contains(term) ||
                i.PatientFolder.FileNo.Contains(term));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(i => i.Status == InstallmentStatus.Overdue ? 0 : i.Status == InstallmentStatus.Pending ? 1 : 2)
            .ThenBy(i => i.DueDate)
            .ThenBy(i => i.Number)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(i => new CashierInstallmentItemDto
            {
                Id = i.Id,
                PatientId = i.PatientFolderId,
                PatientName = (i.PatientFolder.FirstName + " " + i.PatientFolder.LastName).Trim(),
                PatientFileNo = i.PatientFolder.FileNo,
                PatientPhone = i.PatientFolder.Phone,
                PlanId = i.PlanId,
                Treatment = i.Treatment,
                Number = i.Number,
                Total = i.Total,
                Amount = i.Amount,
                DueDate = i.DueDate,
                Status = i.Status
            })
            .ToListAsync(ct);

        return new CashierInstallmentsResultDto
        {
            Items = items,
            Total = total,
            Page = page,
            PageSize = pageSize,
            PendingCount = stats?.PendingCount ?? 0,
            OverdueCount = stats?.OverdueCount ?? 0,
            PaidCount = stats?.PaidCount ?? 0,
            PendingAmount = stats?.PendingAmount ?? 0m
        };
    }

    public async Task<List<AppNotificationDto>> GetFinancialNotificationsAsync(
        string? role,
        CancellationToken ct = default)
    {
        var isPrivileged = string.IsNullOrWhiteSpace(role)
            || role.Contains("Admin", StringComparison.OrdinalIgnoreCase)
            || role.Contains("Manager", StringComparison.OrdinalIgnoreCase)
            || role.Contains("Doctor", StringComparison.OrdinalIgnoreCase)
            || role.Contains("Financial", StringComparison.OrdinalIgnoreCase)
            || role.Contains("مدیر", StringComparison.OrdinalIgnoreCase)
            || role.Contains("دکتر", StringComparison.OrdinalIgnoreCase)
            || role.Contains("پزشک", StringComparison.OrdinalIgnoreCase)
            || role.Contains("مالی", StringComparison.OrdinalIgnoreCase);

        var nowLocal = DateTimeOffset.Now;
        var todayStartUtc = new DateTimeOffset(nowLocal.Date, nowLocal.Offset).UtcDateTime;
        var tomorrowStartUtc = new DateTimeOffset(nowLocal.Date.AddDays(1), nowLocal.Offset).UtcDateTime;
        var pc = new PersianCalendar();
        var jy = pc.GetYear(nowLocal.Date);
        var jm = pc.GetMonth(nowLocal.Date);
        var jd = pc.GetDayOfMonth(nowLocal.Date);
        var todayJalaliDash = $"{jy:0000}-{jm:00}-{jd:00}";
        var todayJalaliSlash = $"{jy:0000}/{jm:00}/{jd:00}";
        var notifications = new List<AppNotificationDto>();

        // ۱. نوبت‌های امروز (یادآوری برای مدیر، پزشک و منشی + پیشنهاد پیامک)
        var todayAppointments = await _ctx.Appointments
            .AsNoTracking()
            .Where(a =>
                (a.Status == AppointmentStatus.Scheduled || a.Status == AppointmentStatus.Moved) &&
                (a.Date == todayJalaliDash
                    || a.Date == todayJalaliSlash
                    || ((a.Date == null || a.Date == "") && a.ScheduledAt >= todayStartUtc && a.ScheduledAt < tomorrowStartUtc)))
            .OrderBy(a => a.Time)
            .ThenBy(a => a.ScheduledAt)
            .Take(15)
            .Select(a => new
            {
                a.Id,
                a.PatientFolderId,
                PatientName = (a.PatientFolder.FirstName + " " + a.PatientFolder.LastName).Trim(),
                PatientPhone = a.PatientFolder.Phone,
                DoctorName = ((a.Doctor.User.FirstName ?? "") + " " + (a.Doctor.User.LastName ?? "")).Trim(),
                a.Time,
                a.VisitType,
                a.TreatmentPlanTitle,
                a.ScheduledAt
            })
            .ToListAsync(ct);

        foreach (var a in todayAppointments)
        {
            var timeStr = !string.IsNullOrWhiteSpace(a.Time)
                ? a.Time.Trim()
                : a.ScheduledAt.ToLocalTime().ToString("HH:mm");
            var doctorPart = !string.IsNullOrWhiteSpace(a.DoctorName) ? $" · دکتر {a.DoctorName}" : "";
            var visitPart = !string.IsNullOrWhiteSpace(a.VisitType)
                ? a.VisitType
                : (!string.IsNullOrWhiteSpace(a.TreatmentPlanTitle) ? a.TreatmentPlanTitle : "ویزیت");

            notifications.Add(new AppNotificationDto
            {
                Id = $"appt-{a.Id}",
                Category = "appointment",
                Severity = "info",
                Title = $"نوبت امروز ساعت {timeStr}",
                Message = $"{a.PatientName} — {visitPart}{doctorPart}",
                Essential = true,
                PatientId = a.PatientFolderId,
                PatientName = a.PatientName,
                Phone = a.PatientPhone,
                SmsSuggested = true,
                DueDate = todayJalaliSlash,
                CreatedAt = a.ScheduledAt,
                Route = "/Appointment-List"
            });
        }

        // ۱.۵ سفارش‌های لابراتوار آماده تحویل، امروز موعد تحویل یا سررسیدگذشته (مدیر، پزشک و منشی)
        var labOrdersAlert = await _ctx.LabOrders
            .AsNoTracking()
            .Where(o =>
                o.Status == LabOrderStatus.Ready ||
                (o.Status != LabOrderStatus.Delivered &&
                 o.Status != LabOrderStatus.Cancelled &&
                 string.Compare(o.DueDate, todayJalaliDash) <= 0))
            .OrderByDescending(o => o.Status == LabOrderStatus.Ready)
            .ThenBy(o => o.DueDate)
            .Take(12)
            .Select(o => new
            {
                o.Id,
                o.OrderNumber,
                o.PatientFolderId,
                PatientName = (o.PatientFolder.FirstName + " " + o.PatientFolder.LastName).Trim(),
                PatientPhone = o.PatientFolder.Phone,
                LabName = o.Laboratory.Name,
                o.DueDate,
                o.DueTime,
                o.Status,
                o.ReadyAt,
                o.CreatedAt
            })
            .ToListAsync(ct);

        foreach (var l in labOrdersAlert)
        {
            var isReady = l.Status == LabOrderStatus.Ready;
            var isOverdue = !isReady && string.CompareOrdinal(l.DueDate, todayJalaliDash) < 0;
            var timePart = !string.IsNullOrWhiteSpace(l.DueTime) ? $" ساعت {l.DueTime}" : "";
            notifications.Add(new AppNotificationDto
            {
                Id = $"lab-{l.Id}-{l.Status}",
                Category = "lab",
                Severity = isReady ? "success" : (isOverdue ? "danger" : "warning"),
                Title = isReady
                    ? "سفارش لابراتوار آماده شد"
                    : (isOverdue ? "تأخیر در آماده‌سازی سفارش لابراتوار" : "موعد تحویل لابراتوار امروز"),
                Message = $"{l.OrderNumber} — {l.PatientName} ({l.LabName}) · تحویل: {l.DueDate.Replace('-', '/')}{timePart}",
                Essential = true,
                PatientId = l.PatientFolderId,
                PatientName = l.PatientName,
                Phone = l.PatientPhone,
                SmsSuggested = true,
                DueDate = l.DueDate,
                CreatedAt = l.ReadyAt ?? l.CreatedAt,
                Route = "/Lab-Management"
            });
        }

        // ۲. چک‌های در انتظار یا برگشتی (ضروری برای مدیر، پزشک و منشی + پیشنهاد پیامک)
        var cheques = await _ctx.PatientCheques
            .AsNoTracking()
            .Where(c => c.Status == ChequeStatus.Pending || c.Status == ChequeStatus.Bounced)
            .OrderByDescending(c => c.Status == ChequeStatus.Bounced)
            .ThenBy(c => c.DueDate)
            .Take(10)
            .Select(c => new
            {
                c.Id,
                c.PatientFolderId,
                PatientName = (c.PatientFolder.FirstName + " " + c.PatientFolder.LastName).Trim(),
                PatientPhone = c.PatientFolder.Phone,
                BankName = c.Bank.Name,
                c.Number,
                c.Amount,
                c.DueDate,
                c.Status,
                c.CreatedAt
            })
            .ToListAsync(ct);

        foreach (var c in cheques)
        {
            var bounced = c.Status == ChequeStatus.Bounced;
            notifications.Add(new AppNotificationDto
            {
                Id = $"chq-{c.Id}-{(int)c.Status}",
                Category = "cheque",
                Severity = bounced ? "danger" : "warning",
                Title = bounced ? "هشدار چک برگشتی" : "یادآوری سررسید چک",
                Message = $"چک {c.BankName} شماره {c.Number} ({c.PatientName}) — سررسید: {c.DueDate}",
                Essential = true,
                PatientId = c.PatientFolderId,
                PatientName = c.PatientName,
                Phone = c.PatientPhone,
                SmsSuggested = true,
                DueDate = c.DueDate,
                Amount = c.Amount,
                CreatedAt = c.CreatedAt,
                Route = "/Payment-Transaction"
            });
        }

        // ۳. بدهکاران (مدیر/پزشک تا ۸ نفر، منشی تا ۵ نفر برای پیگیری و پیامک)
        var debtors = await _ctx.PatientInvoices
            .AsNoTracking()
            .Where(i => i.RemainingAmount > 0m)
            .GroupBy(i => new
            {
                i.PatientFolderId,
                i.PatientFolder.FirstName,
                i.PatientFolder.LastName,
                i.PatientFolder.Phone
            })
            .Select(g => new
            {
                PatientId = g.Key.PatientFolderId,
                PatientName = (g.Key.FirstName + " " + g.Key.LastName).Trim(),
                PatientPhone = g.Key.Phone,
                UnpaidCount = g.Count(),
                TotalDebt = g.Sum(x => x.RemainingAmount),
                LastInvoiceDate = g.Max(x => x.InvoiceDate)
            })
            .OrderByDescending(d => d.TotalDebt)
            .Take(isPrivileged ? 8 : 5)
            .ToListAsync(ct);

        foreach (var d in debtors)
        {
            notifications.Add(new AppNotificationDto
            {
                Id = $"debt-{d.PatientId}-{(long)d.TotalDebt}",
                Category = "debtor",
                Severity = "warning",
                Title = "یادآوری بدهی بیمار",
                Message = $"{d.PatientName} — {d.UnpaidCount} فاکتور تسویه‌نشده",
                Essential = false,
                PatientId = d.PatientId,
                PatientName = d.PatientName,
                Phone = d.PatientPhone,
                SmsSuggested = true,
                DueDate = d.LastInvoiceDate,
                Amount = d.TotalDebt,
                CreatedAt = todayStartUtc.AddMinutes(-1),
                Route = "/Payment-Transaction"
            });
        }

        // ۴. اقساط معوق یا در انتظار (معوق برای همه، در انتظار برای مدیر/پزشک)
        var instQuery = _ctx.PatientInstallments
            .AsNoTracking()
            .Where(i => isPrivileged
                ? (i.Status == InstallmentStatus.Overdue || i.Status == InstallmentStatus.Pending)
                : i.Status == InstallmentStatus.Overdue);

        var installments = await instQuery
            .OrderByDescending(i => i.Status == InstallmentStatus.Overdue)
            .ThenBy(i => i.DueDate)
            .Take(8)
            .Select(i => new
            {
                i.Id,
                i.PatientFolderId,
                PatientName = (i.PatientFolder.FirstName + " " + i.PatientFolder.LastName).Trim(),
                PatientPhone = i.PatientFolder.Phone,
                i.Treatment,
                i.Number,
                i.Total,
                i.Amount,
                i.DueDate,
                i.Status,
                i.CreatedAt
            })
            .ToListAsync(ct);

        foreach (var i in installments)
        {
            var overdue = i.Status == InstallmentStatus.Overdue;
            notifications.Add(new AppNotificationDto
            {
                Id = $"inst-{i.Id}-{(int)i.Status}",
                Category = "installment",
                Severity = overdue ? "danger" : "warning",
                Title = overdue ? "قسط معوق بیمار" : "یادآوری قسط در انتظار",
                Message = $"قسط {i.Number} از {i.Total} ({i.PatientName}) — {i.Treatment} · سررسید: {i.DueDate}",
                Essential = overdue,
                PatientId = i.PatientFolderId,
                PatientName = i.PatientName,
                Phone = i.PatientPhone,
                SmsSuggested = overdue,
                DueDate = i.DueDate,
                Amount = i.Amount,
                CreatedAt = i.CreatedAt,
                Route = "/Payment-Transaction"
            });
        }

        // ۵. پرداخت‌ها و بازگشت وجه امروز (همه برای مدیر/پزشک، بازگشت‌ها برای منشی هم نمایش داده می‌شود)
        var payQuery = _ctx.PatientPayments
            .AsNoTracking()
            .Where(p => p.PaidAt >= todayStartUtc);

        if (!isPrivileged)
            payQuery = payQuery.Where(p => p.PaymentMethod.IsRefund);

        var recentPayments = await payQuery
            .OrderByDescending(p => p.PaidAt)
            .Take(10)
            .Select(p => new
            {
                p.Id,
                p.PatientFolderId,
                PatientName = (p.PatientFolder.FirstName + " " + p.PatientFolder.LastName).Trim(),
                PatientPhone = p.PatientFolder.Phone,
                MethodTitle = p.PaymentMethod.Title,
                IsRefund = p.PaymentMethod.IsRefund,
                IsDeposit = p.PaymentMethod.IsDeposit,
                p.Amount,
                p.Treatment,
                p.PaidAt
            })
            .ToListAsync(ct);

        foreach (var p in recentPayments)
        {
            notifications.Add(new AppNotificationDto
            {
                Id = $"pay-{p.Id}",
                Category = p.IsRefund ? "refund" : "payment",
                Severity = p.IsRefund ? "danger" : "success",
                Title = p.IsRefund ? "بازگشت وجه ثبت شد" : p.IsDeposit ? "بیعانه جدید ثبت شد" : "پرداخت جدید ثبت شد",
                Message = $"{p.PatientName} — {p.MethodTitle} · {p.Treatment}",
                Essential = p.IsRefund,
                PatientId = p.PatientFolderId,
                PatientName = p.PatientName,
                Phone = p.PatientPhone,
                SmsSuggested = true,
                Amount = p.Amount,
                CreatedAt = p.PaidAt,
                Route = "/Payment-Transaction"
            });
        }

        return notifications
            .OrderByDescending(n => n.Essential)
            .ThenByDescending(n => n.CreatedAt)
            .Take(50)
            .ToList();
    }
}