namespace DentalManager.Domain.Entities;

/// <summary>گروه تعرفه — عادی، SOS، بانک، VIP</summary>
public class TariffGroup
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;      // "normal", "sos", ...
    public string Name { get; set; } = null!;      // "عادی"
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }

    public virtual ICollection<ServiceTariff> ServiceTariffs { get; set; }
        = new List<ServiceTariff>();
}