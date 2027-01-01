using DentalManager.Application.Interfaces;

using DentalManager.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Infrastructure.Data;

public partial class DentalContext : IdentityDbContext<ApplicationUser, ApplicationRole, string, IdentityUserClaim<string>, ApplicationUserRole, IdentityUserLogin<string>, IdentityRoleClaim<string>, IdentityUserToken<string>>
{
    public DentalContext() { }
    public DentalContext(DbContextOptions<DentalContext> options) : base(options) { }

    public virtual DbSet<ApplicationRole> AppRoles { get; set; } = null!;
    public virtual DbSet<ApplicationUser> AppUsers { get; set; } = null!;
    public virtual DbSet<ApplicationUserRole> AppUserRoles { get; set; } = null!;

    public virtual DbSet<TlbRefreshToken> TlbRefreshTokens { get; set; } = null!;
    public virtual DbSet<TlbLoginLog> TlbLoginLogs { get; set; } = null!;

    public virtual DbSet<Contract> Contracts { get; set; } = null!;
    public virtual DbSet<Doctor> Doctors { get; set; } = null!;
    public virtual DbSet<Employee> Employees { get; set; } = null!;
    public virtual DbSet<UserAbsence> UserAbsences { get; set; } = null!;
    public virtual DbSet<UserShift> UserShifts { get; set; } = null!;
    public virtual DbSet<PatientFolder> PatientFolders { get; set; } = null!;
    public virtual DbSet<PatientFileCounter> PatientFileCounters { get; set; } = null!;
    public virtual DbSet<Appointment> Appointments { get; set; } = null!;
    public virtual DbSet<ServiceCategory> ServiceCategories { get; set; } = null!;
    public virtual DbSet<Service> Services { get; set; } = null!;
    public virtual DbSet<TariffGroup> TariffGroups { get; set; } = null!;
    public virtual DbSet<ServiceTariff> ServiceTariffs { get; set; } = null!;
    public virtual DbSet<InsuranceContract> InsuranceContracts { get; set; } = null!;
    public virtual DbSet<InsuranceServiceCoverage> InsuranceServiceCoverages { get; set; } = null!;
    public DbSet<ServiceDoctor> ServiceDoctors => Set<ServiceDoctor>();

    public virtual DbSet<ShiftDefinition> ShiftDefinitions { get; set; } = null!;
    public virtual DbSet<UserShiftRotation> UserShiftRotations { get; set; } = null!;
    public virtual DbSet<TreatmentPlan> TreatmentPlans { get; set; } = null!;
    public virtual DbSet<TreatmentSession> TreatmentSessions { get; set; } = null!;
    public virtual DbSet<OdontogramRecord> OdontogramRecords { get; set; } = null!;

    // ═══ ماژول مالی و پرداخت (نرمال‌شده) ═══
    public virtual DbSet<Bank> Banks => Set<Bank>();
    public virtual DbSet<PaymentMethod> PaymentMethods => Set<PaymentMethod>();
    public virtual DbSet<PatientInvoice> PatientInvoices { get; set; } = null!;
    public virtual DbSet<PatientInvoiceItem> PatientInvoiceItems { get; set; } = null!;
    public virtual DbSet<ClinicPaymentAccount> ClinicPaymentAccounts { get; set; } = null!;
    public virtual DbSet<PatientPayment> PatientPayments { get; set; } = null!;
    public virtual DbSet<PatientPaymentAllocation> PatientPaymentAllocations => Set<PatientPaymentAllocation>();
    public virtual DbSet<PatientCheque> PatientCheques { get; set; } = null!;
    public virtual DbSet<PatientInstallment> PatientInstallments { get; set; } = null!;
    public virtual DbSet<DiscountPreset> DiscountPresets => Set<DiscountPreset>();

    public virtual DbSet<PatientNote> PatientNotes => Set<PatientNote>();
    public virtual DbSet<ClinicSubscription> ClinicSubscriptions { get; set; }
    public virtual DbSet<PatientRadiograph> PatientRadiographs => Set<PatientRadiograph>();
    public virtual DbSet<Clinic> Clinics => Set<Clinic>();
    public virtual DbSet<PatientConsent> PatientConsents => Set<PatientConsent>();
    public virtual DbSet<BackupRecord> BackupRecords => Set<BackupRecord>();
    public virtual DbSet<BackupSetting> BackupSettings => Set<BackupSetting>();

    // ═══ ماژول لابراتوار دندانپزشکی ═══
    public virtual DbSet<Laboratory> Laboratories => Set<Laboratory>();
    public virtual DbSet<LabOrder> LabOrders => Set<LabOrder>();
    public virtual DbSet<LabOrderItem> LabOrderItems => Set<LabOrderItem>();

    // ═══ ماژول انبار و تأمین‌کنندگان ═══
    public virtual DbSet<InventoryCategory> InventoryCategories => Set<InventoryCategory>();
    public virtual DbSet<InventorySupplier> InventorySuppliers => Set<InventorySupplier>();
    public virtual DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public virtual DbSet<InventoryEntry> InventoryEntries => Set<InventoryEntry>();
    public virtual DbSet<InventoryEntryItem> InventoryEntryItems => Set<InventoryEntryItem>();
    public virtual DbSet<InventoryEntryPayment> InventoryEntryPayments => Set<InventoryEntryPayment>();
    public virtual DbSet<InventoryExit> InventoryExits => Set<InventoryExit>();
    public virtual DbSet<InventoryStocktaking> InventoryStocktakings => Set<InventoryStocktaking>();
    public virtual DbSet<InventoryStocktakingLine> InventoryStocktakingLines => Set<InventoryStocktakingLine>();

