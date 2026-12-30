using DentalManager.Application.DTOs.Odontogram;
using DentalManager.Application.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace DentalManager.Core.Services;

public class OdontogramService : IOdontogramService
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    private readonly DentalContext _ctx;
    private readonly IPaymentService _paymentService;

    public OdontogramService(DentalContext ctx, IPaymentService paymentService)
    {
        _ctx = ctx;
        _paymentService = paymentService;
    }

    public async Task<PatientChartBundleDto> GetPatientBundleAsync(long patientId, CancellationToken ct = default)
    {
        var plans = await _ctx.TreatmentPlans
            .AsNoTracking()
            .Where(p => p.PatientFolderId == patientId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(ct);

        var sessions = await _ctx.TreatmentSessions
            .AsNoTracking()
            .Where(s => s.PatientFolderId == patientId)
            .OrderByDescending(s => s.SessionDate)
            .ToListAsync(ct);

        var records = await _ctx.OdontogramRecords
            .AsNoTracking()
            .Where(r => r.PatientFolderId == patientId)
            .OrderBy(r => r.CreatedAt)
            .ToListAsync(ct);

        var doneSessionIds = records
            .Where(r => r.Kind == "treatment" && r.Status == "done" && !string.IsNullOrWhiteSpace(r.SessionId))
            .Select(r => r.SessionId!)
            .ToHashSet();

        var sessionDtos = sessions.Select(s =>
        {
            var dto = MapSession(s);
            if (dto.Status == "scheduled" && doneSessionIds.Contains(dto.Id))
                dto.Status = "done";
            return dto;
        }).ToList();

        return new PatientChartBundleDto
        {
            Plans = plans.Select(MapPlan).ToList(),
            Sessions = sessionDtos,
            Records = records.Select(MapRecord).ToList()
        };
    }

    // ═══ Plans ═══
    public async Task<TreatmentPlanDto> UpsertPlanAsync(long patientId, TreatmentPlanDto dto, CancellationToken ct = default)
    {
        var id = string.IsNullOrWhiteSpace(dto.Id) ? $"plan_{Guid.NewGuid():N}" : dto.Id;
        var entity = await _ctx.TreatmentPlans.FirstOrDefaultAsync(p => p.Id == id, ct);

        if (entity == null)
        {
            entity = new TreatmentPlan { Id = id, PatientFolderId = patientId, CreatedAt = DateTime.UtcNow };
            _ctx.TreatmentPlans.Add(entity);
        }

        entity.Title = dto.Title;
        entity.Description = dto.Description;
        entity.StartDate = dto.StartDate;
        entity.EndDate = dto.EndDate;
        entity.Status = string.IsNullOrWhiteSpace(dto.Status) ? "planned" : dto.Status;
        entity.ToothNosJson = dto.ToothNos?.Count > 0 ? JsonSerializer.Serialize(dto.ToothNos, JsonOpts) : null;
        entity.DoctorId = dto.DoctorId;
        entity.Color = dto.Color;
        entity.UpdatedAt = DateTime.UtcNow;

        await _ctx.SaveChangesAsync(ct);
        return MapPlan(entity);
    }

    public async Task DeletePlanAsync(string planId, CancellationToken ct = default)
    {
        var sessions = await _ctx.TreatmentSessions.Where(s => s.PlanId == planId).ToListAsync(ct);
        var plan = await _ctx.TreatmentPlans.FirstOrDefaultAsync(p => p.Id == planId, ct);

        long? patientId = plan?.PatientFolderId ?? sessions.FirstOrDefault()?.PatientFolderId;

        if (sessions.Count > 0) _ctx.TreatmentSessions.RemoveRange(sessions);
        if (plan != null) _ctx.TreatmentPlans.Remove(plan);

        await _ctx.SaveChangesAsync(ct);

        if (patientId.HasValue)
            await _paymentService.SyncPatientInvoicesAsync(patientId.Value, ct);
    }

    // ═══ Sessions ═══
    public async Task<TreatmentSessionDto> UpsertSessionAsync(long patientId, TreatmentSessionDto dto, CancellationToken ct = default)
    {
        var id = string.IsNullOrWhiteSpace(dto.Id) ? $"sess_{Guid.NewGuid():N}" : dto.Id;
        var entity = await _ctx.TreatmentSessions.FirstOrDefaultAsync(s => s.Id == id, ct);

        if (entity == null)
        {
            entity = new TreatmentSession { Id = id, PatientFolderId = patientId, CreatedAt = DateTime.UtcNow };
            _ctx.TreatmentSessions.Add(entity);
        }

        entity.PlanId = string.IsNullOrWhiteSpace(dto.PlanId) ? null : dto.PlanId;
        entity.AppointmentId = dto.AppointmentId ?? entity.AppointmentId;
        entity.SessionNumber = dto.SessionNumber;
        entity.Title = dto.Title;
        entity.SessionDate = dto.SessionDate;
        entity.SessionTime = dto.SessionTime;
        entity.Status = string.IsNullOrWhiteSpace(dto.Status) ? "scheduled" : dto.Status;
        entity.DoctorId = dto.DoctorId;
        entity.AssistantId = dto.AssistantId;
        entity.Note = dto.Note;
        entity.DiscountType = dto.DiscountType;
        entity.DiscountValue = dto.DiscountValue;
        entity.DiscountReason = dto.DiscountReason;
        entity.InsuranceType = dto.InsuranceType;
        entity.InsuranceValue = dto.InsuranceValue;
        entity.InsuranceName = dto.InsuranceName;
        entity.UpdatedAt = DateTime.UtcNow;

        if (entity.AppointmentId.HasValue)
        {
            var appt = await _ctx.Appointments
                .FirstOrDefaultAsync(a => a.Id == entity.AppointmentId.Value, ct);

            if (appt != null)
            {
                appt.TreatmentSessionId = entity.Id;
                if (entity.Status == "done" &&
                    (appt.Status == AppointmentStatus.Scheduled || appt.Status == AppointmentStatus.Moved))
                {
                    appt.Status = AppointmentStatus.Completed;
                    appt.CompletedNote ??= "مراجعه و ثبت درمان";
                }
                appt.UpdatedAt = DateTime.UtcNow;
            }
        }

        await _ctx.SaveChangesAsync(ct);
        await _paymentService.SyncPatientInvoicesAsync(patientId, ct);
        return MapSession(entity);
    }

    public async Task DeleteSessionAsync(string sessionId, CancellationToken ct = default)
    {
        var sess = await _ctx.TreatmentSessions.FirstOrDefaultAsync(s => s.Id == sessionId, ct);
        if (sess != null)
        {
            var patientId = sess.PatientFolderId;
            _ctx.TreatmentSessions.Remove(sess);
            await _ctx.SaveChangesAsync(ct);
            await _paymentService.SyncPatientInvoicesAsync(patientId, ct);
        }
    }

    // ═══ Records ═══
    public async Task<OdontogramRecordDto> UpsertRecordAsync(long patientId, OdontogramRecordDto dto, CancellationToken ct = default)
    {
        var id = string.IsNullOrWhiteSpace(dto.Id) ? $"rec_{Guid.NewGuid():N}" : dto.Id;
        var entity = await _ctx.OdontogramRecords.FirstOrDefaultAsync(r => r.Id == id, ct);
        bool couldAffectInvoicesBefore = entity != null
            && entity.Kind != "status"
            && (entity.Price > 0m || (entity.PatientAmount ?? 0m) > 0m);

        if (entity == null)
        {
            entity = new OdontogramRecord { Id = id, PatientFolderId = patientId, CreatedAt = DateTime.UtcNow };
            _ctx.OdontogramRecords.Add(entity);
        }

        entity.Kind = dto.Kind;
        entity.ToothNo = dto.ToothNo;
        entity.Date = dto.Date;
        entity.Note = dto.Note;
        entity.Operator = dto.Operator;
        entity.GroupId = dto.GroupId;
        entity.ItemId = dto.ItemId;
        entity.ValueJson = dto.Value.HasValue ? dto.Value.Value.GetRawText() : null;
        entity.TreatmentId = dto.TreatmentId;
        entity.TreatmentLabel = dto.TreatmentLabel;
        entity.Category = dto.Category;
        entity.Surface = dto.Surface;
        entity.Material = dto.Material;
        entity.PlanLabel = dto.PlanLabel;
        entity.ClinicalDx = dto.ClinicalDx;
        entity.DxValue = dto.DxValue;
        entity.Price = dto.Price;
        entity.Status = dto.Status;
        entity.PlanId = dto.PlanId;
        entity.PlanTitle = dto.PlanTitle;
        entity.SessionId = dto.SessionId;
        entity.SessionDate = dto.SessionDate;
        entity.SessionTime = dto.SessionTime;
        entity.DoctorId = dto.DoctorId;
        entity.AssistantId = dto.AssistantId;
        entity.Time = dto.Time;
        entity.DiscountType = dto.DiscountType;
        entity.DiscountValue = dto.DiscountValue;
        entity.DiscountReason = dto.DiscountReason;
        entity.DiscountAmount = dto.DiscountAmount;
        entity.InsuranceType = dto.InsuranceType;
        entity.InsuranceValue = dto.InsuranceValue;
        entity.InsuranceName = dto.InsuranceName;
        entity.InsuranceAmount = dto.InsuranceAmount;
        entity.PatientAmount = dto.PatientAmount;
        entity.RadiographId = dto.RadiographId;

        if (entity.Kind == "treatment"
            && entity.Status == "done"
            && !string.IsNullOrWhiteSpace(entity.SessionId))
        {
            var session = await _ctx.TreatmentSessions
                .FirstOrDefaultAsync(s => s.Id == entity.SessionId, ct);

            if (session != null)
            {
                if (session.Status == "scheduled")
                {
                    session.Status = "done";
                    if (!string.IsNullOrWhiteSpace(dto.Date))
                        session.SessionDate = dto.Date;
                    if (!string.IsNullOrWhiteSpace(dto.Time))
                        session.SessionTime = dto.Time;
                    else if (!string.IsNullOrWhiteSpace(dto.SessionTime))
                        session.SessionTime = dto.SessionTime;
                    session.UpdatedAt = DateTime.UtcNow;
                }

                if (session.AppointmentId.HasValue)
                {
                    var appt = await _ctx.Appointments
                        .FirstOrDefaultAsync(a => a.Id == session.AppointmentId.Value, ct);
                    if (appt != null &&
                        (appt.Status == AppointmentStatus.Scheduled || appt.Status == AppointmentStatus.Moved))
                    {
                        appt.Status = AppointmentStatus.Completed;
                        appt.CompletedNote ??= "مراجعه و ثبت درمان";
                        appt.UpdatedAt = DateTime.UtcNow;
                    }
                }
            }
        }

        await _ctx.SaveChangesAsync(ct);

        bool couldAffectInvoicesAfter = entity.Kind != "status"
            && (entity.Price > 0m || (entity.PatientAmount ?? 0m) > 0m);

        if (couldAffectInvoicesBefore || couldAffectInvoicesAfter)
            await _paymentService.SyncPatientInvoicesAsync(patientId, ct);

        return MapRecord(entity);
    }

    public async Task DeleteRecordAsync(string recordId, CancellationToken ct = default)
    {
        var rec = await _ctx.OdontogramRecords.FirstOrDefaultAsync(r => r.Id == recordId, ct);
        if (rec != null)
        {
            var patientId = rec.PatientFolderId;
            bool couldAffectInvoices = rec.Kind != "status"
                && (rec.Price > 0m || (rec.PatientAmount ?? 0m) > 0m);

            _ctx.OdontogramRecords.Remove(rec);
            await _ctx.SaveChangesAsync(ct);

            if (couldAffectInvoices)
                await _paymentService.SyncPatientInvoicesAsync(patientId, ct);
        }
    }

    // ═══ Mappers ═══
    private static TreatmentPlanDto MapPlan(TreatmentPlan p)
    {
        List<int> teeth = new();
        if (!string.IsNullOrEmpty(p.ToothNosJson))
        {
            try { teeth = JsonSerializer.Deserialize<List<int>>(p.ToothNosJson, JsonOpts) ?? new(); } catch { }
        }
        return new TreatmentPlanDto
        {
            Id = p.Id,
            PatientId = p.PatientFolderId.ToString(),
            Title = p.Title,
            Description = p.Description,
            StartDate = p.StartDate,
            EndDate = p.EndDate,
            Status = p.Status,
            ToothNos = teeth,
            DoctorId = p.DoctorId,
            Color = p.Color,
            CreatedAt = new DateTimeOffset(p.CreatedAt).ToUnixTimeMilliseconds(),
            UpdatedAt = new DateTimeOffset(p.UpdatedAt).ToUnixTimeMilliseconds()
        };
    }

    private static TreatmentSessionDto MapSession(TreatmentSession s) => new()
    {
        Id = s.Id,
        PatientId = s.PatientFolderId.ToString(),
        PlanId = s.PlanId,
        AppointmentId = s.AppointmentId,
        SessionNumber = s.SessionNumber,
        Title = s.Title,
        SessionDate = s.SessionDate,
        SessionTime = s.SessionTime,
        Status = s.Status,
        DoctorId = s.DoctorId,
        AssistantId = s.AssistantId,
        Note = s.Note,
        DiscountType = s.DiscountType,
        DiscountValue = s.DiscountValue,
        DiscountReason = s.DiscountReason,
        InsuranceType = s.InsuranceType,
        InsuranceValue = s.InsuranceValue,
        InsuranceName = s.InsuranceName,
        CreatedAt = new DateTimeOffset(s.CreatedAt).ToUnixTimeMilliseconds(),
        UpdatedAt = new DateTimeOffset(s.UpdatedAt).ToUnixTimeMilliseconds()
    };

    private static OdontogramRecordDto MapRecord(OdontogramRecord r)
    {
        JsonElement? val = null;
        if (!string.IsNullOrEmpty(r.ValueJson))
        {
            try { val = JsonDocument.Parse(r.ValueJson).RootElement.Clone(); } catch { }
        }
        return new OdontogramRecordDto
        {
            Id = r.Id,
            Kind = r.Kind,
            PatientId = r.PatientFolderId.ToString(),
            ToothNo = r.ToothNo,
            Date = r.Date,
            Note = r.Note ?? "",
            Operator = r.Operator,
            CreatedAt = new DateTimeOffset(r.CreatedAt).ToUnixTimeMilliseconds(),
            GroupId = r.GroupId,
            ItemId = r.ItemId,
            Value = val,
            TreatmentId = r.TreatmentId,
            TreatmentLabel = r.TreatmentLabel,
            Category = r.Category,
            Surface = r.Surface,
            Material = r.Material,
            PlanLabel = r.PlanLabel,
            ClinicalDx = r.ClinicalDx,
            DxValue = r.DxValue,
            Price = r.Price,
            Status = r.Status,
            PlanId = r.PlanId,
            PlanTitle = r.PlanTitle,
            SessionId = r.SessionId,
            SessionDate = r.SessionDate,
            SessionTime = r.SessionTime,
            DoctorId = r.DoctorId,
            AssistantId = r.AssistantId,
            Time = r.Time,
            DiscountType = r.DiscountType,
            DiscountValue = r.DiscountValue,
            DiscountReason = r.DiscountReason,
            DiscountAmount = r.DiscountAmount,
            InsuranceType = r.InsuranceType,
            InsuranceValue = r.InsuranceValue,
            InsuranceName = r.InsuranceName,
            InsuranceAmount = r.InsuranceAmount,
            PatientAmount = r.PatientAmount,
            RadiographId = r.RadiographId
        };
    }
}