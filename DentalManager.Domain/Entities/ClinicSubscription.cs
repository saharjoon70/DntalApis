using System.ComponentModel.DataAnnotations.Schema;

namespace DentalManager.Domain.Entities;

public enum DeploymentMode : byte
{
    Online = 1,   // ابری (SaaS)
    Hybrid = 2,   // سرور محلی + چک دوره‌ای آنلاین
    Offline = 3   // محلی مستقل با کد تمدید امضاشده
}

public enum BillingModel : byte
{
    Subscription = 1,       // اشتراک دوره‌ای (ماهانه / سالانه)
    LicenseWithSupport = 2  // فروش اولیه + تمدید سالانه پشتیبانی/میزبانی
}

public enum PlanTier : byte
{
    Basic = 1,      // پایه (مطب تک‌پزشک)
    Pro = 2,        // حرفه‌ای (مطب شلوغ)
    Clinic = 3,     // کلینیک (چندپزشک)
    Enterprise = 4  // چندشعبه‌ای / سازمانی
}

public enum SubscriptionStatus : byte
{
    Trial = 1,
    Active = 2,
    ExpiringSoon = 3,
    GracePeriod = 4,
    Expired = 5,
    Suspended = 6
}

public class ClinicSubscription
{
    public int Id { get; set; }
    public int OfficeId { get; set; }

    [ForeignKey(nameof(OfficeId))]
    public Clinic Clinic { get; set; } = null!;
    public PlanTier PlanTier { get; set; } = PlanTier.Basic;
    public string PlanName { get; set; } = "پایه (مطب)";
    public DeploymentMode DeploymentMode { get; set; } = DeploymentMode.Online;
    public BillingModel BillingModel { get; set; } = BillingModel.Subscription;

    public string LicenseKey { get; set; } = string.Empty;
    public string? HardwareId { get; set; }
    public string? SignatureHash { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int GracePeriodDays { get; set; } = 7;

    // بیمار و کارمندان (منشی/دستیار) نامحدود؛ محدودیت روی پزشک، شعبه و فضا است
    public int MaxDoctors { get; set; } = 1;
    public int MaxBranches { get; set; } = 1;
    public long StorageLimitMb { get; set; } = 3072;
    public long UsedStorageMb { get; set; } = 0;

    public bool HasSmsReminder { get; set; } = false;
    public bool HasDoctorCommission { get; set; } = false;
    public bool HasInventoryAndReports { get; set; } = false;
    public bool HasMultiBranchPanel { get; set; } = false;

    public bool AutoRenew { get; set; } = false;
    public DateTime? LastVerifiedAt { get; set; }
    public int VerificationIntervalDays { get; set; } = 14;
    public DateTime? LastRecordedActivityAt { get; set; }

    public bool IsSuspended { get; set; } = false;
    public string? Notes { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}