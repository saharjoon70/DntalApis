using System.Globalization;
using DentalManager.Application.DTOs.Appointments;
using DentalManager.Application.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Core.Services;

public class AppointmentService : IAppointmentService
{
    private readonly DentalContext _ctx;

    public AppointmentService(DentalContext ctx) => _ctx = ctx;

    public async Task<List<AppointmentDto>> GetListAsync(AppointmentQueryDto q, CancellationToken ct = default)
    {
        var query = _ctx.Appointments
            .AsNoTracking()
            .AsQueryable();

        if (q.DoctorId.HasValue)
            query = query.Where(a => a.DoctorId == q.DoctorId.Value);

        if (q.PatientId.HasValue)
            query = query.Where(a => a.PatientFolderId == q.PatientId.Value);

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim();
            query = query.Where(a =>
                (a.PatientFolder.FirstName + " " + a.PatientFolder.LastName).Contains(s) ||
                a.PatientFolder.Phone.Contains(s) ||
                (a.VisitType != null && a.VisitType.Contains(s)));
        }

        // فیلتر تاریخ/ماه در سطح SQL (با حفظ سازگاری کامل با رکوردهای قدیمی بدون تاریخ متنی)
        if (!string.IsNullOrWhiteSpace(q.MonthPrefix))
        {
            var prefix = q.MonthPrefix.Trim();
            query = query.Where(a => a.Date == null || a.Date == "" || a.Date.StartsWith(prefix));
        }

        if (!string.IsNullOrWhiteSpace(q.Date))
        {
            var exactDate = q.Date.Trim();
            query = query.Where(a => a.Date == null || a.Date == "" || a.Date == exactDate);
        }

        var mapped = await ProjectAppointments(query.OrderBy(a => a.ScheduledAt)).ToListAsync(ct);

        foreach (var dto in mapped)
            NormalizeDateTime(dto);

        if (!string.IsNullOrWhiteSpace(q.MonthPrefix))
            mapped = mapped.Where(a => a.Date.StartsWith(q.MonthPrefix.Trim())).ToList();

        if (!string.IsNullOrWhiteSpace(q.Date))
            mapped = mapped.Where(a => a.Date == q.Date.Trim()).ToList();

