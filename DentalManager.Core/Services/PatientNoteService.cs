using DentalManager.Application.DTOs.PatientNotes;
using DentalManager.Application.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Core.Services;

public class PatientNoteService : IPatientNoteService
{
    private readonly DentalContext _ctx;

    public PatientNoteService(DentalContext ctx) => _ctx = ctx;

    public async Task<List<PatientNoteDto>> GetByPatientAsync(long patientId, CancellationToken ct = default)
    {
        var items = await _ctx.PatientNotes
            .AsNoTracking()
            .Where(n => n.PatientFolderId == patientId)
            .OrderByDescending(n => n.Priority == "high" ? 3 : n.Priority == "medium" ? 2 : 1)
            .ThenByDescending(n => n.CreatedAt)
            .ToListAsync(ct);

        return items.Select(Map).ToList();
    }

    public async Task<PatientNoteDto> CreateAsync(
        long patientId,
        PatientNoteCreateDto dto,
        string? currentUserName,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Content))
            throw new InvalidOperationException("متن یادداشت نمی‌تواند خالی باشد.");

        var patientExists = await _ctx.PatientFolders.AnyAsync(p => p.Id == patientId, ct);
        if (!patientExists)
            throw new KeyNotFoundException($"Patient {patientId} not found");

        var author = !string.IsNullOrWhiteSpace(dto.Author)
            ? dto.Author.Trim()
            : !string.IsNullOrWhiteSpace(currentUserName)
                ? currentUserName.Trim()
                : "کاربر جاری";

        var now = DateTime.UtcNow;
        var entity = new PatientNote
        {
            PatientFolderId = patientId,
            Author = author,
            Content = dto.Content.Trim(),
            Priority = NormalizePriority(dto.Priority),
            CreatedAt = now,
            UpdatedAt = now
        };

        _ctx.PatientNotes.Add(entity);
        await _ctx.SaveChangesAsync(ct);

        return Map(entity);
    }

    public async Task<PatientNoteDto> UpdateAsync(
        long patientId,
        int noteId,
        PatientNoteUpdateDto dto,
        CancellationToken ct = default)
    {
        var entity = await _ctx.PatientNotes
            .FirstOrDefaultAsync(n => n.Id == noteId && n.PatientFolderId == patientId, ct)
            ?? throw new KeyNotFoundException($"Note {noteId} not found");

        if (dto.Content != null)
        {
            if (string.IsNullOrWhiteSpace(dto.Content))
                throw new InvalidOperationException("متن یادداشت نمی‌تواند خالی باشد.");
            entity.Content = dto.Content.Trim();
        }

        if (dto.Priority != null)
            entity.Priority = NormalizePriority(dto.Priority);

        entity.UpdatedAt = DateTime.UtcNow;
        await _ctx.SaveChangesAsync(ct);

        return Map(entity);
    }

    public async Task DeleteAsync(long patientId, int noteId, CancellationToken ct = default)
    {
        var entity = await _ctx.PatientNotes
            .FirstOrDefaultAsync(n => n.Id == noteId && n.PatientFolderId == patientId, ct)
            ?? throw new KeyNotFoundException($"Note {noteId} not found");

        _ctx.PatientNotes.Remove(entity);
        await _ctx.SaveChangesAsync(ct);
    }

    private static string NormalizePriority(string? priority)
    {
        var p = priority?.Trim().ToLowerInvariant();
        return p is "high" or "medium" or "low" ? p : "medium";
    }

    private static int PriorityWeight(string? priority) => priority switch
    {
        "high" => 3,
        "medium" => 2,
        _ => 1
    };

    private static PatientNoteDto Map(PatientNote n) => new()
    {
        Id = n.Id,
        PatientId = n.PatientFolderId,
        Author = n.Author,
        Content = n.Content,
        Priority = n.Priority,
        CreatedAt = DateTime.SpecifyKind(n.CreatedAt, DateTimeKind.Utc),
        UpdatedAt = DateTime.SpecifyKind(n.UpdatedAt, DateTimeKind.Utc)
    };
}