using DentalManager.Application.DTOs.Patients;
using DentalManager.Application.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace DentalManager.Core.Services;

public class PatientService : IPatientService
{
    private readonly DentalContext _ctx;
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    public PatientService(DentalContext ctx) => _ctx = ctx;

    // ═══════════════════════════════════════
    // سایدبار بهینه (۴۰ تا ۴۰ تا، بدون Include سنگین)
    // ═══════════════════════════════════════
    public async Task<PatientSidebarResultDto> GetSidebarAsync(
        string? search, int page = 1, int pageSize = 40, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 10, 100);

        var query = _ctx.PatientFolders
            .AsNoTracking()
            .Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().Replace("ي", "ی").Replace("ك", "ک");
            query = query.Where(p =>
                (p.FirstName + " " + p.LastName).Contains(term) ||
                p.Phone.Contains(term) ||
                p.FileNo.Contains(term) ||
                (p.NationalCode != null && p.NationalCode.Contains(term)));
        }

        var total = await query.CountAsync(ct);

        var rawItems = await query
             .OrderByDescending(p => p.Id)
             .Skip((page - 1) * pageSize)
             .Take(pageSize)
             .Select(p => new
               {
               p.Id,
               p.FileNo,
                 FullName = (p.FirstName + " " + p.LastName).Trim(),
               p.Phone,
               p.Gender,
               p.BirthDate,
               p.HasInsurance,
                Visits = p.Appointments.Count(a => a.Status == AppointmentStatus.Completed)
              })
             .ToListAsync(ct);

        var today = DateTime.UtcNow.Date;
        var items = rawItems.Select(p =>
        {
            int? age = null;
            if (p.BirthDate.HasValue)
            {
                age = today.Year - p.BirthDate.Value.Year;
                if (p.BirthDate.Value.Date > today.AddYears(-age.Value)) age--;
            }

            return new PatientSidebarItemDto
            {
                Id = p.Id,
                FileNo = p.FileNo,
                FullName = p.FullName,
                Phone = p.Phone,
                Gender = p.Gender ? "male" : "female",
                Age = age,
                HasInsurance = p.HasInsurance,
                Visits = p.Visits
            };
        }).ToList();

        return new PatientSidebarResultDto
        {
            Items = items,
            Total = total,
            HasMore = (page * pageSize) < total
        };
    }

    // ═══════════════════════════════════════
    // لیست کامل (برای صفحه لیست بیماران)
    // ═══════════════════════════════════════
    public async Task<PatientListResult> GetListAsync(PatientQueryDto q, CancellationToken ct = default)
    {
        var query = _ctx.PatientFolders
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim().Replace("ي", "ی").Replace("ك", "ک");
            query = query.Where(p =>
                (p.FirstName + " " + p.LastName).Contains(s) ||
                p.Phone.Contains(s) ||
                p.FileNo.Contains(s) ||
                (p.NationalCode != null && p.NationalCode.Contains(s)));
        }

        if (q.IsActive.HasValue)
            query = query.Where(p => p.IsActive == q.IsActive.Value);

        var total = await query.CountAsync(ct);

        var today = DateTime.UtcNow.Date;
        // تجمیع ۳ کوئری آماری در یک کوئری واحد SQL
        var stats = await _ctx.PatientFolders
            .AsNoTracking()
            .GroupBy(_ => 1)
            .Select(g => new
            {
                TotalPatients = g.Count(),
                TodayCount = g.Count(p => p.CreatedAt >= today),
                WithInsurance = g.Count(p => p.HasInsurance)
            })
            .FirstOrDefaultAsync(ct);

        // فقط آخرین نوبت هر بیمار از طریق OUTER APPLY دریافت می‌شود (بدون لود تاریخچه کامل نوبت‌ها)
        var rows = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(p => new
            {
                Patient = p,
                InsuranceContract = p.InsuranceContract,
                LastAppointment = p.Appointments
                    .OrderByDescending(a => a.ScheduledAt)
                    .Select(a => new AppointmentSummaryDto
                    {
                        Id = a.Id,
                        ScheduledAt = a.ScheduledAt,
                        Status = a.Status,
                        VisitType = a.VisitType,
                        DoctorName = a.Doctor != null && a.Doctor.User != null
                            ? (a.Doctor.User.FirstName + " " + a.Doctor.User.LastName).Trim()
                            : ""
                    })
                    .FirstOrDefault()
            })
            .ToListAsync(ct);

        var mappedItems = rows.Select(r =>
        {
            r.Patient.InsuranceContract = r.InsuranceContract;
            var dto = Map(r.Patient);
            dto.LastAppointment = r.LastAppointment;
            return dto;
        }).ToList();

        return new PatientListResult
        {
            Items = mappedItems,
            Total = total,
            Page = q.Page,
            PageSize = q.PageSize,
            TotalPatients = stats?.TotalPatients ?? 0,
            TodayCount = stats?.TodayCount ?? 0,
            WithInsuranceCount = stats?.WithInsurance ?? 0
        };
    }

    // ═══════════════════════════════════════
    // یک بیمار (بهینه‌شده: بدون لود کل تاریخچه نوبت‌ها)
    // ═══════════════════════════════════════
    public async Task<PatientDto?> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var p = await _ctx.PatientFolders
            .Include(x => x.InsuranceContract)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (p == null) return null;

        var dto = Map(p);

        dto.LastAppointment = await _ctx.Appointments
            .AsNoTracking()
            .Where(a => a.PatientFolderId == id)
            .OrderByDescending(a => a.ScheduledAt)
            .Select(a => new AppointmentSummaryDto
            {
                Id = a.Id,
                ScheduledAt = a.ScheduledAt,
                Status = a.Status,
                VisitType = a.VisitType,
                DoctorName = a.Doctor != null && a.Doctor.User != null
                    ? (a.Doctor.User.FirstName + " " + a.Doctor.User.LastName).Trim()
                    : ""
            })
            .FirstOrDefaultAsync(ct);

        return dto;
    }

    // ═══════════════════════════════════════
    // ایجاد پرونده (+ ملاقات اختیاری)
    // ═══════════════════════════════════════
    public async Task<PatientDto> CreateAsync(PatientCreateDto dto, CancellationToken ct = default)
    {
        var fileNo = await GenerateFileNoAsync(ct);

        var entity = new PatientFolder
        {
            FileNo = fileNo,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Phone = dto.Phone,
            Gender = dto.Gender == "male",
            NationalCode = dto.NationalCode,
            MedicalConditionsJson = dto.MedicalConditions.Any()
                ? JsonSerializer.Serialize(dto.MedicalConditions, JsonOpts)
                : null,
            MedicalNote = dto.MedicalNote,
            HasInsurance = dto.HasInsurance,
            InsuranceContractId = dto.InsuranceContractId,
            InsuranceNumber = dto.InsuranceNumber,
            IsActiveInsurance = dto.IsActiveInsurance,
            InsuranceFromDate = dto.InsuranceFromDate,
            InsuranceToDate = dto.InsuranceToDate,
            InsuranceCoverageLimit = dto.InsuranceCoverageLimit,
            InsuranceRemainingLimit = dto.InsuranceRemainingLimit,
            InsuranceFranchisePercent = dto.InsuranceFranchisePercent,
            BirthDate = dto.BirthDate,
            BloodType = dto.BloodType,
            Job = dto.Job,
            Address = dto.Address,
            ReferralSource = dto.ReferralSource,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        if (dto.AppointmentDoctorId.HasValue)
        {
            var doctor = await _ctx.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == dto.AppointmentDoctorId.Value, ct);

            if (doctor == null)
                throw new InvalidOperationException("پزشک یافت نشد");

            if (doctor.User == null || doctor.User.IsActive != true)
                throw new InvalidOperationException("پزشک غیرفعال است");

            entity.Appointments.Add(new Appointment
            {
                DoctorId = doctor.Id,
                ScheduledAt = dto.AppointmentScheduledAt ?? DateTime.UtcNow,
                Status = 0,
                VisitType = dto.AppointmentVisitType,
                Notes = dto.AppointmentNotes,
                CreatedAt = DateTime.UtcNow
            });
        }

        _ctx.PatientFolders.Add(entity);
        await _ctx.SaveChangesAsync(ct);

        return await GetByIdAsync(entity.Id, ct) ?? Map(entity);
    }

    // ═══════════════════════════════════════
    // ویرایش
    // ═══════════════════════════════════════
    public async Task<PatientDto> UpdateAsync(long id, PatientUpdateDto dto, CancellationToken ct = default)
    {
        var p = await _ctx.PatientFolders
            .Include(x => x.InsuranceContract)
            .FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new KeyNotFoundException($"Patient {id} not found");

        if (dto.FirstName != null) p.FirstName = dto.FirstName;
        if (dto.LastName != null) p.LastName = dto.LastName;
        if (dto.Phone != null) p.Phone = dto.Phone;
        if (dto.Gender != null) p.Gender = dto.Gender == "male";
        if (dto.NationalCode != null) p.NationalCode = dto.NationalCode;
        if (dto.MedicalConditions != null)
            p.MedicalConditionsJson = dto.MedicalConditions.Any()
                ? JsonSerializer.Serialize(dto.MedicalConditions, JsonOpts)
                : null;
        if (dto.MedicalNote != null) p.MedicalNote = dto.MedicalNote;

        if (dto.HasInsurance.HasValue) p.HasInsurance = dto.HasInsurance.Value;
        if (dto.InsuranceContractId.HasValue) p.InsuranceContractId = dto.InsuranceContractId;
        if (dto.InsuranceNumber != null) p.InsuranceNumber = dto.InsuranceNumber;
        if (dto.IsActiveInsurance.HasValue) p.IsActiveInsurance = dto.IsActiveInsurance.Value;
        p.InsuranceFromDate = dto.InsuranceFromDate ?? p.InsuranceFromDate;
        p.InsuranceToDate = dto.InsuranceToDate ?? p.InsuranceToDate;
        if (dto.InsuranceCoverageLimit.HasValue) p.InsuranceCoverageLimit = dto.InsuranceCoverageLimit;
        if (dto.InsuranceRemainingLimit.HasValue) p.InsuranceRemainingLimit = dto.InsuranceRemainingLimit;
        if (dto.InsuranceFranchisePercent.HasValue) p.InsuranceFranchisePercent = dto.InsuranceFranchisePercent;

        if (dto.BirthDate.HasValue) p.BirthDate = dto.BirthDate;
        if (dto.BloodType != null) p.BloodType = dto.BloodType;
        if (dto.Job != null) p.Job = dto.Job;
        if (dto.Address != null) p.Address = dto.Address;
        if (dto.ReferralSource != null) p.ReferralSource = dto.ReferralSource;
        if (dto.Notes != null) p.Notes = dto.Notes;

        p.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync(ct);
        return await GetByIdAsync(p.Id, ct) ?? Map(p);
    }

    // ═══════════════════════════════════════
    // حذف
    // ═══════════════════════════════════════
    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        var p = await _ctx.PatientFolders.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new KeyNotFoundException();
        _ctx.PatientFolders.Remove(p);
        await _ctx.SaveChangesAsync(ct);
    }

    // ═══════════════════════════════════════
    // فعال/غیرفعال
    // ═══════════════════════════════════════
    public async Task<PatientDto> ToggleActiveAsync(long id, CancellationToken ct = default)
    {
        var p = await _ctx.PatientFolders
            .FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new KeyNotFoundException();
        p.IsActive = !p.IsActive;
        p.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync(ct);
        return await GetByIdAsync(p.Id, ct) ?? Map(p);
    }

    // ═══════════════════════════════════════
    // چک تکراری
    // ═══════════════════════════════════════
    public async Task<CheckDuplicateResultDto> CheckDuplicateAsync(CheckDuplicateRequestDto dto, CancellationToken ct = default)
    {
        var query = _ctx.PatientFolders.AsNoTracking().AsQueryable();

        PatientFolder? found = null;

        if (!string.IsNullOrWhiteSpace(dto.Phone))
            found = await query.FirstOrDefaultAsync(p => p.Phone == dto.Phone, ct);

        if (found == null && !string.IsNullOrWhiteSpace(dto.NationalCode))
            found = await query.FirstOrDefaultAsync(p => p.NationalCode == dto.NationalCode, ct);

        return new CheckDuplicateResultDto
        {
            IsDuplicate = found != null,
            ExistingPatient = found == null ? null : Map(found)
        };
    }

    // ═══════════════════════════════════════
    // جستجوی سریع
    // ═══════════════════════════════════════
    public async Task<List<PatientQuickSearchDto>> QuickSearchAsync(string? q, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(q))
            return new List<PatientQuickSearchDto>();

        var term = q.Trim()
            .Replace("ي", "ی")
            .Replace("ك", "ک");

        return await _ctx.PatientFolders
            .AsNoTracking()
            .Where(p =>
                p.FirstName.StartsWith(term) ||
                p.LastName.StartsWith(term) ||
                (p.FirstName + " " + p.LastName).StartsWith(term) ||
                p.Phone.StartsWith(term) ||
                (p.NationalCode != null && p.NationalCode.StartsWith(term)))
            .OrderBy(p => p.FirstName)
            .ThenBy(p => p.LastName)
            .Take(15)
            .Select(p => new PatientQuickSearchDto
            {
                Id = p.Id,
                FileNo = p.FileNo,
                FullName = (p.FirstName + " " + p.LastName).Trim(),
                Phone = p.Phone,
                NationalCode = p.NationalCode
            })
            .ToListAsync(ct);
    }

    // ═══════════════════════════════════════
    // شماره پرونده خودکار
    // ═══════════════════════════════════════
    private async Task<string> GenerateFileNoAsync(CancellationToken ct)
    {
        var counter = await _ctx.PatientFileCounters.FirstOrDefaultAsync(c => c.Id == 1, ct);
        if (counter == null)
        {
            counter = new PatientFileCounter { Id = 1, LastNumber = 1000 };
            _ctx.PatientFileCounters.Add(counter);
        }
        counter.LastNumber++;
        await _ctx.SaveChangesAsync(ct);
        return counter.LastNumber.ToString();
    }

    // ═══════════════════════════════════════
    // Map
    // ═══════════════════════════════════════
    private static PatientDto Map(PatientFolder p)
    {
        List<string> conditions = new();
        if (!string.IsNullOrEmpty(p.MedicalConditionsJson))
        {
            try
            {
                conditions = JsonSerializer.Deserialize<List<string>>(p.MedicalConditionsJson, JsonOpts)
                             ?? new();
            }
            catch { }
        }

        int? age = null;
        if (p.BirthDate.HasValue)
        {
            var today = DateTime.UtcNow.Date;
            age = today.Year - p.BirthDate.Value.Year;
            if (p.BirthDate.Value.Date > today.AddYears(-age.Value)) age--;
        }

        AppointmentSummaryDto? lastAppt = null;
        var latest = p.Appointments?
            .OrderByDescending(a => a.ScheduledAt)
            .FirstOrDefault();
        if (latest != null)
        {
            lastAppt = new AppointmentSummaryDto
            {
                Id = latest.Id,
                ScheduledAt = latest.ScheduledAt,
                Status = latest.Status,
                VisitType = latest.VisitType,
                DoctorName = latest.Doctor?.User == null
                    ? ""
                    : $"{latest.Doctor.User.FirstName} {latest.Doctor.User.LastName}".Trim()
            };
        }

        return new PatientDto
        {
            Id = p.Id,
            FileNo = p.FileNo,
            FullName = $"{p.FirstName} {p.LastName}".Trim(),
            FirstName = p.FirstName,
            LastName = p.LastName,
            Phone = p.Phone,
            Gender = p.Gender ? "male" : "female",
            NationalCode = p.NationalCode,
            MedicalConditions = conditions,
            MedicalNote = p.MedicalNote,
            HasInsurance = p.HasInsurance,
            InsuranceContractId = p.InsuranceContractId,
            InsuranceContractName = p.InsuranceContract?.Name,
            InsuranceContractCode = p.InsuranceContract?.Code,
            InsuranceContractCoveragePercent = p.InsuranceContract?.CoveragePercent,
            InsuranceContractFranchisePercent = p.InsuranceContract?.FranchisePercent,
            InsuranceNumber = p.InsuranceNumber,
            IsActiveInsurance = p.IsActiveInsurance,
            InsuranceFromDate = p.InsuranceFromDate,
            InsuranceToDate = p.InsuranceToDate,
            InsuranceCoverageLimit = p.InsuranceCoverageLimit,
            InsuranceRemainingLimit = p.InsuranceRemainingLimit,
            InsuranceFranchisePercent = p.InsuranceFranchisePercent,
            BirthDate = p.BirthDate,
            Age = age,
            BloodType = p.BloodType,
            Job = p.Job,
            Address = p.Address,
            ReferralSource = p.ReferralSource,
            Notes = p.Notes,
            IsActive = p.IsActive,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt,
            LastAppointment = lastAppt
        };
    }
}