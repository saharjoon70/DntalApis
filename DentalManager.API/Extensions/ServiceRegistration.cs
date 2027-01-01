using DentalManager.API.Services;
using DentalManager.Application.Interfaces;
using DentalManager.Core.Services;
using DentalManager.Domain.Entities;


namespace DentalManager.API.Extensions;

public static class ServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // ========== سرویس‌های Core ==========
        services.AddHostedService<DatabaseWarmupService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IStaffService, StaffService>();
        services.AddScoped<IContractService, ContractService>();
        services.AddSingleton<ISmsService, SmsService>();
        services.AddScoped<IPatientService, PatientService>();
        services.AddScoped<IDoctorService, DoctorService>();
        services.AddScoped<IServiceService, ServiceService>();
        services.AddScoped<ITariffService, TariffService>();
        services.AddScoped<IInsuranceService, InsuranceService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<IShiftService, ShiftService>();
        services.AddScoped<IOdontogramService, OdontogramService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IPatientNoteService, PatientNoteService>();
        services.AddScoped<IDiscountPresetService, DiscountPresetService>();
        services.AddScoped<IClinicSettingsService, ClinicSettingsService>();
        services.AddScoped<ILicenseService, LicenseService>();
        services.AddScoped<IRadiologyService, RadiologyService>();
        services.AddSingleton<BackupScheduleSignal>();
        services.AddScoped<IBackupService, BackupService>();
        services.AddHostedService<AutoBackupBackgroundService>();
        services.AddScoped<IConsentService, ConsentService>();
        services.AddScoped<ILabService, LabService>();
        services.AddScoped<IInventoryService, InventoryService>();
        services.AddScoped<IEquipmentService, EquipmentService>();
        // ========== Repository ها ==========


        return services;
    }
}