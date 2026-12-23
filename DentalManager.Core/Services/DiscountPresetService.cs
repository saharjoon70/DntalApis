using DentalManager.Application.DTOs.Discounts;
using DentalManager.Application.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Core.Services;

public class DiscountPresetService : IDiscountPresetService
{
    private readonly DentalContext _ctx;

    public DiscountPresetService(DentalContext ctx) => _ctx = ctx;

    public async Task<List<DiscountPresetDto>> GetListAsync(bool includeInactive = false, CancellationToken ct = default)
    {
        var query = _ctx.DiscountPresets.AsNoTracking().AsQueryable();

        if (!includeInactive)
            query = query.Where(d => d.IsActive);

        var items = await query
            .OrderBy(d => d.SortOrder)
            .ThenBy(d => d.Id)
            .ToListAsync(ct);

        return items.Select(Map).ToList();
    }

    public async Task<DiscountPresetDto> CreateAsync(DiscountPresetCreateDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new InvalidOperationException("عنوان تخفیف نمی‌تواند خالی باشد.");

        var type = NormalizeType(dto.Type);
        ValidateValue(type, dto.Value);

        var now = DateTime.UtcNow;
        var entity = new DiscountPreset
        {
            Title = dto.Title.Trim(),
            Type = type,
            Value = dto.Value,
            Color = string.IsNullOrWhiteSpace(dto.Color) ? "#0ea5b7" : dto.Color.Trim(),
            IsActive = dto.IsActive,
            SortOrder = (byte)Math.Clamp(dto.SortOrder, 0, byte.MaxValue),
            CreatedAt = now,
            UpdatedAt = now
        };

        _ctx.DiscountPresets.Add(entity);
        await _ctx.SaveChangesAsync(ct);
        return Map(entity);
    }

    public async Task<DiscountPresetDto> UpdateAsync(int id, DiscountPresetUpdateDto dto, CancellationToken ct = default)
    {
        var entity = await _ctx.DiscountPresets.FirstOrDefaultAsync(d => d.Id == id, ct)
            ?? throw new KeyNotFoundException($"Discount preset {id} not found");

        if (dto.Title != null)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new InvalidOperationException("عنوان تخفیف نمی‌تواند خالی باشد.");
            entity.Title = dto.Title.Trim();
        }

        var nextType = dto.Type != null ? NormalizeType(dto.Type) : entity.Type;
        var nextValue = dto.Value ?? entity.Value;
        ValidateValue(nextType, nextValue);

        entity.Type = nextType;
        entity.Value = nextValue;
        if (!string.IsNullOrWhiteSpace(dto.Color)) entity.Color = dto.Color.Trim();
        if (dto.IsActive.HasValue) entity.IsActive = dto.IsActive.Value;
        if (dto.SortOrder.HasValue) entity.SortOrder = (byte)Math.Clamp(dto.SortOrder.Value, 0, byte.MaxValue);
        entity.UpdatedAt = DateTime.UtcNow;

        await _ctx.SaveChangesAsync(ct);
        return Map(entity);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await _ctx.DiscountPresets.FirstOrDefaultAsync(d => d.Id == id, ct)
            ?? throw new KeyNotFoundException($"Discount preset {id} not found");

        _ctx.DiscountPresets.Remove(entity);
        await _ctx.SaveChangesAsync(ct);
    }

    private static DiscountValueType NormalizeType(string? type)
    {
        var t = type?.Trim().ToLowerInvariant();
        return t == "amount" ? DiscountValueType.Amount : DiscountValueType.Percent;
    }

    private static void ValidateValue(DiscountValueType type, decimal value)
    {
        if (value < 0)
            throw new InvalidOperationException("مقدار تخفیف نمی‌تواند منفی باشد.");

        if (type == DiscountValueType.Percent && value > 100)
            throw new InvalidOperationException("درصد تخفیف باید بین ۰ تا ۱۰۰ باشد.");
    }

    private static DiscountPresetDto Map(DiscountPreset d) => new()
    {
        Id = d.Id,
        Title = d.Title,
        Type = d.Type == DiscountValueType.Amount ? "amount" : "percent",
        Value = d.Value,
        Color = d.Color,
        IsActive = d.IsActive,
        SortOrder = d.SortOrder
    };
}