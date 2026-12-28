using DentalManager.Application.DTOs.Radiograph;
using DentalManager.Application.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Core.Services;

public class RadiologyService : IRadiologyService
{
    private readonly DentalContext _db;
    private readonly string _webRootPath;

    private const long MaxFileSizeBytes = 700 * 1024;

    public RadiologyService(DentalContext db)
    {
        _db = db;
        _webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
    }

    public async Task<List<RadiographResponseDto>> GetByPatientAsync(long patientId, CancellationToken ct = default)
    {
        return await _db.PatientRadiographs
            .AsNoTracking()
            .Where(x => x.PatientFolderId == patientId)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new RadiographResponseDto
            {
                Id = x.Id.ToString(),
                PatientId = x.PatientFolderId,
                Title = x.Title,
                Type = x.Type,
                Stage = x.Stage,
                ToothNo = x.ToothNo,
                Doctor = x.Doctor,
                Note = x.Note,
                DateLabel = x.DateLabel,
                TimeLabel = x.TimeLabel,
                CreatedAt = x.CreatedAt,
                ImageUrl = x.ImageUrl,
                ExternalUrl = x.ExternalUrl,
                SizeBytes = x.SizeBytes,
                OriginalSizeBytes = x.OriginalSizeBytes
            })
            .ToListAsync(ct);
    }

    public async Task<RadiographResponseDto> CreateAsync(
        long patientId,
        CreateRadiographDto req,
        CancellationToken ct = default)
    {
        if (req.FileStream == null && string.IsNullOrWhiteSpace(req.ExternalUrl))
            throw new ArgumentException("فایل تصویر یا لینک مرکز رادیولوژی الزامی است.");

        string? savedRelativeUrl = null;
        long? finalSizeBytes = null;

        if (req.FileStream != null)
        {
            var length = req.FileLength ?? 0;
            if (length <= 0 || length > MaxFileSizeBytes)
                throw new ArgumentException("حجم فایل باید کمتر از ۶۰۰ کیلوبایت باشد.");

            var folder = Path.Combine(_webRootPath, "uploads", "radiology", patientId.ToString());
            Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid():N}.webp";
            var fullPath = Path.Combine(folder, fileName);

            await using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await req.FileStream.CopyToAsync(stream, ct);
            }

            savedRelativeUrl = $"/uploads/radiology/{patientId}/{fileName}";
            finalSizeBytes = length;
        }

        var entity = new PatientRadiograph
        {
            PatientFolderId = patientId,
            Title = req.Title.Trim(),
            Type = req.Type,
            Stage = req.Stage,
            ToothNo = string.IsNullOrWhiteSpace(req.ToothNo) ? null : req.ToothNo.Trim(),
            Doctor = string.IsNullOrWhiteSpace(req.Doctor) ? "ثبت‌شده توسط منشی" : req.Doctor.Trim(),
            Note = string.IsNullOrWhiteSpace(req.Note) ? null : req.Note.Trim(),
            DateLabel = req.DateLabel,
            TimeLabel = req.TimeLabel,
            CreatedAt = req.CreatedAt > 0 ? req.CreatedAt : DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            ImageUrl = savedRelativeUrl,
            ExternalUrl = string.IsNullOrWhiteSpace(req.ExternalUrl) ? null : req.ExternalUrl.Trim(),
            SizeBytes = finalSizeBytes,
            OriginalSizeBytes = req.OriginalSizeBytes
        };

        _db.PatientRadiographs.Add(entity);
        await _db.SaveChangesAsync(ct);

        return new RadiographResponseDto
        {
            Id = entity.Id.ToString(),
            PatientId = entity.PatientFolderId,
            Title = entity.Title,
            Type = entity.Type,
            Stage = entity.Stage,
            ToothNo = entity.ToothNo,
            Doctor = entity.Doctor,
            Note = entity.Note,
            DateLabel = entity.DateLabel,
            TimeLabel = entity.TimeLabel,
            CreatedAt = entity.CreatedAt,
            ImageUrl = entity.ImageUrl,
            ExternalUrl = entity.ExternalUrl,
            SizeBytes = entity.SizeBytes,
            OriginalSizeBytes = entity.OriginalSizeBytes
        };
    }

    public async Task<bool> DeleteAsync(long patientId, long id, CancellationToken ct = default)
    {
        var entity = await _db.PatientRadiographs
            .FirstOrDefaultAsync(x => x.PatientFolderId == patientId && x.Id == id, ct);

        if (entity == null)
            return false;

        if (!string.IsNullOrWhiteSpace(entity.ImageUrl))
        {
            var relativePath = entity.ImageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.Combine(_webRootPath, relativePath);
            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }

        _db.PatientRadiographs.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}