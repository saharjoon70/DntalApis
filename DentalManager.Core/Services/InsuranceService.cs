using DentalManager.Application.DTOs.Insurance;
using DentalManager.Application.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Core.Services;

public class InsuranceService : IInsuranceService
{
    private readonly DentalContext _ctx;

    public InsuranceService(DentalContext ctx) => _ctx = ctx;

    // ═══════════════════════════════════════
    // Contracts
    // ═══════════════════════════════════════
    public async Task<List<InsuranceContractDto>> GetAllAsync(bool includeInactive = false, CancellationToken ct = default)
    {
        var query = _ctx.InsuranceContracts.AsNoTracking().AsQueryable();
        if (!includeInactive)
            query = query.Where(i => i.IsActive);

        return await query
            .OrderBy(i => i.SortOrder)
            .Select(i => new InsuranceContractDto
            {
                Id = i.Id,
                Code = i.Code,
                Name = i.Name,
                CoveragePercent = i.CoveragePercent,
                FranchisePercent = i.FranchisePercent,
                MaxCoveragePerService = i.MaxCoveragePerService,
                MaxCoveragePerYear = i.MaxCoveragePerYear,
                IsActive = i.IsActive,
                SortOrder = i.SortOrder,
                CoverageCount = i.Coverages.Count
            })
            .ToListAsync(ct);
    }

    public async Task<InsuranceContractDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var i = await _ctx.InsuranceContracts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        if (i == null) return null;

