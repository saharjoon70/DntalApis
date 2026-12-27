using DentalManager.Application.DTOs.Settings;
using DentalManager.Application.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Core.Services;

public class ClinicSettingsService : IClinicSettingsService
{
    private readonly DentalContext _ctx;

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".png", ".jpg", ".jpeg", ".webp"
    };

    private static readonly HashSet<string> AllowedImageTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/png", "image/jpeg", "image/webp"
    };

    private static readonly HashSet<string> AllowedCurrencies = new(StringComparer.OrdinalIgnoreCase)
    {
        "IRT", "IRR"
    };

    private const long MinLogoBytes = 5 * 1024;            // 5 KB
    private const long MaxLogoBytes = 300 * 1024;          // 300 KB
    private const long MaxSignatureSizeBytes = 500 * 1024; // 500 KB

    public ClinicSettingsService(DentalContext ctx) => _ctx = ctx;

    public async Task<ClinicDto> GetCurrentClinicAsync(int? officeId = null, CancellationToken ct = default)
    {
        Clinic? clinic = null;

        if (officeId.HasValue && officeId.Value > 0)
            clinic = await _ctx.Clinics.AsNoTracking().FirstOrDefaultAsync(c => c.Id == officeId.Value, ct);

        clinic ??= await _ctx.Clinics.AsNoTracking().OrderBy(c => c.Id).FirstOrDefaultAsync(ct);

        if (clinic == null)
        {
            clinic = new Clinic
            {
                Type = ClinicType.PrivateOffice,
                Name = "کلینیک دندان‌پزشکی",
                Currency = "IRT",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _ctx.Clinics.Add(clinic);
            await _ctx.SaveChangesAsync(ct);
        }

        return Map(clinic);
    }

    public async Task<ClinicDto> UpdateClinicAsync(int clinicId, UpdateClinicDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new InvalidOperationException("نام مطب یا کلینیک الزامی است.");
        if (string.IsNullOrWhiteSpace(dto.Phone))
            throw new InvalidOperationException("شماره تماس اصلی الزامی است.");

        var clinic = await _ctx.Clinics.FirstOrDefaultAsync(c => c.Id == clinicId, ct)
            ?? throw new KeyNotFoundException("مطب یا کلینیک مورد نظر یافت نشد.");

        clinic.Type = dto.Type;
        clinic.Name = dto.Name.Trim();
        clinic.TechnicalManagerName = dto.TechnicalManagerName?.Trim() ?? "";
        clinic.MedicalSystemCode = dto.MedicalSystemCode?.Trim() ?? "";
        clinic.EstablishmentLicenseNo = NullIfEmpty(dto.EstablishmentLicenseNo);
        clinic.NationalEconomicCode = NullIfEmpty(dto.NationalEconomicCode);
        clinic.Phone = dto.Phone.Trim();
        clinic.Mobile = NullIfEmpty(dto.Mobile);
        clinic.Email = NullIfEmpty(dto.Email);
        clinic.Website = NullIfEmpty(dto.Website);
        clinic.Province = NullIfEmpty(dto.Province);
        clinic.City = NullIfEmpty(dto.City);
        clinic.PostalCode = NullIfEmpty(dto.PostalCode);
        clinic.Address = dto.Address?.Trim() ?? "";
        clinic.WorkingHours = NullIfEmpty(dto.WorkingHours);
        clinic.UpdatedAt = DateTime.UtcNow;

        await _ctx.SaveChangesAsync(ct);
        return Map(clinic);
    }

    public async Task<string> UpdateCurrencyAsync(int clinicId, string currency, CancellationToken ct = default)
    {
        var normalized = currency?.Trim().ToUpperInvariant() ?? "";
        if (!AllowedCurrencies.Contains(normalized))
            throw new InvalidOperationException("در حال حاضر فقط ریال (IRR) و تومان (IRT) فعال هستند.");

        var clinic = await _ctx.Clinics.FirstOrDefaultAsync(c => c.Id == clinicId, ct)
            ?? throw new KeyNotFoundException("مطب یا کلینیک مورد نظر یافت نشد.");

        clinic.Currency = normalized;
        clinic.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync(ct);

        return clinic.Currency;
    }

    public async Task<string> UploadLogoAsync(
        int clinicId,
        Stream fileStream,
        string fileName,
        string contentType,
        long fileSize,
        CancellationToken ct = default)
    {
        if (fileSize < MinLogoBytes)
            throw new InvalidOperationException("حجم لوگو خیلی کم است (حداقل ۵ کیلوبایت).");
        if (fileSize > MaxLogoBytes)
            throw new InvalidOperationException("حجم لوگو نباید بیشتر از ۳۰۰ کیلوبایت باشد.");

        var ext = Path.GetExtension(fileName);
        if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
            throw new InvalidOperationException("فقط فرمت‌های PNG, JPG, JPEG و WEBP مجاز هستند.");

        var clinic = await _ctx.Clinics.FirstOrDefaultAsync(c => c.Id == clinicId, ct)
            ?? throw new KeyNotFoundException("مطب یا کلینیک مورد نظر یافت نشد.");

        using var ms = new MemoryStream();
        await fileStream.CopyToAsync(ms, ct);

        clinic.LogoData = ms.ToArray();
        clinic.LogoContentType = string.IsNullOrWhiteSpace(contentType)
            ? GetContentTypeFromExtension(ext)
            : contentType;
        clinic.UpdatedAt = DateTime.UtcNow;

        await _ctx.SaveChangesAsync(ct);

        return BuildLogoDataUrl(clinic.LogoData, clinic.LogoContentType)!;
    }

    public async Task DeleteLogoAsync(int clinicId, CancellationToken ct = default)
    {
        var clinic = await _ctx.Clinics.FirstOrDefaultAsync(c => c.Id == clinicId, ct)
            ?? throw new KeyNotFoundException("مطب یا کلینیک مورد نظر یافت نشد.");

        clinic.LogoData = null;
        clinic.LogoContentType = null;
        clinic.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync(ct);
    }

    public async Task<string> UploadSignatureAsync(
        int clinicId,
        Stream fileStream,
        string fileName,
        string contentType,
        long fileSize,
        CancellationToken ct = default)
    {
        var clinic = await _ctx.Clinics.FirstOrDefaultAsync(c => c.Id == clinicId, ct)
            ?? throw new KeyNotFoundException("مطب یا کلینیک مورد نظر یافت نشد.");

        var (bytes, mime) = await ReadAndValidateImageAsync(fileStream, fileName, contentType, fileSize, ct);
        clinic.SignatureImage = bytes;
        clinic.SignatureContentType = mime;
        clinic.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync(ct);

        return BuildLogoDataUrl(bytes, mime)!;
    }

    public async Task DeleteSignatureAsync(int clinicId, CancellationToken ct = default)
    {
        var clinic = await _ctx.Clinics.FirstOrDefaultAsync(c => c.Id == clinicId, ct)
            ?? throw new KeyNotFoundException("مطب یا کلینیک مورد نظر یافت نشد.");

        clinic.SignatureImage = null;
        clinic.SignatureContentType = null;
        clinic.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync(ct);
    }

    public async Task<string> UploadStampAsync(
        int clinicId,
        Stream fileStream,
        string fileName,
        string contentType,
        long fileSize,
        CancellationToken ct = default)
    {
        var clinic = await _ctx.Clinics.FirstOrDefaultAsync(c => c.Id == clinicId, ct)
            ?? throw new KeyNotFoundException("مطب یا کلینیک مورد نظر یافت نشد.");

        var (bytes, mime) = await ReadAndValidateImageAsync(fileStream, fileName, contentType, fileSize, ct);
        clinic.StampImage = bytes;
        clinic.StampContentType = mime;
        clinic.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync(ct);

        return BuildLogoDataUrl(bytes, mime)!;
    }

    public async Task DeleteStampAsync(int clinicId, CancellationToken ct = default)
    {
        var clinic = await _ctx.Clinics.FirstOrDefaultAsync(c => c.Id == clinicId, ct)
            ?? throw new KeyNotFoundException("مطب یا کلینیک مورد نظر یافت نشد.");

        clinic.StampImage = null;
        clinic.StampContentType = null;
        clinic.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync(ct);
    }

    private static async Task<(byte[] Bytes, string ContentType)> ReadAndValidateImageAsync(
        Stream fileStream,
        string fileName,
        string contentType,
        long fileSize,
        CancellationToken ct)
    {
        if (fileSize <= 0)
            throw new ArgumentException("فایل تصویری انتخاب نشده است.");

        if (fileSize > MaxSignatureSizeBytes)
            throw new ArgumentException("حجم تصویر نباید بیشتر از ۵۰۰ کیلوبایت باشد.");

        var ext = Path.GetExtension(fileName);
        if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
            throw new ArgumentException("فقط فرمت‌های PNG، JPG، JPEG و WebP مجاز هستند.");

        var mime = string.IsNullOrWhiteSpace(contentType)
            ? GetContentTypeFromExtension(ext)
            : contentType;

        if (!AllowedImageTypes.Contains(mime))
            throw new ArgumentException("فقط فرمت‌های PNG، JPG و WebP مجاز هستند.");

        await using var ms = new MemoryStream();
        await fileStream.CopyToAsync(ms, ct);
        return (ms.ToArray(), mime);
    }

    private static string? BuildLogoDataUrl(byte[]? data, string? contentType)
    {
        if (data == null || data.Length == 0) return null;
        var mime = string.IsNullOrWhiteSpace(contentType) ? "image/png" : contentType;
        return $"data:{mime};base64,{Convert.ToBase64String(data)}";
    }

    private static string GetContentTypeFromExtension(string ext) => ext.ToLowerInvariant() switch
    {
        ".jpg" or ".jpeg" => "image/jpeg",
        ".webp" => "image/webp",
        _ => "image/png"
    };

    private static string? NullIfEmpty(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static ClinicDto Map(Clinic c) => new()
    {
        Id = c.Id,
        Type = c.Type,
        Name = c.Name,
        TechnicalManagerName = c.TechnicalManagerName,
        MedicalSystemCode = c.MedicalSystemCode,
        EstablishmentLicenseNo = c.EstablishmentLicenseNo,
        NationalEconomicCode = c.NationalEconomicCode,
        Phone = c.Phone,
        Mobile = c.Mobile,
        Email = c.Email,
        Website = c.Website,
        Province = c.Province,
        City = c.City,
        PostalCode = c.PostalCode,
        Address = c.Address,
        WorkingHours = c.WorkingHours,
        Currency = string.IsNullOrWhiteSpace(c.Currency) ? "IRT" : c.Currency,
        LogoUrl = BuildLogoDataUrl(c.LogoData, c.LogoContentType),
        SignatureUrl = BuildLogoDataUrl(c.SignatureImage, c.SignatureContentType),
        StampUrl = BuildLogoDataUrl(c.StampImage, c.StampContentType),
        IsActive = c.IsActive
    };
}