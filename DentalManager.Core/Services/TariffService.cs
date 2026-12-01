using DentalManager.Application.DTOs.Tariffs;
using DentalManager.Application.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Core.Services;

public class TariffService : ITariffService
{
    private readonly DentalContext _ctx;

    public TariffService(DentalContext ctx) => _ctx = ctx;

    public async Task<List<TariffGroupDto>> GetAllAsync(bool includeInactive = false, CancellationToken ct = default)
    {
        var query = _ctx.TariffGroups.AsNoTracking().AsQueryable();
        if (!includeInactive)
            query = query.Where(t => t.IsActive);

        return await query
            .OrderBy(t => t.SortOrder)
            .Select(t => new TariffGroupDto
            {
                Id = t.Id,
                Code = t.Code,
                Name = t.Name,
                IsDefault = t.IsDefault,
                IsActive = t.IsActive,
                SortOrder = t.SortOrder,
                ServiceCount = t.ServiceTariffs.Count()
            })
            .ToListAsync(ct);
    }

    public async Task<TariffGroupDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var t = await _ctx.TariffGroups
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        if (t == null) return null;

        return new TariffGroupDto
        {
            Id = t.Id,
            Code = t.Code,
            Name = t.Name,
            IsDefault = t.IsDefault,
            IsActive = t.IsActive,
            SortOrder = t.SortOrder,
            ServiceCount = await _ctx.ServiceTariffs.CountAsync(x => x.TariffGroupId == id, ct)
        };
    }

    public async Task<TariffGroupDto> CreateAsync(TariffGroupCreateDto dto, CancellationToken ct = default)
    {
        if (await _ctx.TariffGroups.AnyAsync(t => t.Code == dto.Code, ct))
            throw new InvalidOperationException($"Tariff group with code '{dto.Code}' already exists");

        var entity = new TariffGroup
        {
            Code = dto.Code,
            Name = dto.Name,
            IsDefault = dto.IsDefault,
            IsActive = true,
            SortOrder = dto.SortOrder
        };

        // اگر IsDefault است، بقیه را غیرپیش‌فرض کن
        if (dto.IsDefault)
        {
            var existing = await _ctx.TariffGroups.Where(t => t.IsDefault).ToListAsync(ct);
            foreach (var e in existing) e.IsDefault = false;
        }

        _ctx.TariffGroups.Add(entity);
        await _ctx.SaveChangesAsync(ct);

        return new TariffGroupDto
        {
            Id = entity.Id,
            Code = entity.Code,
            Name = entity.Name,
            IsDefault = entity.IsDefault,
            IsActive = entity.IsActive,
            SortOrder = entity.SortOrder,
            ServiceCount = 0
        };
    }

    public async Task<TariffGroupDto> UpdateAsync(int id, TariffGroupUpdateDto dto, CancellationToken ct = default)
    {
        var t = await _ctx.TariffGroups.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new KeyNotFoundException($"Tariff group {id} not found");

        if (dto.Name != null) t.Name = dto.Name;
        if (dto.IsActive.HasValue) t.IsActive = dto.IsActive.Value;
        if (dto.SortOrder.HasValue) t.SortOrder = dto.SortOrder.Value;

        if (dto.IsDefault.HasValue && dto.IsDefault.Value)
        {
            var existing = await _ctx.TariffGroups.Where(x => x.IsDefault && x.Id != id).ToListAsync(ct);
            foreach (var e in existing) e.IsDefault = false;
            t.IsDefault = true;
        }

        await _ctx.SaveChangesAsync(ct);
        return await GetByIdAsync(id, ct) ?? throw new KeyNotFoundException();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var t = await _ctx.TariffGroups.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new KeyNotFoundException();

        // چک: آیا قیمتی با این گروه وجود دارد؟
        if (await _ctx.ServiceTariffs.AnyAsync(st => st.TariffGroupId == id, ct))
            throw new InvalidOperationException("این گروه تعرفه دارای قیمت خدمات است و قابل حذف نیست. ابتدا قیمت‌ها را حذف کنید.");

        _ctx.TariffGroups.Remove(t);
        await _ctx.SaveChangesAsync(ct);
    }
}