    // ═══ ماژول تجهیزات، خرید/فروش و تعمیرات ═══
    public virtual DbSet<ClinicEquipment> ClinicEquipments => Set<ClinicEquipment>();
    public virtual DbSet<EquipmentMovement> EquipmentMovements => Set<EquipmentMovement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---------- Role ----------
        modelBuilder.Entity<ApplicationRole>(entity =>
        {
            entity.ToTable("AspNetRoles");
            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.NormalizedName).HasMaxLength(256);
            entity.Property(e => e.FaName).HasMaxLength(256);
            entity.HasIndex(e => e.NormalizedName, "RoleNameIndex").IsUnique().HasFilter("([NormalizedName] IS NOT NULL)");
        });

        // ---------- User ----------
        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.ToTable("AspNetUsers");
            entity.HasIndex(e => e.NormalizedEmail, "EmailIndex");
            entity.HasIndex(e => e.Email, "IX_AspNetUsers_Email").IsUnique().HasFilter("([Email] IS NOT NULL)");
            entity.HasIndex(e => e.UserName, "IX_AspNetUsers_UserName").IsUnique().HasFilter("([UserName] IS NOT NULL)");
            entity.HasIndex(e => e.OfficeId, "IX_AspNetUsers_OfficeId");
            entity.Property(e => e.Address).HasMaxLength(450);
            entity.Property(e => e.AddressHome).HasMaxLength(450);
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.FirstName).HasMaxLength(450);
            entity.Property(e => e.LastName).HasMaxLength(450);
            entity.Property(e => e.NormalizedEmail).HasMaxLength(256);
            entity.Property(e => e.NormalizedUserName).HasMaxLength(256);
            entity.Property(e => e.UserName).HasMaxLength(256);
            entity.Property(e => e.Reagent).HasColumnName("reagent");
            entity.Property(e => e.SendSms).HasColumnName("SendSMS");
            entity.HasIndex(e => e.OfficeId, "IX_AspNetUsers_OfficeId");

            entity.HasOne(e => e.Office)
                  .WithMany(c => c.Users)
                  .HasForeignKey(e => e.OfficeId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // ---------- UserRole ----------
        modelBuilder.Entity<ApplicationUserRole>(entity =>
        {
            entity.ToTable("AspNetUserRoles");
            entity.HasKey(ur => new { ur.UserId, ur.RoleId });
            entity.HasOne(ur => ur.User).WithMany(u => u.UserRoles).HasForeignKey(ur => ur.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(ur => ur.Role).WithMany(r => r.UserRoles).HasForeignKey(ur => ur.RoleId).OnDelete(DeleteBehavior.Cascade);
        });

        // ---------- Doctor ----------
        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.HasIndex(e => e.UserId).IsUnique();
            entity.Property(e => e.MedicalCode).HasMaxLength(50);
            entity.Property(e => e.Specialty).HasMaxLength(200);
            entity.HasOne(e => e.User).WithOne(u => u.Doctor!).HasForeignKey<Doctor>(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        // ---------- Employee ----------
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasIndex(e => e.UserId).IsUnique();
            entity.Property(e => e.Position).HasMaxLength(100);
            entity.HasOne(e => e.User).WithOne(u => u.Employee!).HasForeignKey<Employee>(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        // ---------- Contract ----------
        modelBuilder.Entity<Contract>(entity =>
        {
            entity.Property(e => e.StartDate).HasColumnType("date");
            entity.Property(e => e.EndDate).HasColumnType("date");
            entity.Property(e => e.BaseSalary).HasPrecision(18, 2);
            entity.Property(e => e.Commission).HasPrecision(18, 2);
            entity.Property(e => e.Bonus).HasPrecision(18, 2);
            entity.Property(e => e.Transport).HasPrecision(18, 2);
            entity.Property(e => e.Overtime).HasPrecision(18, 2);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.Insurance).HasMaxLength(50);
            entity.Property(e => e.Tax).HasMaxLength(20);
            entity.Property(e => e.CardNumber).HasMaxLength(30);
            entity.Property(e => e.Duration).HasMaxLength(10);
            entity.Property(e => e.ContractType).HasMaxLength(30);
            entity.Property(e => e.PaymentType).HasMaxLength(30);
            entity.HasIndex(e => e.UserId);
            entity.HasOne(e => e.User).WithMany(u => u.Contracts).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        // ---------- UserAbsence ----------
        modelBuilder.Entity<UserAbsence>(entity =>
        {
            entity.Property(e => e.Date).HasColumnType("date");
            entity.HasIndex(e => new { e.UserId, e.Date }).IsUnique();
            entity.HasOne(e => e.User).WithMany(u => u.Absences).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        // ---------- UserShift ----------
        modelBuilder.Entity<UserShift>(entity =>
        {
            entity.HasIndex(e => new { e.UserId, e.DayOfWeek }).IsUnique();
            entity.HasOne(e => e.User).WithMany(u => u.Shifts).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        // ---------- RefreshToken ----------
        modelBuilder.Entity<TlbRefreshToken>(entity =>
        {
            entity.HasIndex(e => e.Token).IsUnique();
            entity.HasOne(e => e.User).WithMany(u => u.RefreshTokens).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        // ---------- LoginLog ----------
        modelBuilder.Entity<TlbLoginLog>(entity =>
        {
            entity.HasOne(e => e.User).WithMany(u => u.LoginLogs).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        // ═══ PatientFolder ═══
        modelBuilder.Entity<PatientFolder>(entity =>
        {
            entity.ToTable("PatientFolders");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.FileNo).HasMaxLength(20).IsRequired();
            entity.HasIndex(e => e.FileNo).IsUnique();

            entity.Property(e => e.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.LastName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Phone).HasMaxLength(20).IsRequired();
            entity.HasIndex(e => e.Phone);

            entity.Property(e => e.NationalCode).HasMaxLength(10);
            entity.HasIndex(e => e.NationalCode);

            entity.Property(e => e.MedicalNote).HasMaxLength(2000);
            entity.HasOne(e => e.InsuranceContract)
                  .WithMany()
                  .HasForeignKey(e => e.InsuranceContractId)
                  .OnDelete(DeleteBehavior.SetNull);
            entity.Property(e => e.InsuranceNumber).HasMaxLength(50);
            entity.Property(e => e.InsuranceCoverageLimit).HasPrecision(18, 2);
            entity.Property(e => e.InsuranceRemainingLimit).HasPrecision(18, 2);
            entity.Property(e => e.InsuranceFranchisePercent).HasPrecision(5, 2);
            entity.Property(e => e.BloodType).HasMaxLength(10);
            entity.Property(e => e.Job).HasMaxLength(200);
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.ReferralSource).HasMaxLength(50);
            entity.Property(e => e.Notes).HasMaxLength(2000);
            entity.HasMany(e => e.Appointments)
                  .WithOne(p => p.PatientFolder)
                  .HasForeignKey(p => p.PatientFolderId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.ToTable("Appointments");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Status);
            entity.Property(e => e.VisitType).HasMaxLength(50);
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.TreatmentSessionId).HasMaxLength(64);
            entity.HasIndex(e => e.ScheduledAt);
            entity.HasIndex(e => new { e.DoctorId, e.ScheduledAt });

            entity.HasOne(e => e.PatientFolder)
                  .WithMany(p => p.Appointments)
                  .HasForeignKey(e => e.PatientFolderId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Doctor)
                  .WithMany()
                  .HasForeignKey(e => e.DoctorId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PatientFileCounter>(entity =>
        {
            entity.ToTable("PatientFileCounters");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        // ═══ ServiceCategory ═══
        modelBuilder.Entity<ServiceCategory>(entity =>
        {
            entity.ToTable("ServiceCategories");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
            entity.HasIndex(e => e.Code).IsUnique();
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.FaName).HasMaxLength(100);
            entity.Property(e => e.Icon).HasMaxLength(50);
            entity.Property(e => e.Color).HasMaxLength(20);
        });

        // ═══ Service ═══
        modelBuilder.Entity<Service>(entity =>
        {
            entity.ToTable("Services");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Code).HasMaxLength(100).IsRequired();
            entity.HasIndex(e => e.Code).IsUnique();
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Icon).HasMaxLength(50);

            entity.HasOne(e => e.Category)
                  .WithMany(c => c.Services)
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ═══ TariffGroup ═══
        modelBuilder.Entity<TariffGroup>(entity =>
        {
            entity.ToTable("TariffGroups");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
            entity.HasIndex(e => e.Code).IsUnique();
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
        });

        // ═══ ServiceTariff ═══
        modelBuilder.Entity<ServiceTariff>(entity =>
        {
            entity.ToTable("ServiceTariffs");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Price).HasPrecision(18, 2);
            entity.HasIndex(e => new { e.ServiceId, e.TariffGroupId }).IsUnique();

            entity.HasOne(e => e.Service)
                  .WithMany(s => s.Tariffs)
                  .HasForeignKey(e => e.ServiceId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.TariffGroup)
                  .WithMany(g => g.ServiceTariffs)
                  .HasForeignKey(e => e.TariffGroupId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ═══ InsuranceContract ═══
        modelBuilder.Entity<InsuranceContract>(entity =>
        {
            entity.ToTable("InsuranceContracts");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
            entity.HasIndex(e => e.Code).IsUnique();
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.CoveragePercent).HasPrecision(5, 2);
            entity.Property(e => e.FranchisePercent).HasPrecision(5, 2);
            entity.Property(e => e.MaxCoveragePerService).HasPrecision(18, 2);
            entity.Property(e => e.MaxCoveragePerYear).HasPrecision(18, 2);
        });

        // ═══ InsuranceServiceCoverage ═══
        modelBuilder.Entity<InsuranceServiceCoverage>(entity =>
        {
            entity.ToTable("InsuranceServiceCoverages");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CoveragePercentOverride).HasPrecision(5, 2);
            entity.Property(e => e.MaxAmount).HasPrecision(18, 2);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.HasIndex(e => new { e.InsuranceContractId, e.ServiceId }).IsUnique();

            entity.HasOne(e => e.InsuranceContract)
                  .WithMany(c => c.Coverages)
                  .HasForeignKey(e => e.InsuranceContractId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Service)
                  .WithMany(s => s.InsuranceCoverages)
                  .HasForeignKey(e => e.ServiceId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ServiceDoctor>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.Doctor)
                .WithMany(d => d.ServiceDoctors)
                .HasForeignKey(e => e.DoctorId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Service)
                .WithMany(s => s.ServiceDoctors)
                .HasForeignKey(e => e.ServiceId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.TariffGroup)
                .WithMany()
                .HasForeignKey(e => e.TariffGroupId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ShiftDefinition>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Key).HasMaxLength(50).IsRequired();
                entity.HasIndex(e => e.Key).IsUnique();
                entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Icon).HasMaxLength(20);
            });

            modelBuilder.Entity<UserShiftRotation>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.UserId).IsUnique();
                entity.Property(e => e.Period).HasMaxLength(20);
                entity.Property(e => e.StartDate).HasMaxLength(20);
                entity.HasOne(e => e.User)
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        });

        // ═══ TreatmentPlan ═══
        modelBuilder.Entity<TreatmentPlan>(entity =>
        {
            entity.ToTable("TreatmentPlans");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasMaxLength(64);
            entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.StartDate).HasMaxLength(20);
            entity.Property(e => e.EndDate).HasMaxLength(20);
            entity.Property(e => e.Status).HasMaxLength(30);
            entity.Property(e => e.DoctorId).HasMaxLength(64);
            entity.Property(e => e.Color).HasMaxLength(30);
            entity.HasIndex(e => e.PatientFolderId);

            entity.HasOne(e => e.PatientFolder)
                  .WithMany()
                  .HasForeignKey(e => e.PatientFolderId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ═══ TreatmentSession ═══
        modelBuilder.Entity<TreatmentSession>(entity =>
        {
            entity.ToTable("TreatmentSessions");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasMaxLength(64);
            entity.Property(e => e.PlanId).HasMaxLength(64);
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.SessionDate).HasMaxLength(20);
            entity.Property(e => e.SessionTime).HasMaxLength(10);
            entity.Property(e => e.Status).HasMaxLength(30);
            entity.Property(e => e.DoctorId).HasMaxLength(64);
            entity.Property(e => e.AssistantId).HasMaxLength(64);
            entity.Property(e => e.Note).HasMaxLength(2000);
            entity.Property(e => e.DiscountType).HasMaxLength(20);
            entity.Property(e => e.DiscountValue).HasPrecision(18, 2);
            entity.Property(e => e.DiscountReason).HasMaxLength(200);
            entity.Property(e => e.InsuranceType).HasMaxLength(20);
            entity.Property(e => e.InsuranceValue).HasPrecision(18, 2);
            entity.Property(e => e.InsuranceName).HasMaxLength(150);
            entity.HasIndex(e => e.PatientFolderId);
            entity.HasIndex(e => e.PlanId);
            entity.HasIndex(e => e.AppointmentId);

            entity.HasOne(e => e.PatientFolder)
                  .WithMany()
                  .HasForeignKey(e => e.PatientFolderId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Plan)
                  .WithMany(p => p.Sessions)
                  .HasForeignKey(e => e.PlanId)
                  .OnDelete(DeleteBehavior.NoAction);
        });

        // ═══ OdontogramRecord ═══
        modelBuilder.Entity<OdontogramRecord>(entity =>
        {
            entity.ToTable("OdontogramRecords");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasMaxLength(64);
            entity.Property(e => e.Kind).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Date).HasMaxLength(20);
            entity.Property(e => e.Note).HasMaxLength(2000);
            entity.Property(e => e.Operator).HasMaxLength(100);
            entity.Property(e => e.GroupId).HasMaxLength(100);
            entity.Property(e => e.ItemId).HasMaxLength(100);
            entity.Property(e => e.TreatmentId).HasMaxLength(100);
            entity.Property(e => e.TreatmentLabel).HasMaxLength(200);
            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.Surface).HasMaxLength(50);
            entity.Property(e => e.Material).HasMaxLength(100);
            entity.Property(e => e.PlanLabel).HasMaxLength(200);
            entity.Property(e => e.ClinicalDx).HasMaxLength(200);
            entity.Property(e => e.DxValue).HasMaxLength(200);
            entity.Property(e => e.Status).HasMaxLength(30);
            entity.Property(e => e.PlanId).HasMaxLength(64);
            entity.Property(e => e.PlanTitle).HasMaxLength(200);
            entity.Property(e => e.SessionId).HasMaxLength(64);
            entity.Property(e => e.SessionDate).HasMaxLength(20);
            entity.Property(e => e.SessionTime).HasMaxLength(10);
            entity.Property(e => e.DoctorId).HasMaxLength(64);
            entity.Property(e => e.AssistantId).HasMaxLength(64);
            entity.Property(e => e.Time).HasMaxLength(10);
            entity.Property(e => e.DiscountType).HasMaxLength(20);
            entity.Property(e => e.DiscountReason).HasMaxLength(200);
            entity.Property(e => e.InsuranceType).HasMaxLength(20);
            entity.Property(e => e.InsuranceName).HasMaxLength(150);
            entity.Property(e => e.RadiographId).HasMaxLength(64);

            entity.Property(e => e.Price).HasPrecision(18, 2);
            entity.Property(e => e.DiscountValue).HasPrecision(18, 2);
            entity.Property(e => e.DiscountAmount).HasPrecision(18, 2);
            entity.Property(e => e.InsuranceValue).HasPrecision(18, 2);
            entity.Property(e => e.InsuranceAmount).HasPrecision(18, 2);
            entity.Property(e => e.PatientAmount).HasPrecision(18, 2);

            entity.HasIndex(e => new { e.PatientFolderId, e.ToothNo });
            entity.HasIndex(e => e.SessionId);
            entity.HasIndex(e => e.PlanId);

            entity.HasOne(e => e.PatientFolder)
                  .WithMany()
                  .HasForeignKey(e => e.PatientFolderId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ═══ PatientNote ═══
        modelBuilder.Entity<PatientNote>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Author).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Content).HasMaxLength(2000).IsRequired();
            entity.Property(e => e.Priority).HasMaxLength(20).IsRequired().HasDefaultValue("medium");
            entity.HasIndex(e => new { e.PatientFolderId, e.CreatedAt });

            entity.HasOne(e => e.PatientFolder)
                  .WithMany()
                  .HasForeignKey(e => e.PatientFolderId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        // ═══ Bank ═══
        modelBuilder.Entity<Bank>(entity =>
        {
            entity.ToTable("Banks");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Color).HasMaxLength(20).HasDefaultValue("#0ea5b7");
            entity.HasIndex(e => e.Name).IsUnique();
            entity.HasIndex(e => e.Code).IsUnique();
            entity.HasIndex(e => new { e.IsActive, e.SortOrder });

            // مسیر لوگو از روی Code ساخته می‌شود: /bank/{Code}.png
            entity.HasData(
                new Bank { Id = 1, Name = "ملی", Code = "melli", Color = "#0055a5", IsActive = true, SortOrder = 1, CreatedAt = seedDate, UpdatedAt = seedDate },
                new Bank { Id = 2, Name = "ملت", Code = "mellat", Color = "#c8102e", IsActive = true, SortOrder = 2, CreatedAt = seedDate, UpdatedAt = seedDate },
                new Bank { Id = 3, Name = "صادرات", Code = "saderat", Color = "#1d4ed8", IsActive = true, SortOrder = 3, CreatedAt = seedDate, UpdatedAt = seedDate },
                new Bank { Id = 4, Name = "تجارت", Code = "tejarat", Color = "#2563eb", IsActive = true, SortOrder = 4, CreatedAt = seedDate, UpdatedAt = seedDate },
                new Bank { Id = 5, Name = "سپه", Code = "sepah", Color = "#b45309", IsActive = true, SortOrder = 5, CreatedAt = seedDate, UpdatedAt = seedDate },
                new Bank { Id = 6, Name = "کشاورزی", Code = "keshavarzi", Color = "#15803d", IsActive = true, SortOrder = 6, CreatedAt = seedDate, UpdatedAt = seedDate },
                new Bank { Id = 7, Name = "مسکن", Code = "maskan", Color = "#ea580c", IsActive = true, SortOrder = 7, CreatedAt = seedDate, UpdatedAt = seedDate },
                new Bank { Id = 8, Name = "پاسارگاد", Code = "pasargad", Color = "#ca8a04", IsActive = true, SortOrder = 8, CreatedAt = seedDate, UpdatedAt = seedDate },
                new Bank { Id = 9, Name = "پارسیان", Code = "parsian", Color = "#9f1239", IsActive = true, SortOrder = 9, CreatedAt = seedDate, UpdatedAt = seedDate },
                new Bank { Id = 10, Name = "سامان", Code = "saman", Color = "#0284c7", IsActive = true, SortOrder = 10, CreatedAt = seedDate, UpdatedAt = seedDate },
                new Bank { Id = 11, Name = "اقتصاد نوین", Code = "enbank", Color = "#7c3aed", IsActive = true, SortOrder = 11, CreatedAt = seedDate, UpdatedAt = seedDate },
                new Bank { Id = 12, Name = "شهر", Code = "shahr", Color = "#dc2626", IsActive = true, SortOrder = 12, CreatedAt = seedDate, UpdatedAt = seedDate },
                new Bank { Id = 13, Name = "رسالت", Code = "resalat", Color = "#0d9488", IsActive = true, SortOrder = 13, CreatedAt = seedDate, UpdatedAt = seedDate },
                new Bank { Id = 14, Name = "رفاه", Code = "refah", Color = "#4338ca", IsActive = true, SortOrder = 14, CreatedAt = seedDate, UpdatedAt = seedDate }
            );
        });

        // ═══ PaymentMethod ═══
        modelBuilder.Entity<PaymentMethod>(entity =>
        {
            entity.ToTable("PaymentMethods");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Code).HasMaxLength(30).IsRequired();
            entity.Property(e => e.Title).HasMaxLength(80).IsRequired();
            entity.Property(e => e.Icon).HasMaxLength(20).IsRequired();
            entity.Property(e => e.ReceiptPrefix).HasMaxLength(10).IsRequired();
            entity.HasIndex(e => e.Code).IsUnique();
            entity.HasIndex(e => new { e.IsActive, e.SortOrder });

            entity.HasData(
                new PaymentMethod { Id = 1, Code = "cash", Title = "نقد", Icon = "💵", ReceiptPrefix = "FAC", RequiredAccountType = null, RequiresCheque = false, CreatesInstallments = false, IsRefund = false, IsDeposit = false, AllowInInvoicePayment = true, AllowInDeposit = true, IsActive = true, SortOrder = 1, CreatedAt = seedDate, UpdatedAt = seedDate },
                new PaymentMethod { Id = 2, Code = "card", Title = "کارتخوان", Icon = "💳", ReceiptPrefix = "FAC", RequiredAccountType = PaymentAccountType.Pos, RequiresCheque = false, CreatesInstallments = false, IsRefund = false, IsDeposit = false, AllowInInvoicePayment = true, AllowInDeposit = true, IsActive = true, SortOrder = 2, CreatedAt = seedDate, UpdatedAt = seedDate },
                new PaymentMethod { Id = 3, Code = "transfer", Title = "کارت به کارت", Icon = "🏦", ReceiptPrefix = "FAC", RequiredAccountType = PaymentAccountType.Card, RequiresCheque = false, CreatesInstallments = false, IsRefund = false, IsDeposit = false, AllowInInvoicePayment = true, AllowInDeposit = true, IsActive = true, SortOrder = 3, CreatedAt = seedDate, UpdatedAt = seedDate },
                new PaymentMethod { Id = 4, Code = "installment", Title = "اقساط", Icon = "📅", ReceiptPrefix = "INS", RequiredAccountType = null, RequiresCheque = false, CreatesInstallments = true, IsRefund = false, IsDeposit = false, AllowInInvoicePayment = true, AllowInDeposit = false, IsActive = true, SortOrder = 4, CreatedAt = seedDate, UpdatedAt = seedDate },
                new PaymentMethod { Id = 5, Code = "cheque", Title = "چک", Icon = "📝", ReceiptPrefix = "CHQ", RequiredAccountType = null, RequiresCheque = true, CreatesInstallments = false, IsRefund = false, IsDeposit = false, AllowInInvoicePayment = false, AllowInDeposit = true, IsActive = true, SortOrder = 5, CreatedAt = seedDate, UpdatedAt = seedDate },
                new PaymentMethod { Id = 6, Code = "deposit", Title = "بیعانه", Icon = "💰", ReceiptPrefix = "DEP", RequiredAccountType = null, RequiresCheque = false, CreatesInstallments = false, IsRefund = false, IsDeposit = true, AllowInInvoicePayment = false, AllowInDeposit = false, IsActive = true, SortOrder = 6, CreatedAt = seedDate, UpdatedAt = seedDate },
                new PaymentMethod { Id = 7, Code = "refund", Title = "بازگشت وجه", Icon = "↩️", ReceiptPrefix = "RFD", RequiredAccountType = null, RequiresCheque = false, CreatesInstallments = false, IsRefund = true, IsDeposit = false, AllowInInvoicePayment = false, AllowInDeposit = false, IsActive = true, SortOrder = 7, CreatedAt = seedDate, UpdatedAt = seedDate }
            );
        });

        // ═══ PatientInvoice ═══
        modelBuilder.Entity<PatientInvoice>(entity =>
        {
            entity.ToTable("PatientInvoices");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.InvoiceNumber).HasMaxLength(50).IsRequired();
            entity.HasIndex(e => e.InvoiceNumber).IsUnique();
            entity.Property(e => e.InvoiceKey).HasMaxLength(64).IsRequired();
            entity.Property(e => e.SessionId).HasMaxLength(64);
            entity.Property(e => e.Title).HasMaxLength(250).IsRequired();
            entity.Property(e => e.InvoiceDate).HasMaxLength(20);
            entity.Property(e => e.InvoiceTime).HasMaxLength(10);

            entity.Property(e => e.SubTotal).HasPrecision(18, 2);
            entity.Property(e => e.DiscountAmount).HasPrecision(18, 2);
            entity.Property(e => e.InsuranceAmount).HasPrecision(18, 2);
            entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
            entity.Property(e => e.PaidAmount).HasPrecision(18, 2);
            entity.Property(e => e.RemainingAmount).HasPrecision(18, 2);

            entity.HasIndex(e => new { e.PatientFolderId, e.InvoiceKey }).IsUnique();
            entity.HasIndex(e => new { e.Status, e.CreatedAt });

            entity.HasOne(e => e.PatientFolder)
                  .WithMany()
                  .HasForeignKey(e => e.PatientFolderId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ═══ PatientInvoiceItem ═══
        modelBuilder.Entity<PatientInvoiceItem>(entity =>
        {
            entity.ToTable("PatientInvoiceItems");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.OdontogramRecordId).HasMaxLength(64).IsRequired();
            entity.Property(e => e.Title).HasMaxLength(250).IsRequired();

            entity.Property(e => e.BasePrice).HasPrecision(18, 2);
            entity.Property(e => e.DiscountAmount).HasPrecision(18, 2);
            entity.Property(e => e.InsuranceAmount).HasPrecision(18, 2);
            entity.Property(e => e.FinalAmount).HasPrecision(18, 2);

            entity.HasIndex(e => e.PatientInvoiceId);

            entity.HasOne(e => e.PatientInvoice)
                  .WithMany(i => i.Items)
                  .HasForeignKey(e => e.PatientInvoiceId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ═══ ClinicPaymentAccount ═══
        modelBuilder.Entity<ClinicPaymentAccount>(entity =>
        {
            entity.ToTable("ClinicPaymentAccounts");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Number).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Owner).HasMaxLength(120).IsRequired();

            entity.HasIndex(e => new { e.Type, e.IsActive });
            entity.HasIndex(e => e.BankId);
            entity.HasIndex(e => e.Type)
                  .IsUnique()
                  .HasFilter("[IsDefault] = 1 AND [IsActive] = 1");

            entity.HasOne(e => e.Bank)
                  .WithMany()
                  .HasForeignKey(e => e.BankId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ═══ PatientCheque ═══
        modelBuilder.Entity<PatientCheque>(entity =>
        {
            entity.ToTable("PatientCheques");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Number).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.Property(e => e.DueDate).HasMaxLength(20);
            entity.Property(e => e.Note).HasMaxLength(500);

            entity.HasIndex(e => e.PatientFolderId);
            entity.HasIndex(e => new { e.Status, e.CreatedAt });
            entity.HasIndex(e => e.BankId);

            entity.HasOne(e => e.PatientFolder)
                  .WithMany()
                  .HasForeignKey(e => e.PatientFolderId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Bank)
                  .WithMany()
                  .HasForeignKey(e => e.BankId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ═══ PatientInstallment ═══
        modelBuilder.Entity<PatientInstallment>(entity =>
        {
            entity.ToTable("PatientInstallments");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PlanId).HasMaxLength(40).IsRequired();
            entity.Property(e => e.Treatment).HasMaxLength(200);
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.Property(e => e.DueDate).HasMaxLength(20);

            entity.HasIndex(e => e.PatientFolderId);
            entity.HasIndex(e => new { e.Status, e.CreatedAt });
            entity.HasIndex(e => e.PlanId);

            entity.HasOne(e => e.PatientFolder)
                  .WithMany()
                  .HasForeignKey(e => e.PatientFolderId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ═══ PatientPayment ═══
        modelBuilder.Entity<PatientPayment>(entity =>
        {
            entity.ToTable("PatientPayments");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ReceiptNumber).HasMaxLength(30).IsRequired();
            entity.HasIndex(e => e.ReceiptNumber).IsUnique();
            entity.Property(e => e.Date).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Time).HasMaxLength(10).IsRequired();
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.Property(e => e.Discount).HasPrecision(18, 2);
            entity.Property(e => e.DiscountNote).HasMaxLength(150);
            entity.Property(e => e.Treatment).HasMaxLength(250);
            entity.Property(e => e.Note).HasMaxLength(500);
            entity.Property(e => e.RefundTo).HasMaxLength(120);

            entity.HasIndex(e => new { e.PatientFolderId, e.PaidAt });
            entity.HasIndex(e => new { e.PaidAt, e.PaymentMethodId });
            entity.HasIndex(e => e.AccountId);
            entity.HasIndex(e => e.DiscountPresetId);

            entity.HasOne(e => e.PatientFolder)
                  .WithMany()
                  .HasForeignKey(e => e.PatientFolderId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.PaymentMethod)
                  .WithMany()
                  .HasForeignKey(e => e.PaymentMethodId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Account)
                  .WithMany()
                  .HasForeignKey(e => e.AccountId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.DiscountPreset)
                  .WithMany()
                  .HasForeignKey(e => e.DiscountPresetId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.RelatedCheque)
                  .WithMany()
                  .HasForeignKey(e => e.RelatedChequeId)
                  .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(e => e.RelatedInstallment)
                  .WithMany()
                  .HasForeignKey(e => e.RelatedInstallmentId)
                  .OnDelete(DeleteBehavior.NoAction);
        });

        // ═══ PatientPaymentAllocation ═══
        modelBuilder.Entity<PatientPaymentAllocation>(entity =>
        {
            entity.ToTable("PatientPaymentAllocations");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.Property(e => e.DiscountAmount).HasPrecision(18, 2);

            entity.HasIndex(e => new { e.PatientPaymentId, e.PatientInvoiceId }).IsUnique();
            entity.HasIndex(e => e.PatientInvoiceId);

            entity.HasOne(e => e.Payment)
                  .WithMany(p => p.Allocations)
                  .HasForeignKey(e => e.PatientPaymentId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Invoice)
                  .WithMany(i => i.Allocations)
                  .HasForeignKey(e => e.PatientInvoiceId)
                  .OnDelete(DeleteBehavior.NoAction);
        });

        // ═══ DiscountPreset ═══
        modelBuilder.Entity<DiscountPreset>(entity =>
        {
            entity.ToTable("DiscountPresets");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Value).HasPrecision(18, 2);
            entity.Property(e => e.Color).HasMaxLength(20).HasDefaultValue("#0ea5b7");
            entity.HasIndex(e => new { e.IsActive, e.SortOrder });

            entity.HasData(
                new DiscountPreset { Id = 1, Title = "تخفیف روز دختر", Type = DiscountValueType.Percent, Value = 10m, Color = "#ec4899", IsActive = true, SortOrder = 1, CreatedAt = seedDate, UpdatedAt = seedDate },
                new DiscountPreset { Id = 2, Title = "تخفیف روز زن", Type = DiscountValueType.Percent, Value = 15m, Color = "#db2777", IsActive = true, SortOrder = 2, CreatedAt = seedDate, UpdatedAt = seedDate },
                new DiscountPreset { Id = 3, Title = "تخفیف روز مرد", Type = DiscountValueType.Percent, Value = 15m, Color = "#2563eb", IsActive = true, SortOrder = 3, CreatedAt = seedDate, UpdatedAt = seedDate },
                new DiscountPreset { Id = 4, Title = "تخفیف روز مادر", Type = DiscountValueType.Percent, Value = 20m, Color = "#e11d48", IsActive = true, SortOrder = 4, CreatedAt = seedDate, UpdatedAt = seedDate },
                new DiscountPreset { Id = 5, Title = "تخفیف روز پدر", Type = DiscountValueType.Percent, Value = 20m, Color = "#0284c7", IsActive = true, SortOrder = 5, CreatedAt = seedDate, UpdatedAt = seedDate },
                new DiscountPreset { Id = 6, Title = "تخفیف نوروز", Type = DiscountValueType.Percent, Value = 15m, Color = "#16a34a", IsActive = true, SortOrder = 6, CreatedAt = seedDate, UpdatedAt = seedDate },
                new DiscountPreset { Id = 7, Title = "تخفیف یلدا", Type = DiscountValueType.Percent, Value = 10m, Color = "#dc2626", IsActive = true, SortOrder = 7, CreatedAt = seedDate, UpdatedAt = seedDate },
                new DiscountPreset { Id = 8, Title = "تخفیف ماه رمضان", Type = DiscountValueType.Percent, Value = 10m, Color = "#0d9488", IsActive = true, SortOrder = 8, CreatedAt = seedDate, UpdatedAt = seedDate },
                new DiscountPreset { Id = 9, Title = "تخفیف دانش‌آموزی", Type = DiscountValueType.Percent, Value = 10m, Color = "#f59e0b", IsActive = true, SortOrder = 9, CreatedAt = seedDate, UpdatedAt = seedDate },
                new DiscountPreset { Id = 10, Title = "تخفیف دانشجویی", Type = DiscountValueType.Percent, Value = 10m, Color = "#6366f1", IsActive = true, SortOrder = 10, CreatedAt = seedDate, UpdatedAt = seedDate },
                new DiscountPreset { Id = 11, Title = "تخفیف سالمندان", Type = DiscountValueType.Percent, Value = 15m, Color = "#8b5cf6", IsActive = true, SortOrder = 11, CreatedAt = seedDate, UpdatedAt = seedDate },
                new DiscountPreset { Id = 12, Title = "تخفیف معرفی دوستان", Type = DiscountValueType.Percent, Value = 10m, Color = "#0ea5b7", IsActive = true, SortOrder = 12, CreatedAt = seedDate, UpdatedAt = seedDate },
                new DiscountPreset { Id = 13, Title = "تخفیف وفاداری", Type = DiscountValueType.Percent, Value = 15m, Color = "#059669", IsActive = true, SortOrder = 13, CreatedAt = seedDate, UpdatedAt = seedDate },
                new DiscountPreset { Id = 14, Title = "تخفیف جشنواره", Type = DiscountValueType.Percent, Value = 20m, Color = "#ea580c", IsActive = true, SortOrder = 14, CreatedAt = seedDate, UpdatedAt = seedDate },
                new DiscountPreset { Id = 15, Title = "تخفیف سازمانی", Type = DiscountValueType.Percent, Value = 15m, Color = "#475569", IsActive = true, SortOrder = 15, CreatedAt = seedDate, UpdatedAt = seedDate }
            );
        });

        // ═══ Clinic (مطب / درمانگاه) ═══
        modelBuilder.Entity<Clinic>(entity =>
        {
            entity.ToTable("Clinics");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.TechnicalManagerName).HasMaxLength(150).IsRequired();
            entity.Property(e => e.MedicalSystemCode).HasMaxLength(50).IsRequired();
            entity.Property(e => e.EstablishmentLicenseNo).HasMaxLength(60);
            entity.Property(e => e.NationalEconomicCode).HasMaxLength(30);

            entity.Property(e => e.Phone).HasMaxLength(30).IsRequired();
            entity.Property(e => e.Mobile).HasMaxLength(20);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.Website).HasMaxLength(200);

            entity.Property(e => e.Province).HasMaxLength(80);
            entity.Property(e => e.City).HasMaxLength(80);
            entity.Property(e => e.PostalCode).HasMaxLength(15);
            entity.Property(e => e.Address).HasMaxLength(500).IsRequired();
            entity.Property(e => e.WorkingHours).HasMaxLength(200);
            entity.Property(e => e.LogoData).HasColumnType("varbinary(max)");
            entity.Property(e => e.LogoContentType).HasMaxLength(100);

            entity.HasIndex(e => e.IsActive);
            entity.Property(e => e.Currency).HasMaxLength(10).IsRequired().HasDefaultValue("IRT");
            // یک رکورد پیش‌فرض تا سیستم از لحظه اول بدون خطا کار کند
            var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            entity.HasData(new Clinic
            {
                Id = 1,
                Type = ClinicType.PrivateOffice,
                Name = "کلینیک دندان‌پزشکی",
                TechnicalManagerName = "",
                MedicalSystemCode = "",
                Phone = "",
                Address = "",
                IsActive = true,
                CreatedAt = seedDate,
                UpdatedAt = seedDate,
                Currency = "IRT",
            });
        });

        modelBuilder.Entity<ClinicSubscription>(entity =>
        {
            entity.ToTable("ClinicSubscriptions");

            entity.HasKey(x => x.Id);

            // هر مطب فقط یک رکورد اشتراک فعال داشته باشد
            entity.HasIndex(x => x.OfficeId)
                  .IsUnique();

            // کلید لایسنس یکتا باشد
            entity.HasIndex(x => x.LicenseKey)
                  .IsUnique();

            entity.Property(x => x.PlanName)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(x => x.LicenseKey)
                  .IsRequired()
                  .HasMaxLength(120);

            entity.Property(x => x.HardwareId)
                  .HasMaxLength(200);

            entity.Property(x => x.SignatureHash)
                  .HasMaxLength(1000);

            entity.Property(x => x.Notes)
                  .HasMaxLength(1000);

            entity.Property(x => x.GracePeriodDays)
                  .HasDefaultValue(7);

            entity.Property(x => x.MaxDoctors)
                  .HasDefaultValue(1);

            entity.Property(x => x.MaxBranches)
                  .HasDefaultValue(1);

            entity.Property(x => x.StorageLimitMb)
                  .HasDefaultValue(3072L);

            entity.Property(x => x.UsedStorageMb)
                  .HasDefaultValue(0L);

            entity.Property(x => x.VerificationIntervalDays)
                  .HasDefaultValue(14);

            entity.Property(x => x.IsSuspended)
                  .HasDefaultValue(false);

            entity.Property(x => x.AutoRenew)
                  .HasDefaultValue(false);

            entity.Property(x => x.UpdatedAt)
                  .HasDefaultValueSql("GETUTCDATE()");
            // رابطه یک‌به‌یک با جدول Clinics از طریق OfficeId
            entity.HasOne(x => x.Clinic)
                  .WithOne(c => c.Subscription)
                  .HasForeignKey<ClinicSubscription>(x => x.OfficeId)
                  .HasPrincipalKey<Clinic>(c => c.Id)
                  .OnDelete(DeleteBehavior.Restrict);
        });
        // ═══ PatientRadiograph ═══
        modelBuilder.Entity<PatientRadiograph>(entity =>
        {
            entity.ToTable("PatientRadiographs");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Type).HasMaxLength(30).IsRequired();
            entity.Property(e => e.Stage).HasMaxLength(30).IsRequired();
            entity.Property(e => e.ToothNo).HasMaxLength(20);
            entity.Property(e => e.Doctor).HasMaxLength(120).IsRequired();
            entity.Property(e => e.Note).HasMaxLength(500);
            entity.Property(e => e.DateLabel).HasMaxLength(30).IsRequired();
            entity.Property(e => e.TimeLabel).HasMaxLength(20).IsRequired();
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.ExternalUrl).HasMaxLength(1000);

            entity.HasIndex(e => new { e.PatientFolderId, e.CreatedAt });

            entity.HasOne(e => e.PatientFolder)
                  .WithMany(p => p.Radiographs)
                  .HasForeignKey(e => e.PatientFolderId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ═══ PatientConsent ═══
        modelBuilder.Entity<PatientConsent>(entity =>
        {
            entity.ToTable("PatientConsents");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).HasMaxLength(250).IsRequired();
            entity.Property(e => e.TemplateKeysJson).HasMaxLength(500).IsRequired();
            entity.Property(e => e.ToothNo).HasMaxLength(50);
            entity.Property(e => e.DoctorName).HasMaxLength(150).IsRequired();
            entity.Property(e => e.DateLabel).HasMaxLength(30).IsRequired();
            entity.Property(e => e.TimeLabel).HasMaxLength(20).IsRequired();
            entity.Property(e => e.SignerRole).HasMaxLength(30).IsRequired();
            entity.Property(e => e.SignerName).HasMaxLength(150).IsRequired();
            entity.Property(e => e.SignerNationalCode).HasMaxLength(20);
            entity.Property(e => e.SignerRelation).HasMaxLength(80);
            entity.Property(e => e.WitnessName).HasMaxLength(150);
            entity.Property(e => e.WitnessRelation).HasMaxLength(80);
            entity.Property(e => e.MedicalSnapshot).HasMaxLength(1000);
            entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
            entity.Property(e => e.Method).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Text).IsRequired();
            entity.Property(e => e.SignatureUrl).HasMaxLength(500);
            entity.Property(e => e.ScanUrl).HasMaxLength(500);
            entity.Property(e => e.BinderNote).HasMaxLength(300);

            entity.HasIndex(e => new { e.PatientFolderId, e.CreatedAt });

            entity.HasOne(e => e.PatientFolder)
                  .WithMany(p => p.Consents)
                  .HasForeignKey(e => e.PatientFolderId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Doctor)
                  .WithMany()
                  .HasForeignKey(e => e.DoctorId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // ═══ BackupRecord ═══
        modelBuilder.Entity<BackupRecord>(entity =>
        {
            entity.ToTable("BackupRecords");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FileName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Type).HasMaxLength(20).IsRequired();
            entity.Property(e => e.DateTimeLabel).HasMaxLength(50).IsRequired();
            entity.Property(e => e.StoragePath).HasMaxLength(500).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
            entity.Property(e => e.ErrorMessage).HasMaxLength(1000);
            entity.HasIndex(e => e.CreatedAt);
        });

        // ═══ BackupSetting ═══
        modelBuilder.Entity<BackupSetting>(entity =>
        {
            entity.ToTable("BackupSettings");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Frequency).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Time).HasMaxLength(10).IsRequired();

            entity.HasData(new BackupSetting
            {
                Id = 1,
                Enabled = false,
                Frequency = "daily",
                Time = "23:00",
                DayOfWeek = 0,
                DayOfMonth = 1,
                MaxBackups = 10,
                IncludeMedia = true,
                UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });
        });

        // ═══ Laboratory ═══
        modelBuilder.Entity<Laboratory>(entity =>
        {
            entity.ToTable("Laboratories");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(160).IsRequired();
            entity.Property(e => e.OwnerName).HasMaxLength(120);
            entity.Property(e => e.Phone).HasMaxLength(30);
            entity.Property(e => e.Mobile).HasMaxLength(30);
            entity.Property(e => e.Address).HasMaxLength(400);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.Specialty).HasMaxLength(200);
            entity.Property(e => e.Notes).HasMaxLength(600);
            entity.HasIndex(e => e.Name);
            entity.HasIndex(e => e.OwnerName);
            entity.HasIndex(e => e.IsActive);
        });

        // ═══ LabOrder ═══
        modelBuilder.Entity<LabOrder>(entity =>
        {
            entity.ToTable("LabOrders");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.OrderNumber).HasMaxLength(40).IsRequired();
            entity.Property(e => e.OrderDate).HasMaxLength(20).IsRequired();
            entity.Property(e => e.DueDate).HasMaxLength(20).IsRequired();
            entity.Property(e => e.DueTime).HasMaxLength(10);
            entity.Property(e => e.TryInDate).HasMaxLength(20);
            entity.Property(e => e.Priority).HasMaxLength(20).IsRequired();
            entity.Property(e => e.CaseType).HasMaxLength(30).IsRequired();
            entity.Property(e => e.ImpressionType).HasMaxLength(40);
            entity.Property(e => e.EnclosureNotes).HasMaxLength(400);
            entity.Property(e => e.DigitalFileLink).HasMaxLength(300);
            entity.Property(e => e.RemakeReason).HasMaxLength(500);
            entity.Property(e => e.Notes).HasMaxLength(1500);
            entity.Property(e => e.LabNotes).HasMaxLength(1000);
            entity.Property(e => e.PaymentStatus).HasMaxLength(20).IsRequired();
            entity.Property(e => e.PaymentMethod).HasMaxLength(30);
            entity.Property(e => e.CreatedByUserId).HasMaxLength(450);

            entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
            entity.Property(e => e.DiscountAmount).HasPrecision(18, 2);
            entity.Property(e => e.PaidAmount).HasPrecision(18, 2);
            entity.Property(e => e.RemainingAmount).HasPrecision(18, 2);

            entity.HasIndex(e => e.OrderNumber).IsUnique();
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.OrderDate);
            entity.HasIndex(e => e.DueDate);
            entity.HasIndex(e => e.PatientFolderId);
            entity.HasIndex(e => e.DoctorId);
            entity.HasIndex(e => e.LaboratoryId);

            entity.HasOne(e => e.PatientFolder)
                  .WithMany()
                  .HasForeignKey(e => e.PatientFolderId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Doctor)
                  .WithMany()
                  .HasForeignKey(e => e.DoctorId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Laboratory)
                  .WithMany(l => l.Orders)
                  .HasForeignKey(e => e.LaboratoryId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.OriginalOrder)
                  .WithMany()
                  .HasForeignKey(e => e.OriginalOrderId)
                  .OnDelete(DeleteBehavior.NoAction);
        });

        // ═══ LabOrderItem ═══
        modelBuilder.Entity<LabOrderItem>(entity =>
        {
            entity.ToTable("LabOrderItems");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ServiceCode).HasMaxLength(80).IsRequired();
            entity.Property(e => e.ServiceTitle).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Category).HasMaxLength(40);
            entity.Property(e => e.Material).HasMaxLength(100);
            entity.Property(e => e.RestorationType).HasMaxLength(80);
            entity.Property(e => e.Arch).HasMaxLength(20);
            entity.Property(e => e.ShadeGuide).HasMaxLength(40);
            entity.Property(e => e.Shade).HasMaxLength(30);
            entity.Property(e => e.StumpShade).HasMaxLength(30);
            entity.Property(e => e.Margin).HasMaxLength(40);
            entity.Property(e => e.Occlusion).HasMaxLength(40);
            entity.Property(e => e.Thickness).HasMaxLength(20);
            entity.Property(e => e.SurfaceFinish).HasMaxLength(40);
            entity.Property(e => e.PonticDesign).HasMaxLength(40);
            entity.Property(e => e.ContactType).HasMaxLength(40);
            entity.Property(e => e.ImplantSystem).HasMaxLength(80);
            entity.Property(e => e.ImplantConnection).HasMaxLength(40);
            entity.Property(e => e.ImplantRetention).HasMaxLength(40);
            entity.Property(e => e.AbutmentType).HasMaxLength(40);
            entity.Property(e => e.ImplantPlatform).HasMaxLength(40);
            entity.Property(e => e.PricingMethod).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Notes).HasMaxLength(600);

            entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
            entity.Property(e => e.TotalPrice).HasPrecision(18, 2);

            entity.HasIndex(e => e.LabOrderId);

            entity.HasOne(e => e.LabOrder)
                  .WithMany(o => o.Items)
                  .HasForeignKey(e => e.LabOrderId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ═══ Inventory ═══
        modelBuilder.Entity<InventoryCategory>(entity =>
        {
            entity.ToTable("InventoryCategories");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Key).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Label).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Icon).HasMaxLength(80).IsRequired();
            entity.HasIndex(e => e.Key).IsUnique();
        });

        modelBuilder.Entity<InventorySupplier>(entity =>
        {
            entity.ToTable("InventorySuppliers");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(160).IsRequired();
            entity.Property(e => e.Phone).HasMaxLength(40);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.Address).HasMaxLength(400);
            entity.Property(e => e.Notes).HasMaxLength(600);
            entity.Property(e => e.Debt).HasPrecision(18, 2);
            entity.HasIndex(e => e.Name);
        });

        modelBuilder.Entity<InventoryItem>(entity =>
        {
            entity.ToTable("InventoryItems");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Code).HasMaxLength(40).IsRequired();
            entity.Property(e => e.Name).HasMaxLength(160).IsRequired();
            entity.Property(e => e.CategoryKey).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Unit).HasMaxLength(30).IsRequired();
            entity.Property(e => e.ExpiryDate).HasMaxLength(20);
            entity.Property(e => e.Stock).HasPrecision(18, 2);
            entity.Property(e => e.MinStock).HasPrecision(18, 2);
            entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
            entity.HasIndex(e => e.Code).IsUnique();
            entity.HasIndex(e => e.CategoryKey);
            entity.HasIndex(e => e.IsActive);
        });

        modelBuilder.Entity<InventoryEntry>(entity =>
        {
            entity.ToTable("InventoryEntries");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.InvoiceNumber).HasMaxLength(60).IsRequired();
            entity.Property(e => e.SupplierName).HasMaxLength(160).IsRequired();
            entity.Property(e => e.Date).HasMaxLength(20).IsRequired();
            entity.Property(e => e.PaymentSummary).HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(600);
            entity.Property(e => e.RecordedBy).HasMaxLength(120);
            entity.Property(e => e.RecordedByUserId).HasMaxLength(450);
            entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
            entity.Property(e => e.PaidAmount).HasPrecision(18, 2);
            entity.Property(e => e.CreditAmount).HasPrecision(18, 2);
            entity.HasIndex(e => e.Date);
            entity.HasIndex(e => e.SupplierId);
            entity.HasOne(e => e.Supplier)
                  .WithMany(s => s.Entries)
                  .HasForeignKey(e => e.SupplierId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<InventoryEntryItem>(entity =>
        {
            entity.ToTable("InventoryEntryItems");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ItemName).HasMaxLength(160).IsRequired();
            entity.Property(e => e.ExpiryDate).HasMaxLength(20);
            entity.Property(e => e.Quantity).HasPrecision(18, 2);
            entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
            entity.Property(e => e.TotalPrice).HasPrecision(18, 2);
            entity.HasOne(e => e.Entry)
                  .WithMany(x => x.Items)
                  .HasForeignKey(e => e.EntryId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.InventoryItem)
                  .WithMany(i => i.EntryItems)
                  .HasForeignKey(e => e.InventoryItemId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<InventoryEntryPayment>(entity =>
        {
            entity.ToTable("InventoryEntryPayments");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Method).HasMaxLength(30).IsRequired();
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.HasOne(e => e.Entry)
                  .WithMany(x => x.Payments)
                  .HasForeignKey(e => e.EntryId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<InventoryExit>(entity =>
        {
            entity.ToTable("InventoryExits");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ItemName).HasMaxLength(160).IsRequired();
            entity.Property(e => e.Date).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Type).HasMaxLength(30).IsRequired();
            entity.Property(e => e.PatientName).HasMaxLength(160);
            entity.Property(e => e.Description).HasMaxLength(600);
            entity.Property(e => e.RecordedBy).HasMaxLength(120);
            entity.Property(e => e.RecordedByUserId).HasMaxLength(450);
            entity.Property(e => e.Quantity).HasPrecision(18, 2);
            entity.HasIndex(e => e.Date);
            entity.HasIndex(e => e.InventoryItemId);
            entity.HasIndex(e => e.Type);
            entity.HasOne(e => e.InventoryItem)
                  .WithMany(i => i.Exits)
                  .HasForeignKey(e => e.InventoryItemId)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.PatientFolder)
                  .WithMany()
                  .HasForeignKey(e => e.PatientFolderId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<InventoryStocktaking>(entity =>
        {
            entity.ToTable("InventoryStocktakings");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Date).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Responsible).HasMaxLength(120).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Notes).HasMaxLength(600);
            entity.Property(e => e.RecordedByUserId).HasMaxLength(450);
            entity.HasIndex(e => e.Date);
        });

        modelBuilder.Entity<InventoryStocktakingLine>(entity =>
        {
            entity.ToTable("InventoryStocktakingLines");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ItemName).HasMaxLength(160).IsRequired();
            entity.Property(e => e.SystemStock).HasPrecision(18, 2);
            entity.Property(e => e.ActualStock).HasPrecision(18, 2);
            entity.Property(e => e.Difference).HasPrecision(18, 2);
            entity.HasOne(e => e.Stocktaking)
                  .WithMany(s => s.Lines)
                  .HasForeignKey(e => e.StocktakingId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.InventoryItem)
                  .WithMany(i => i.StocktakingLines)
                  .HasForeignKey(e => e.InventoryItemId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ═══ Equipment & Repairs ═══
        modelBuilder.Entity<ClinicEquipment>(entity =>
        {
            entity.ToTable("ClinicEquipments");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Code).HasMaxLength(40).IsRequired();
            entity.Property(e => e.Name).HasMaxLength(180).IsRequired();
            entity.Property(e => e.Category).HasMaxLength(60).IsRequired();
            entity.Property(e => e.Brand).HasMaxLength(100);
            entity.Property(e => e.Model).HasMaxLength(100);
            entity.Property(e => e.SerialNumber).HasMaxLength(100);
            entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
            entity.Property(e => e.Location).HasMaxLength(120);
            entity.Property(e => e.WarrantyUntil).HasMaxLength(20);
            entity.Property(e => e.PurchaseDate).HasMaxLength(20);
            entity.Property(e => e.PurchasePrice).HasPrecision(18, 2);
            entity.Property(e => e.SupplierName).HasMaxLength(160);
            entity.Property(e => e.InvoiceNumber).HasMaxLength(60);
            entity.Property(e => e.Notes).HasMaxLength(800);
            entity.HasIndex(e => e.Code).IsUnique();
            entity.HasIndex(e => e.Status);
        });

        modelBuilder.Entity<EquipmentMovement>(entity =>
        {
            entity.ToTable("EquipmentMovements");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RecordNumber).HasMaxLength(40).IsRequired();
            entity.Property(e => e.EquipmentName).HasMaxLength(180).IsRequired();
            entity.Property(e => e.Type).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
            entity.Property(e => e.PartyName).HasMaxLength(160).IsRequired();
            entity.Property(e => e.PartyPhone).HasMaxLength(40);
            entity.Property(e => e.HandedOverTo).HasMaxLength(160);
            entity.Property(e => e.HandedOverBy).HasMaxLength(160);
            entity.Property(e => e.HandoverDate).HasMaxLength(20).IsRequired();
            entity.Property(e => e.ExpectedReturnDate).HasMaxLength(20);
            entity.Property(e => e.ActualReturnDate).HasMaxLength(20);
            entity.Property(e => e.InvoiceNumber).HasMaxLength(60);
            entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
            entity.Property(e => e.DepositAmount).HasPrecision(18, 2);
            entity.Property(e => e.FinalPaidAmount).HasPrecision(18, 2);
            entity.Property(e => e.PaidAmount).HasPrecision(18, 2);
            entity.Property(e => e.RemainingAmount).HasPrecision(18, 2);
            entity.Property(e => e.PaymentDirection).HasMaxLength(10).IsRequired();
            entity.Property(e => e.PaymentMethod).HasMaxLength(30);
            entity.Property(e => e.PaymentStatus).HasMaxLength(20).IsRequired();
            entity.Property(e => e.IssueDescription).HasMaxLength(1000);
            entity.Property(e => e.Notes).HasMaxLength(800);
            entity.Property(e => e.CreatedByUserId).HasMaxLength(450);
            entity.HasIndex(e => e.RecordNumber).IsUnique();
            entity.HasIndex(e => e.EquipmentId);
            entity.HasIndex(e => e.Type);
            entity.HasIndex(e => e.Status);
            entity.HasOne(e => e.Equipment)
                  .WithMany(q => q.Movements)
                  .HasForeignKey(e => e.EquipmentId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}