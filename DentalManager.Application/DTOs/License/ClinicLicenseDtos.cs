using DentalManager.Domain.Entities;

namespace DentalManager.Application.DTOs.License;

public class ClinicLicenseDto
{
    public int Id { get; set; }
    public int OfficeId { get; set; }
    public PlanTier PlanTier { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public DeploymentMode DeploymentMode { get; set; }
    public string DeploymentModeLabel { get; set; } = string.Empty;
    public BillingModel BillingModel { get; set; }
    public string BillingModelLabel { get; set; } = string.Empty;
    public SubscriptionStatus Status { get; set; }
    public string StatusLabel { get; set; } = string.Empty;

    public string LicenseKey { get; set; } = string.Empty;
    public string? HardwareId { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalDays { get; set; }
    public int RemainingDays { get; set; }
    public int GracePeriodDays { get; set; }
    public bool IsReadOnly { get; set; }

    public int MaxDoctors { get; set; }
    public int ActiveDoctorsCount { get; set; }

    public int MaxBranches { get; set; }
    public int ActiveBranchesCount { get; set; }

    public long StorageLimitMb { get; set; }
    public long UsedStorageMb { get; set; }

    public bool HasSmsReminder { get; set; }
    public bool HasDoctorCommission { get; set; }
    public bool HasInventoryAndReports { get; set; }
    public bool HasMultiBranchPanel { get; set; }

    public DateTime? LastVerifiedAt { get; set; }
    public int VerificationIntervalDays { get; set; }
    public bool AutoRenew { get; set; }
    public string? Notes { get; set; }
}

public class ActivateLicenseRequestDto
{
    public string LicenseKey { get; set; } = string.Empty;
}