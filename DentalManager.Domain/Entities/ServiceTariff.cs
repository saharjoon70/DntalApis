namespace DentalManager.Domain.Entities;

/// <summary>قیمت هر خدمت برای هر گروه تعرفه</summary>
public class ServiceTariff
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public int TariffGroupId { get; set; }
    public decimal Price { get; set; }
    public DateTime EffectiveFrom { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    public virtual Service Service { get; set; } = null!;
    public virtual TariffGroup TariffGroup { get; set; } = null!;
}