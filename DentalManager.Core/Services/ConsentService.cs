using System.Text.Json;
using DentalManager.Application.DTOs.Consent;
using DentalManager.Application.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Core.Services;

public class ConsentService : IConsentService
{
    private readonly DentalContext _db;
    private readonly string _webRootPath;

    private const long MaxFileSizeBytes = 2 * 1024 * 1024; // 2MB

    public ConsentService(DentalContext db)
    {
        _db = db;
        _webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
    }

    public async Task<List<ConsentResponseDto>> GetByPatientAsync(long patientId, CancellationToken ct = default)
    {
        var items = await _db.PatientConsents
            .AsNoTracking()
            .Where(x => x.PatientFolderId == patientId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(ct);

        return items.Select(MapToDto).ToList();
    }

    public async Task<ConsentResponseDto> CreateAsync(
        long patientId,
        CreateConsentDto req,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.Title) || string.IsNullOrWhiteSpace(req.Text))
            throw new ArgumentException("عنوان و متن رضایت‌نامه الزامی است.");

        string? signatureUrl = null;
        string? scanUrl = null;

        if (req.SignatureStream != null && (req.SignatureLength ?? 0) > 0)
        {
            if (req.SignatureLength > MaxFileSizeBytes)
                throw new ArgumentException("حجم تصویر امضا بیش از حد مجاز است.");
            signatureUrl = await SaveFileAsync(patientId, req.SignatureStream, ".png", ct);
        }

        if (req.ScanStream != null && (req.ScanLength ?? 0) > 0)
        {
            if (req.ScanLength > MaxFileSizeBytes)
                throw new ArgumentException("حجم تصویر اسکن بیش از حد مجاز است.");
            scanUrl = await SaveFileAsync(patientId, req.ScanStream, ".webp", ct);
        }

        var status = req.Method switch
        {
            "digital" => !string.IsNullOrWhiteSpace(signatureUrl) ? "signed_digital" : "pending",
            "physical" => !string.IsNullOrWhiteSpace(scanUrl) ? "signed_scan" : "physical_only",
            _ => !string.IsNullOrWhiteSpace(scanUrl) ? "signed_scan" : "pending"
        };

        var entity = new PatientConsent
        {
            PatientFolderId = patientId,
            DoctorId = req.DoctorId,
            Title = req.Title.Trim(),
            TemplateKeysJson = JsonSerializer.Serialize(req.TemplateKeys ?? new List<string>()),
            ToothNo = string.IsNullOrWhiteSpace(req.ToothNo) ? null : req.ToothNo.Trim(),
            DoctorName = string.IsNullOrWhiteSpace(req.Doctor) ? "ثبت‌شده توسط منشی" : req.Doctor.Trim(),
            DateLabel = req.DateLabel,
            TimeLabel = req.TimeLabel,
            CreatedAt = req.CreatedAt > 0 ? req.CreatedAt : DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            SignerRole = req.SignerRole,
            SignerName = req.SignerName.Trim(),
            SignerNationalCode = string.IsNullOrWhiteSpace(req.SignerNationalCode) ? null : req.SignerNationalCode.Trim(),
            SignerRelation = string.IsNullOrWhiteSpace(req.SignerRelation) ? null : req.SignerRelation.Trim(),
            IsIlliterate = req.IsIlliterate,
            WitnessName = req.IsIlliterate ? req.WitnessName?.Trim() : null,
            WitnessRelation = req.IsIlliterate ? req.WitnessRelation?.Trim() : null,
            MedicalSnapshot = string.IsNullOrWhiteSpace(req.MedicalSnapshot) ? null : req.MedicalSnapshot.Trim(),
            Status = status,
            Method = req.Method,
            Text = req.Text.Trim(),
            SignatureUrl = signatureUrl,
            ScanUrl = scanUrl,
            BinderNote = string.IsNullOrWhiteSpace(req.BinderNote) ? null : req.BinderNote.Trim()
        };

        _db.PatientConsents.Add(entity);
        await _db.SaveChangesAsync(ct);

