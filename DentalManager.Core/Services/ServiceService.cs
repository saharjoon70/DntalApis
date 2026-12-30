using DentalManager.Application.DTOs.Services;
using DentalManager.Application.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Core.Services;

public class ServiceService : IServiceService
{
    private readonly DentalContext _ctx;

    public ServiceService(DentalContext ctx) => _ctx = ctx;

    public async Task<ServiceListResult> GetListAsync(ServiceQueryDto q, CancellationToken ct = default)
    {
        var query = _ctx.Services
            .Include(s => s.Category)
            .Include(s => s.Tariffs).ThenInclude(t => t.TariffGroup)
            .Include(s => s.ServiceDoctors).ThenInclude(ds => ds.Doctor).ThenInclude(d => d.User)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim();
            query = query.Where(x =>
                x.Code.Contains(s) ||
                x.Name.Contains(s) ||
                (x.Description != null && x.Description.Contains(s)));
        }

        if (q.CategoryId.HasValue)
            query = query.Where(x => x.CategoryId == q.CategoryId.Value);

        if (q.DoctorId.HasValue)
            query = query.Where(x =>
                !x.ServiceDoctors.Any() ||
                x.ServiceDoctors.Any(ds => ds.DoctorId == q.DoctorId.Value && ds.IsActive));

        if (q.IsActive.HasValue)
            query = query.Where(x => x.IsActive == q.IsActive.Value);

        var total = await query.CountAsync(ct);

        var serviceCounts = await _ctx.Services
            .AsNoTracking()
            .GroupBy(_ => 1)
            .Select(g => new
            {
                TotalServices = g.Count(),
                ActiveServices = g.Count(s => s.IsActive)
            })
            .FirstOrDefaultAsync(ct);

        var totalServices = serviceCounts?.TotalServices ?? 0;
        var activeServices = serviceCounts?.ActiveServices ?? 0;
        var totalCategories = await _ctx.ServiceCategories.AsNoTracking().CountAsync(ct);

        var items = await query
            .AsSplitQuery()
            .OrderBy(x => x.Category.SortOrder)
            .ThenBy(x => x.SortOrder)
            .ThenBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .ToListAsync(ct);

