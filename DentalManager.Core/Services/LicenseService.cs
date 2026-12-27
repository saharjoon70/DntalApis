using DentalManager.Application.DTOs.License;
using DentalManager.Application.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Core.Services;

public class LicenseService : ILicenseService
{
    private readonly DentalContext _db;

    public LicenseService(DentalContext db)
    {
        _db = db;
    }

    public async Task<ClinicLicenseDto> GetCurrentAsync(int officeId, CancellationToken ct = default)
    {
        var sub = await _db.ClinicSubscriptions
            .FirstOrDefaultAsync(x => x.OfficeId == officeId, ct);

        if (sub == null)
        {
            sub = new ClinicSubscription
            {
                OfficeId = officeId,
                PlanTier = PlanTier.Basic,
                PlanName = "آزمایشی (Trial)",
                DeploymentMode = DeploymentMode.Online,
                BillingModel = BillingModel.Subscription,
                LicenseKey = $"DENT-{officeId:D4}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}",
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddDays(14),
                GracePeriodDays = 7,
                MaxDoctors = 1,
                MaxBranches = 1,
                StorageLimitMb = 3072,
                UsedStorageMb = 0,
                LastVerifiedAt = DateTime.UtcNow,
                LastRecordedActivityAt = DateTime.UtcNow
            };

            _db.ClinicSubscriptions.Add(sub);
            await _db.SaveChangesAsync(ct);
        }

        // TODO: شمارش واقعی پزشکان فعال و شعب از جدول‌های مربوطه
        var activeDoctors = 1;
        var activeBranches = 1;

        return MapToDto(sub, activeDoctors, activeBranches);
    }

    public async Task<ClinicLicenseDto> VerifyAsync(int officeId, CancellationToken ct = default)
    {
        var sub = await _db.ClinicSubscriptions
            .FirstOrDefaultAsync(x => x.OfficeId == officeId, ct)
            ?? throw new KeyNotFoundException("اشتراکی برای این مجموعه ثبت نشده است.");

        if (sub.LastRecordedActivityAt.HasValue &&
            DateTime.UtcNow < sub.LastRecordedActivityAt.Value.AddHours(-1))
        {
            throw new InvalidOperationException("تاریخ سیستم نامعتبر است (عقب‌تر از آخرین فعالیت ثبت‌شده).");
        }

        sub.LastVerifiedAt = DateTime.UtcNow;
        sub.LastRecordedActivityAt = DateTime.UtcNow;
        sub.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        return MapToDto(sub, activeDoctors: 1, activeBranches: 1);
    }

    public async Task<ClinicLicenseDto> ActivateAsync(
        int officeId,
        ActivateLicenseRequestDto dto,
        CancellationToken ct = default)
    {
        var key = dto.LicenseKey?.Trim();
        if (string.IsNullOrWhiteSpace(key) || key.Length < 10)
            throw new ArgumentException("کد لایسنس واردشده معتبر نیست.");

        var sub = await _db.ClinicSubscriptions
            .FirstOrDefaultAsync(x => x.OfficeId == officeId, ct)
            ?? throw new KeyNotFoundException("رکورد اشتراک یافت نشد.");

        // TODO: بررسی امضای دیجیتال RSA و HardwareId برای حالت‌های Hybrid و Offline
        sub.LicenseKey = key.ToUpperInvariant();
        sub.LastVerifiedAt = DateTime.UtcNow;
        sub.LastRecordedActivityAt = DateTime.UtcNow;
        sub.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        return MapToDto(sub, activeDoctors: 1, activeBranches: 1);
    }

    private static ClinicLicenseDto MapToDto(ClinicSubscription sub, int activeDoctors, int activeBranches)
    {
        var now = DateTime.UtcNow;
        var totalDays = Math.Max(1, (int)Math.Ceiling((sub.EndDate - sub.StartDate).TotalDays));
        var remainingDays = (int)Math.Ceiling((sub.EndDate - now).TotalDays);

        SubscriptionStatus status;
        if (sub.IsSuspended)
            status = SubscriptionStatus.Suspended;
        else if (remainingDays < -sub.GracePeriodDays)
            status = SubscriptionStatus.Expired;
        else if (remainingDays < 0)
            status = SubscriptionStatus.GracePeriod;
        else if (sub.PlanName.Contains("Trial", StringComparison.OrdinalIgnoreCase))
            status = SubscriptionStatus.Trial;
        else if (remainingDays <= 14)
            status = SubscriptionStatus.ExpiringSoon;
        else
            status = SubscriptionStatus.Active;

        return new ClinicLicenseDto
        {
            Id = sub.Id,
            OfficeId = sub.OfficeId,
            PlanTier = sub.PlanTier,
            PlanName = sub.PlanName,
            DeploymentMode = sub.DeploymentMode,
            DeploymentModeLabel = sub.DeploymentMode switch
            {
                DeploymentMode.Online => "آنلاین (ابری / SaaS)",
                DeploymentMode.Hybrid => "هیبریدی (محلی + چک دوره‌ای)",
                DeploymentMode.Offline => "آفلاین (مستقل با کد تمدید)",
                _ => "نامشخص"
            },
            BillingModel = sub.BillingModel,
            BillingModelLabel = sub.BillingModel switch
            {
                BillingModel.Subscription => "اشتراک دوره‌ای",
                BillingModel.LicenseWithSupport => "لایسنس اولیه + تمدید پشتیبانی سالانه",
                _ => "نامشخص"
            },
            Status = status,
            StatusLabel = status switch
            {
                SubscriptionStatus.Trial => "دوره آزمایشی",
                SubscriptionStatus.Active => "فعال",
                SubscriptionStatus.ExpiringSoon => "نزدیک به انقضا",
                SubscriptionStatus.GracePeriod => "مهلت تمدید (هشدار)",
                SubscriptionStatus.Expired => "منقضی‌شده (فقط‌خواندنی)",
                SubscriptionStatus.Suspended => "معلق‌شده",
                _ => "نامشخص"
            },
            LicenseKey = sub.LicenseKey,
            HardwareId = sub.HardwareId,
            StartDate = sub.StartDate,
            EndDate = sub.EndDate,
            TotalDays = totalDays,
            RemainingDays = Math.Max(0, remainingDays),
            GracePeriodDays = sub.GracePeriodDays,
            IsReadOnly = status is SubscriptionStatus.Expired or SubscriptionStatus.Suspended,
            MaxDoctors = sub.MaxDoctors,
            ActiveDoctorsCount = activeDoctors,
            MaxBranches = sub.MaxBranches,
            ActiveBranchesCount = activeBranches,
            StorageLimitMb = sub.StorageLimitMb,
            UsedStorageMb = sub.UsedStorageMb,
            HasSmsReminder = sub.HasSmsReminder,
            HasDoctorCommission = sub.HasDoctorCommission,
            HasInventoryAndReports = sub.HasInventoryAndReports,
            HasMultiBranchPanel = sub.HasMultiBranchPanel,
            LastVerifiedAt = sub.LastVerifiedAt,
            VerificationIntervalDays = sub.VerificationIntervalDays,
            AutoRenew = sub.AutoRenew,
            Notes = sub.Notes
        };
    }
}