        return MapToDto(entity);
    }

    public async Task<ConsentResponseDto?> AttachScanAsync(
        long patientId,
        long id,
        AttachConsentScanDto req,
        CancellationToken ct = default)
    {
        var entity = await _db.PatientConsents
            .FirstOrDefaultAsync(x => x.PatientFolderId == patientId && x.Id == id, ct);

        if (entity == null) return null;

        if (req.FileLength <= 0 || req.FileLength > MaxFileSizeBytes)
            throw new ArgumentException("حجم فایل باید کمتر از ۲ مگابایت باشد.");

        if (!string.IsNullOrWhiteSpace(entity.ScanUrl))
            DeletePhysicalFile(entity.ScanUrl);

        entity.ScanUrl = await SaveFileAsync(patientId, req.FileStream, ".webp", ct);
        entity.Status = "signed_scan";

        await _db.SaveChangesAsync(ct);
        return MapToDto(entity);
    }

    public async Task<ConsentResponseDto?> MarkAsPhysicalAsync(
        long patientId,
        long id,
        CancellationToken ct = default)
    {
        var entity = await _db.PatientConsents
            .FirstOrDefaultAsync(x => x.PatientFolderId == patientId && x.Id == id, ct);

        if (entity == null) return null;

        entity.Status = "physical_only";
        await _db.SaveChangesAsync(ct);
        return MapToDto(entity);
    }

    public async Task<bool> DeleteAsync(long patientId, long id, CancellationToken ct = default)
    {
        var entity = await _db.PatientConsents
            .FirstOrDefaultAsync(x => x.PatientFolderId == patientId && x.Id == id, ct);

        if (entity == null) return false;

        if (entity.Status != "pending")
            throw new InvalidOperationException("رضایت‌نامه‌های امضاشده یا بایگانی‌شده قابل حذف نیستند.");

        if (!string.IsNullOrWhiteSpace(entity.SignatureUrl))
            DeletePhysicalFile(entity.SignatureUrl);
        if (!string.IsNullOrWhiteSpace(entity.ScanUrl))
            DeletePhysicalFile(entity.ScanUrl);

        _db.PatientConsents.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    private async Task<string> SaveFileAsync(long patientId, Stream stream, string extension, CancellationToken ct)
    {
        var folder = Path.Combine(_webRootPath, "uploads", "consents", patientId.ToString());
        Directory.CreateDirectory(folder);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(folder, fileName);

        await using var fileStream = new FileStream(fullPath, FileMode.Create);
        await stream.CopyToAsync(fileStream, ct);

        return $"/uploads/consents/{patientId}/{fileName}";
    }

    private void DeletePhysicalFile(string relativeUrl)
    {
        var relativePath = relativeUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.Combine(_webRootPath, relativePath);
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }

    private static ConsentResponseDto MapToDto(PatientConsent x)
    {
        List<string> keys;
        try
        {
            keys = JsonSerializer.Deserialize<List<string>>(x.TemplateKeysJson) ?? new List<string>();
        }
        catch
        {
            keys = new List<string>();
        }

        return new ConsentResponseDto
        {
            Id = x.Id.ToString(),
            PatientId = x.PatientFolderId,
            DoctorId = x.DoctorId,
            Title = x.Title,
            TemplateKeys = keys,
            ToothNo = x.ToothNo,
            Doctor = x.DoctorName,
            DateLabel = x.DateLabel,
            TimeLabel = x.TimeLabel,
            CreatedAt = x.CreatedAt,
            SignerRole = x.SignerRole,
            SignerName = x.SignerName,
            SignerNationalCode = x.SignerNationalCode,
            SignerRelation = x.SignerRelation,
            IsIlliterate = x.IsIlliterate,
            WitnessName = x.WitnessName,
            WitnessRelation = x.WitnessRelation,
            MedicalSnapshot = x.MedicalSnapshot,
            Status = x.Status,
            Method = x.Method,
            Text = x.Text,
            SignatureDataUrl = x.SignatureUrl,
            ScanDataUrl = x.ScanUrl,
            BinderNote = x.BinderNote
        };
    }
}