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
}