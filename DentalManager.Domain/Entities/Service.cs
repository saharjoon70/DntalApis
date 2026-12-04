namespace DentalManager.Domain.Entities;

/// <summary>خدمت — مثل ترمیمی کامپوزیت، عصب‌کشی تک‌کانال</summary>
public class Service
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;       // "filling-composite"
    public string Name { get; set; } = null!;       // "ترمیمی کامپوزیت"
    public string? Description { get; set; }
    public string? Icon { get; set; }
    public bool NeedsSurface { get; set; }
    public bool NeedsMaterial { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }

    public int CategoryId { get; set; }
    public virtual ServiceCategory Category { get; set; } = null!;

    public virtual ICollection<ServiceTariff> Tariffs { get; set; } = new List<ServiceTariff>();
    public virtual ICollection<InsuranceServiceCoverage> InsuranceCoverages { get; set; }
        = new List<InsuranceServiceCoverage>();

    public virtual ICollection<ServiceDoctor> ServiceDoctors { get; set; } = new List<ServiceDoctor>();
}