        return new InsuranceContractDto
        {
            Id = i.Id,
            Code = i.Code,
            Name = i.Name,
            CoveragePercent = i.CoveragePercent,
            FranchisePercent = i.FranchisePercent,
            MaxCoveragePerService = i.MaxCoveragePerService,
            MaxCoveragePerYear = i.MaxCoveragePerYear,
            IsActive = i.IsActive,
            SortOrder = i.SortOrder,
            CoverageCount = await _ctx.InsuranceServiceCoverages
                .CountAsync(x => x.InsuranceContractId == id, ct)
        };
    }

    public async Task<InsuranceContractDto> CreateAsync(InsuranceContractCreateDto dto, CancellationToken ct = default)
    {
        if (await _ctx.InsuranceContracts.AnyAsync(i => i.Code == dto.Code, ct))
            throw new InvalidOperationException($"Insurance with code '{dto.Code}' already exists");

        var entity = new InsuranceContract
        {
            Code = dto.Code,
            Name = dto.Name,
            CoveragePercent = dto.CoveragePercent,
            FranchisePercent = dto.FranchisePercent,
            MaxCoveragePerService = dto.MaxCoveragePerService,
            MaxCoveragePerYear = dto.MaxCoveragePerYear,
            IsActive = dto.IsActive,
            SortOrder = dto.SortOrder
        };
        _ctx.InsuranceContracts.Add(entity);
        await _ctx.SaveChangesAsync(ct);
        return await GetByIdAsync(entity.Id, ct) ?? throw new KeyNotFoundException();
    }

    public async Task<InsuranceContractDto> UpdateAsync(int id, InsuranceContractUpdateDto dto, CancellationToken ct = default)
    {
        var i = await _ctx.InsuranceContracts.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new KeyNotFoundException();

        if (dto.Name != null) i.Name = dto.Name;
        if (dto.CoveragePercent.HasValue) i.CoveragePercent = dto.CoveragePercent.Value;
        if (dto.FranchisePercent.HasValue) i.FranchisePercent = dto.FranchisePercent.Value;
        if (dto.MaxCoveragePerService.HasValue) i.MaxCoveragePerService = dto.MaxCoveragePerService;
        if (dto.MaxCoveragePerYear.HasValue) i.MaxCoveragePerYear = dto.MaxCoveragePerYear;
        if (dto.IsActive.HasValue) i.IsActive = dto.IsActive.Value;
        if (dto.SortOrder.HasValue) i.SortOrder = dto.SortOrder.Value;

        await _ctx.SaveChangesAsync(ct);
        return await GetByIdAsync(id, ct) ?? throw new KeyNotFoundException();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var i = await _ctx.InsuranceContracts.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new KeyNotFoundException();
        _ctx.InsuranceContracts.Remove(i);
        await _ctx.SaveChangesAsync(ct);
    }

    // ═══════════════════════════════════════
    // Coverages
    // ═══════════════════════════════════════
    public async Task<List<InsuranceCoverageDto>> GetCoveragesAsync(int insuranceContractId, CancellationToken ct = default)
    {
        return await _ctx.InsuranceServiceCoverages
            .Include(c => c.Service)
            .AsNoTracking()
            .Where(c => c.InsuranceContractId == insuranceContractId)
            .Select(c => new InsuranceCoverageDto
            {
                Id = c.Id,
                ServiceId = c.ServiceId,
                ServiceName = c.Service.Name,
                ServiceCode = c.Service.Code,
                IsCovered = c.IsCovered,
                CoveragePercentOverride = c.CoveragePercentOverride,
                MaxAmount = c.MaxAmount,
                Notes = c.Notes
            })
            .ToListAsync(ct);
    }

    public async Task SetCoverageAsync(int insuranceContractId, int serviceId, bool isCovered, CancellationToken ct = default)
    {
        var existing = await _ctx.InsuranceServiceCoverages
            .FirstOrDefaultAsync(c => c.InsuranceContractId == insuranceContractId && c.ServiceId == serviceId, ct);

        if (existing != null)
        {
            existing.IsCovered = isCovered;
        }
        else
        {
            _ctx.InsuranceServiceCoverages.Add(new InsuranceServiceCoverage
            {
                InsuranceContractId = insuranceContractId,
                ServiceId = serviceId,
                IsCovered = isCovered
            });
        }
        await _ctx.SaveChangesAsync(ct);
    }

    public async Task SetCoverageBulkAsync(int insuranceContractId, List<int> serviceIds, bool isCovered, CancellationToken ct = default)
    {
        var existing = await _ctx.InsuranceServiceCoverages
            .Where(c => c.InsuranceContractId == insuranceContractId && serviceIds.Contains(c.ServiceId))
            .ToListAsync(ct);

        var existingIds = existing.Select(c => c.ServiceId).ToHashSet();

        foreach (var e in existing) e.IsCovered = isCovered;

        foreach (var id in serviceIds.Where(id => !existingIds.Contains(id)))
        {
            _ctx.InsuranceServiceCoverages.Add(new InsuranceServiceCoverage
            {
                InsuranceContractId = insuranceContractId,
                ServiceId = id,
                IsCovered = isCovered
            });
        }
        await _ctx.SaveChangesAsync(ct);
    }

    // ═══════════════════════════════════════
    // محاسبه قیمت
    // ═══════════════════════════════════════
    public async Task<InsurancePriceCalculationDto> CalculatePriceAsync(
        int serviceId,
        int tariffGroupId,
        int? insuranceContractId,
        CancellationToken ct = default)
    {
        // ۱. خدمت و قیمت پایه در یک کوئری سبک
        var serviceInfo = await _ctx.Services
            .AsNoTracking()
            .Where(s => s.Id == serviceId)
            .Select(s => new
            {
                s.Name,
                BasePrice = s.Tariffs
                    .Where(st => st.TariffGroupId == tariffGroupId)
                    .Select(st => (decimal?)st.Price)
                    .FirstOrDefault()
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new KeyNotFoundException($"Service {serviceId} not found");

        // ۲. تعرفه
        var tariffGroupName = await _ctx.TariffGroups
            .AsNoTracking()
            .Where(t => t.Id == tariffGroupId)
            .Select(t => t.Name)
            .FirstOrDefaultAsync(ct)
            ?? throw new KeyNotFoundException($"Tariff group {tariffGroupId} not found");

        var basePrice = serviceInfo.BasePrice ?? 0;

        // ۳. نتیجه
        var result = new InsurancePriceCalculationDto
        {
            ServiceId = serviceId,
            ServiceName = serviceInfo.Name,
            TariffGroupId = tariffGroupId,
            TariffGroupName = tariffGroupName,
            BasePrice = basePrice,
            InsuranceContractId = insuranceContractId,
            IsCovered = false,
            CoveragePercent = 0,
            FranchisePercent = 100,
            InsuranceShare = 0,
            PatientShare = basePrice
        };

        if (!insuranceContractId.HasValue)
            return result;

        // ۴. بیمه + پوشش خدمت در یک کوئری واحد
        var insuranceInfo = await _ctx.InsuranceContracts
            .AsNoTracking()
            .Where(i => i.Id == insuranceContractId.Value)
            .Select(i => new
            {
                i.Name,
                i.CoveragePercent,
                Coverage = i.Coverages
                    .Where(c => c.ServiceId == serviceId)
                    .Select(c => new
                    {
                        c.IsCovered,
                        c.CoveragePercentOverride,
                        c.MaxAmount
                    })
                    .FirstOrDefault()
            })
            .FirstOrDefaultAsync(ct);

        if (insuranceInfo == null)
            return result;

        result.InsuranceContractName = insuranceInfo.Name;

        var coverage = insuranceInfo.Coverage;
        if (coverage == null || !coverage.IsCovered)
        {
            result.IsCovered = false;
            result.PatientShare = basePrice;
            return result;
        }

        // ۵. درصد پوشش (اگر override دارد، همان)
        var coveragePercent = coverage.CoveragePercentOverride ?? insuranceInfo.CoveragePercent;
        var franchisePercent = 100 - coveragePercent;

        result.IsCovered = true;
        result.CoveragePercent = coveragePercent;
        result.FranchisePercent = franchisePercent;

        // ۸. محاسبه سهم
        var insuranceShare = basePrice * (coveragePercent / 100m);
        var patientShare = basePrice - insuranceShare;

        // ۹. اگر MaxAmount دارد، سقف را اعمال کن
        if (coverage.MaxAmount.HasValue && insuranceShare > coverage.MaxAmount.Value)
        {
            insuranceShare = coverage.MaxAmount.Value;
            patientShare = basePrice - insuranceShare;
        }

        result.InsuranceShare = Math.Round(insuranceShare, 0);
        result.PatientShare = Math.Round(patientShare, 0);

        return result;
    }
}