        return mapped
            .OrderBy(a => a.Date)
            .ThenBy(a => a.Time)
            .ToList();
    }

    public async Task<AppointmentDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var dto = await ProjectAppointments(_ctx.Appointments.AsNoTracking().Where(x => x.Id == id))
            .FirstOrDefaultAsync(ct);

        if (dto != null)
            NormalizeDateTime(dto);

        return dto;
    }

    public async Task<AppointmentDto> CreateAsync(AppointmentCreateDto dto, CancellationToken ct = default)
    {
        var hasConflict = await _ctx.Appointments.AnyAsync(a =>
            a.DoctorId == dto.DoctorId &&
            a.Date == dto.Date &&
            a.Time == dto.Time &&
            (a.Status == AppointmentStatus.Scheduled || a.Status == AppointmentStatus.Moved), ct);

        if (hasConflict)
            throw new InvalidOperationException("این ساعت برای پزشک انتخاب‌شده قبلاً رزرو شده است.");

        var entity = new Appointment
        {
            PatientFolderId = dto.PatientId,
            DoctorId = dto.DoctorId,
            ServiceId = dto.ServiceId,
            Date = dto.Date,
            Time = dto.Time,
            DurationMinutes = dto.DurationMinutes > 0 ? dto.DurationMinutes : 30,
            ScheduledAt = dto.ScheduledAt ?? PersianToGregorian(dto.Date, dto.Time),
            Status = AppointmentStatus.Scheduled,
            VisitType = dto.TreatmentTitle,
            TreatmentPlanTitle = dto.TreatmentPlanTitle,
            SessionNumber = dto.SessionNumber,
            TotalSessions = dto.TotalSessions,
            Notes = dto.Note,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _ctx.Appointments.Add(entity);
        await _ctx.SaveChangesAsync(ct);

        return await GetByIdAsync(entity.Id, ct) ?? Map(entity);
    }

    public async Task<AppointmentDto> UpdateAsync(int id, AppointmentUpdateDto dto, CancellationToken ct = default)
    {
        var a = await _ctx.Appointments.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new KeyNotFoundException($"Appointment {id} not found");

        var targetDoctorId = dto.DoctorId ?? a.DoctorId;
        var targetDate = dto.Date ?? a.Date;
        var targetTime = dto.Time ?? a.Time;

        var hasConflict = await _ctx.Appointments.AnyAsync(x =>
            x.Id != id &&
            x.DoctorId == targetDoctorId &&
            x.Date == targetDate &&
            x.Time == targetTime &&
            (x.Status == AppointmentStatus.Scheduled || x.Status == AppointmentStatus.Moved), ct);

        if (hasConflict)
            throw new InvalidOperationException("این ساعت برای پزشک انتخاب‌شده پر است.");

        if (dto.PatientId.HasValue) a.PatientFolderId = dto.PatientId.Value;
        if (dto.DoctorId.HasValue) a.DoctorId = dto.DoctorId.Value;
        if (dto.ServiceId.HasValue) a.ServiceId = dto.ServiceId.Value;
        if (dto.Date != null) a.Date = dto.Date;
        if (dto.Time != null) a.Time = dto.Time;
        if (dto.DurationMinutes.HasValue) a.DurationMinutes = dto.DurationMinutes.Value;

        if (dto.ScheduledAt.HasValue)
            a.ScheduledAt = dto.ScheduledAt.Value;
        else if (!string.IsNullOrWhiteSpace(a.Date) && !string.IsNullOrWhiteSpace(a.Time))
            a.ScheduledAt = PersianToGregorian(a.Date, a.Time);

        if (dto.TreatmentTitle != null) a.VisitType = dto.TreatmentTitle;
        if (dto.TreatmentPlanTitle != null) a.TreatmentPlanTitle = dto.TreatmentPlanTitle;
        if (dto.SessionNumber.HasValue) a.SessionNumber = dto.SessionNumber.Value;
        if (dto.TotalSessions.HasValue) a.TotalSessions = dto.TotalSessions.Value;
        if (dto.Note != null) a.Notes = dto.Note;

        a.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync(ct);

        return await GetByIdAsync(a.Id, ct) ?? Map(a);
    }

    public async Task<AppointmentDto> CheckInAsync(int id, CancellationToken ct = default)
    {
        var a = await _ctx.Appointments.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new KeyNotFoundException($"Appointment {id} not found");

        await EnsureSessionForAppointmentAsync(a, sessionStatus: "scheduled", ct);
        a.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync(ct);

        return await GetByIdAsync(a.Id, ct) ?? Map(a);
    }

    public async Task<AppointmentDto> ChangeStatusAsync(int id, AppointmentStatusChangeDto dto, CancellationToken ct = default)
    {
        var a = await _ctx.Appointments.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new KeyNotFoundException($"Appointment {id} not found");

        var status = dto.Status.Trim().ToLowerInvariant();
        switch (status)
        {
            case "completed":
                a.Status = AppointmentStatus.Completed;
                a.CompletedNote = dto.CompletedNote ?? "مراجعه شده";
                await EnsureSessionForAppointmentAsync(a, sessionStatus: "scheduled", ct);
                break;

            case "cancelled":
                a.Status = AppointmentStatus.Cancelled;
                a.CancelReason = dto.Reason ?? "لغو شده";
                break;

            case "no-show":
                a.Status = AppointmentStatus.NoShow;
                a.NoShowReason = dto.Reason ?? "عدم مراجعه";
                break;

            case "moved":
                if (string.IsNullOrWhiteSpace(dto.NewDate) || string.IsNullOrWhiteSpace(dto.NewTime))
                    throw new InvalidOperationException("تاریخ و ساعت جدید برای جابجایی الزامی است.");

                var conflict = await _ctx.Appointments.AnyAsync(x =>
                    x.Id != id &&
                    x.DoctorId == a.DoctorId &&
                    x.Date == dto.NewDate &&
                    x.Time == dto.NewTime &&
                    (x.Status == AppointmentStatus.Scheduled || x.Status == AppointmentStatus.Moved), ct);

                if (conflict)
                    throw new InvalidOperationException("زمان مقصد برای این پزشک پر است.");

                var currentDto = Map(a);
                a.MovedFrom = dto.MovedFromLabel ?? $"{currentDto.Date} - {currentDto.Time}";
                a.MovedTo = dto.MovedToLabel ?? $"{dto.NewDate} - {dto.NewTime}";
                a.Date = dto.NewDate;
                a.Time = dto.NewTime;
                a.ScheduledAt = PersianToGregorian(dto.NewDate, dto.NewTime);
                a.Status = AppointmentStatus.Moved;
                break;

            default:
                a.Status = AppointmentStatus.Scheduled;
                break;
        }

        a.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync(ct);

        return await GetByIdAsync(a.Id, ct) ?? Map(a);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var a = await _ctx.Appointments.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new KeyNotFoundException();
        _ctx.Appointments.Remove(a);
        await _ctx.SaveChangesAsync(ct);
    }

    private async Task<TreatmentSession> EnsureSessionForAppointmentAsync(
        Appointment a,
        string sessionStatus,
        CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(a.TreatmentSessionId))
        {
            var existing = await _ctx.TreatmentSessions
                .FirstOrDefaultAsync(s => s.Id == a.TreatmentSessionId, ct);
            if (existing != null)
            {
                existing.AppointmentId = a.Id;
                return existing;
            }
        }

        var byAppt = await _ctx.TreatmentSessions
            .FirstOrDefaultAsync(s => s.AppointmentId == a.Id, ct);
        if (byAppt != null)
        {
            a.TreatmentSessionId = byAppt.Id;
            return byAppt;
        }

        var maxNum = await _ctx.TreatmentSessions
            .Where(s => s.PatientFolderId == a.PatientFolderId)
            .Select(s => (int?)s.SessionNumber)
            .MaxAsync(ct) ?? 0;

        var nextNum = a.SessionNumber ?? (maxNum + 1);
        var mapped = Map(a);

        var session = new TreatmentSession
        {
            Id = $"sess_{Guid.NewGuid():N}",
            PatientFolderId = a.PatientFolderId,
            AppointmentId = a.Id,
            SessionNumber = nextNum,
            Title = !string.IsNullOrWhiteSpace(a.VisitType) ? a.VisitType! : $"جلسه {nextNum}",
            SessionDate = DateTime.Now.ToString("yyyy-MM-dd"),
            SessionTime = DateTime.Now.ToString("HH:mm"),
            Status = sessionStatus,
            DoctorId = a.DoctorId.ToString(),
            Note = a.Notes,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _ctx.TreatmentSessions.Add(session);
        a.TreatmentSessionId = session.Id;
        return session;
    }

    private static IQueryable<AppointmentDto> ProjectAppointments(IQueryable<Appointment> query)
    {
        return query.Select(a => new AppointmentDto
        {
            Id = a.Id,
            PatientId = a.PatientFolderId,
            PatientName = a.PatientFolder != null
                ? (a.PatientFolder.FirstName + " " + a.PatientFolder.LastName).Trim()
                : "",
            PatientPhone = a.PatientFolder != null ? a.PatientFolder.Phone : "",
            DoctorId = a.DoctorId,
            DoctorName = a.Doctor != null && a.Doctor.User != null
                ? (a.Doctor.User.FirstName + " " + a.Doctor.User.LastName).Trim()
                : "",
            DoctorSpecialty = a.Doctor != null ? a.Doctor.Specialty : null,
            ServiceId = a.ServiceId,
            Date = a.Date,
            Time = a.Time,
            DurationMinutes = a.DurationMinutes > 0 ? a.DurationMinutes : 30,
            ScheduledAt = a.ScheduledAt,
            Status = a.Status == AppointmentStatus.Completed ? "completed"
                   : a.Status == AppointmentStatus.Cancelled ? "cancelled"
                   : a.Status == AppointmentStatus.NoShow ? "no-show"
                   : a.Status == AppointmentStatus.Moved ? "moved"
                   : "confirmed",
            StatusCode = a.Status,
            TreatmentTitle = a.VisitType,
            TreatmentPlanTitle = a.TreatmentPlanTitle,
            SessionNumber = a.SessionNumber,
            TotalSessions = a.TotalSessions,
            Note = a.Notes,
            CancelReason = a.CancelReason,
            NoShowReason = a.NoShowReason,
            CompletedNote = a.CompletedNote,
            MovedFrom = a.MovedFrom,
            MovedTo = a.MovedTo,
            TreatmentSessionId = a.TreatmentSessionId,
            CreatedAt = a.CreatedAt,
            UpdatedAt = a.UpdatedAt ?? a.CreatedAt
        });
    }

    private static void NormalizeDateTime(AppointmentDto dto)
    {
        if (string.IsNullOrEmpty(dto.DoctorName))
            dto.DoctorName = $"پزشک #{dto.DoctorId}";

        if (string.IsNullOrWhiteSpace(dto.Date) || string.IsNullOrWhiteSpace(dto.Time))
        {
            var pc = new PersianCalendar();
            var localDt = dto.ScheduledAt.Kind == DateTimeKind.Utc ? dto.ScheduledAt.ToLocalTime() : dto.ScheduledAt;
            dto.Date ??= $"{pc.GetYear(localDt):0000}-{pc.GetMonth(localDt):00}-{pc.GetDayOfMonth(localDt):00}";
            dto.Time ??= $"{localDt.Hour:00}:{localDt.Minute:00}";
        }
    }

    private static AppointmentDto Map(Appointment a)
    {
        var patientName = a.PatientFolder != null
            ? $"{a.PatientFolder.FirstName} {a.PatientFolder.LastName}".Trim()
            : "";

        var doctorName = a.Doctor?.User != null
            ? $"{a.Doctor.User.FirstName} {a.Doctor.User.LastName}".Trim()
            : $"پزشک #{a.DoctorId}";

        var statusString = a.Status switch
        {
            AppointmentStatus.Completed => "completed",
            AppointmentStatus.Cancelled => "cancelled",
            AppointmentStatus.NoShow => "no-show",
            AppointmentStatus.Moved => "moved",
            _ => "confirmed"
        };

        var persianDate = a.Date;
        var timeStr = a.Time;
        if (string.IsNullOrWhiteSpace(persianDate) || string.IsNullOrWhiteSpace(timeStr))
        {
            var pc = new PersianCalendar();
            var localDt = a.ScheduledAt.Kind == DateTimeKind.Utc ? a.ScheduledAt.ToLocalTime() : a.ScheduledAt;
            persianDate ??= $"{pc.GetYear(localDt):0000}-{pc.GetMonth(localDt):00}-{pc.GetDayOfMonth(localDt):00}";
            timeStr ??= $"{localDt.Hour:00}:{localDt.Minute:00}";
        }

        return new AppointmentDto
        {
            Id = a.Id,
            PatientId = a.PatientFolderId,
            PatientName = patientName,
            PatientPhone = a.PatientFolder?.Phone ?? "",
            DoctorId = a.DoctorId,
            DoctorName = doctorName,
            DoctorSpecialty = a.Doctor?.Specialty,
            ServiceId = a.ServiceId,
            Date = persianDate,
            Time = timeStr,
            DurationMinutes = a.DurationMinutes > 0 ? a.DurationMinutes : 30,
            ScheduledAt = a.ScheduledAt,
            Status = statusString,
            StatusCode = a.Status,
            TreatmentTitle = a.VisitType,
            TreatmentPlanTitle = a.TreatmentPlanTitle,
            SessionNumber = a.SessionNumber,
            TotalSessions = a.TotalSessions,
            Note = a.Notes,
            CancelReason = a.CancelReason,
            NoShowReason = a.NoShowReason,
            CompletedNote = a.CompletedNote,
            MovedFrom = a.MovedFrom,
            MovedTo = a.MovedTo,
            TreatmentSessionId = a.TreatmentSessionId,
            CreatedAt = a.CreatedAt,
            UpdatedAt = a.UpdatedAt ?? a.CreatedAt
        };
    }

    private static DateTime PersianToGregorian(string persianDate, string time)
    {
        try
        {
            var dParts = persianDate.Split('-').Select(int.Parse).ToArray();
            var tParts = time.Split(':').Select(int.Parse).ToArray();
            var pc = new PersianCalendar();
            return pc.ToDateTime(dParts[0], dParts[1], dParts[2], tParts[0], tParts[1], 0, 0);
        }
        catch
        {
            return DateTime.UtcNow;
        }
    }
}