        return new ServiceListResult
        {
            Items = items.Select(Map).ToList(),
            Total = total,
            Page = q.Page,
            PageSize = q.PageSize,
            TotalServices = totalServices,
            ActiveServices = activeServices,
            TotalCategories = totalCategories
        };
    }

    public async Task<ServiceDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var s = await _ctx.Services
            .Include(x => x.Category)
            .Include(x => x.Tariffs).ThenInclude(t => t.TariffGroup)
            .Include(x => x.ServiceDoctors).ThenInclude(ds => ds.Doctor).ThenInclude(d => d.User)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        return s == null ? null : Map(s);
    }

    public async Task<ServiceDto> CreateAsync(ServiceCreateDto dto, CancellationToken ct = default)
    {
        if (await _ctx.Services.AnyAsync(s => s.Code == dto.Code, ct))
            throw new InvalidOperationException($"Service with code '{dto.Code}' already exists");

        if (!await _ctx.ServiceCategories.AnyAsync(c => c.Id == dto.CategoryId, ct))
            throw new InvalidOperationException($"Category {dto.CategoryId} not found");

        var entity = new Domain.Entities.Service
        {
            Code = dto.Code,
            Name = dto.Name,
            Description = dto.Description,
            Icon = dto.Icon,
            NeedsSurface = dto.NeedsSurface,
            NeedsMaterial = dto.NeedsMaterial,
            IsActive = dto.IsActive,
            SortOrder = dto.SortOrder,
            CategoryId = dto.CategoryId
        };
        _ctx.Services.Add(entity);
        await _ctx.SaveChangesAsync(ct);

        foreach (var t in dto.Tariffs)
        {
            _ctx.ServiceTariffs.Add(new ServiceTariff
            {
                ServiceId = entity.Id,
                TariffGroupId = t.TariffGroupId,
                Price = t.Price,
                EffectiveFrom = DateTime.UtcNow,
                IsActive = true
            });
        }

        SaveServiceDoctors(entity.Id, dto.Doctors);

        await _ctx.SaveChangesAsync(ct);
        return await GetByIdAsync(entity.Id, ct) ?? Map(entity);
    }

    public async Task<ServiceDto> UpdateAsync(int id, ServiceUpdateDto dto, CancellationToken ct = default)
    {
        var s = await _ctx.Services
            .Include(x => x.Category)
            .Include(x => x.Tariffs).ThenInclude(t => t.TariffGroup)
            .Include(x => x.ServiceDoctors)
            .FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new KeyNotFoundException($"Service {id} not found");

        if (dto.Name != null) s.Name = dto.Name;
        if (dto.Description != null) s.Description = dto.Description;
        if (dto.Icon != null) s.Icon = dto.Icon;
        if (dto.NeedsSurface.HasValue) s.NeedsSurface = dto.NeedsSurface.Value;
        if (dto.NeedsMaterial.HasValue) s.NeedsMaterial = dto.NeedsMaterial.Value;
        if (dto.IsActive.HasValue) s.IsActive = dto.IsActive.Value;
        if (dto.SortOrder.HasValue) s.SortOrder = dto.SortOrder.Value;
        if (dto.CategoryId.HasValue) s.CategoryId = dto.CategoryId.Value;

        if (dto.Doctors != null)
        {
            _ctx.ServiceDoctors.RemoveRange(s.ServiceDoctors);
            SaveServiceDoctors(s.Id, dto.Doctors);
        }

        await _ctx.SaveChangesAsync(ct);
        return await GetByIdAsync(s.Id, ct) ?? Map(s);
    }

    private void SaveServiceDoctors(int serviceId, List<DoctorServiceItemDto> doctors)
    {
        foreach (var doc in doctors)
        {
            if (doc.Tariffs != null && doc.Tariffs.Count > 0)
            {
                foreach (var t in doc.Tariffs)
                {
                    _ctx.ServiceDoctors.Add(new ServiceDoctor
                    {
                        DoctorId = doc.DoctorId,
                        ServiceId = serviceId,
                        TariffGroupId = t.TariffGroupId,
                        CustomPrice = t.Price,
                        IsActive = true
                    });
                }
            }
            else
            {
                _ctx.ServiceDoctors.Add(new ServiceDoctor
                {
                    DoctorId = doc.DoctorId,
                    ServiceId = serviceId,
                    TariffGroupId = null,
                    CustomPrice = null,
                    IsActive = true
                });
            }
        }
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var s = await _ctx.Services.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new KeyNotFoundException();
        _ctx.Services.Remove(s);
        await _ctx.SaveChangesAsync(ct);
    }

    public async Task<List<ServiceCategoryDto>> GetCategoriesAsync(CancellationToken ct = default)
    {
        return await _ctx.ServiceCategories
            .AsNoTracking()
            .OrderBy(c => c.SortOrder)
            .Select(c => new ServiceCategoryDto
            {
                Id = c.Id,
                Code = c.Code,
                Name = c.Name,
                FaName = c.FaName,
                Icon = c.Icon,
                Color = c.Color,
                SortOrder = c.SortOrder,
                IsActive = c.IsActive,
                ServiceCount = c.Services.Count(s => s.IsActive)
            })
            .ToListAsync(ct);
    }

    public async Task<ServiceDto> UpdatePricesAsync(int id, ServicePriceUpdateDto dto, CancellationToken ct = default)
    {
        var s = await _ctx.Services
            .Include(x => x.Category)
            .Include(x => x.Tariffs).ThenInclude(t => t.TariffGroup)
            .FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new KeyNotFoundException($"Service {id} not found");

        foreach (var t in dto.Tariffs)
        {
            var existing = s.Tariffs.FirstOrDefault(x => x.TariffGroupId == t.TariffGroupId);
            if (existing != null)
                existing.Price = t.Price;
            else
                s.Tariffs.Add(new ServiceTariff
                {
                    ServiceId = s.Id,
                    TariffGroupId = t.TariffGroupId,
                    Price = t.Price,
                    EffectiveFrom = DateTime.UtcNow,
                    IsActive = true
                });
        }

        await _ctx.SaveChangesAsync(ct);
        return await GetByIdAsync(s.Id, ct) ?? Map(s);
    }

    public async Task<int> BulkPriceUpdateAsync(BulkPriceUpdateDto dto, CancellationToken ct = default)
    {
        if (dto.ServiceIds.Count == 0)
            return 0;

        var tariffs = await _ctx.ServiceTariffs
            .Where(t => dto.ServiceIds.Contains(t.ServiceId))
            .Where(t => dto.TargetTariffGroupId == null || t.TariffGroupId == dto.TargetTariffGroupId)
            .ToListAsync(ct);

        var dir = dto.Direction == "increase" ? 1 : -1;
        var type = dto.Type;
        var value = dto.Value;

        foreach (var t in tariffs)
        {
            if (type == "fixed")
                t.Price = Math.Max(0, t.Price + dir * value);
            else
                t.Price = Math.Max(0, Math.Round(t.Price * (1 + (dir * value) / 100m), 0));
        }

        await _ctx.SaveChangesAsync(ct);
        return tariffs.Count;
    }

    private static ServiceDto Map(Domain.Entities.Service s)
    {
        var doctorsGrouped = s.ServiceDoctors
            .Where(ds => ds.IsActive)
            .GroupBy(ds => ds.DoctorId)
            .Select(g =>
            {
                var first = g.First();
                var fullName = first.Doctor?.User != null
                    ? $"{first.Doctor.User.FirstName} {first.Doctor.User.LastName}".Trim()
                    : $"پزشک #{first.DoctorId}";

                return new DoctorServiceItemDto
                {
                    DoctorId = g.Key,
                    DoctorName = string.IsNullOrWhiteSpace(fullName) ? $"پزشک #{g.Key}" : fullName,
                    Tariffs = g
                        .Where(x => x.TariffGroupId.HasValue)
                        .Select(x => new ServiceTariffCreateDto
                        {
                            TariffGroupId = x.TariffGroupId!.Value,
                            Price = x.CustomPrice ?? 0
                        })
                        .ToList()
                };
            })
            .ToList();

        return new ServiceDto
        {
            Id = s.Id,
            Code = s.Code,
            Name = s.Name,
            Description = s.Description,
            Icon = s.Icon,
            NeedsSurface = s.NeedsSurface,
            NeedsMaterial = s.NeedsMaterial,
            IsActive = s.IsActive,
            SortOrder = s.SortOrder,
            CategoryId = s.CategoryId,
            CategoryName = s.Category?.Name ?? "",
            Tariffs = s.Tariffs
                .OrderBy(t => t.TariffGroup?.SortOrder ?? 0)
                .Select(t => new ServiceTariffDto
                {
                    TariffGroupId = t.TariffGroupId,
                    TariffGroupName = t.TariffGroup?.Name ?? "",
                    TariffGroupCode = t.TariffGroup?.Code ?? "",
                    Price = t.Price
                })
                .ToList(),
            Doctors = doctorsGrouped
        };
    }
}