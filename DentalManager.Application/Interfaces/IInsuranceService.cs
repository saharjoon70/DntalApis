using DentalManager.Application.DTOs.Insurance;

namespace DentalManager.Application.Interfaces;

public interface IInsuranceService
{
    // Contracts
    Task<List<InsuranceContractDto>> GetAllAsync(bool includeInactive = false, CancellationToken ct = default);
    Task<InsuranceContractDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<InsuranceContractDto> CreateAsync(InsuranceContractCreateDto dto, CancellationToken ct = default);
    Task<InsuranceContractDto> UpdateAsync(int id, InsuranceContractUpdateDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);

    // Coverages
    Task<List<InsuranceCoverageDto>> GetCoveragesAsync(int insuranceContractId, CancellationToken ct = default);
    Task SetCoverageAsync(int insuranceContractId, int serviceId, bool isCovered, CancellationToken ct = default);
    Task SetCoverageBulkAsync(int insuranceContractId, List<int> serviceIds, bool isCovered, CancellationToken ct = default);

    // محاسبه قیمت
    Task<InsurancePriceCalculationDto> CalculatePriceAsync(
        int serviceId,
        int tariffGroupId,
        int? insuranceContractId,
        CancellationToken ct = default);
}