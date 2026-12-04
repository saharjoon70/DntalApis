namespace DentalManager.Domain.Entities;

public class ServiceDoctor
{
    public int Id { get; set; }
    public long DoctorId { get; set; }
    public int ServiceId { get; set; }
    public int? TariffGroupId { get; set; }
    public decimal? CustomPrice { get; set; }
    public bool IsActive { get; set; } = true;

    public virtual Doctor Doctor { get; set; } = null!;
    public virtual Service Service { get; set; } = null!;
    public virtual TariffGroup? TariffGroup { get; set; }
}