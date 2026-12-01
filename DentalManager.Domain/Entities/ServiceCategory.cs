namespace DentalManager.Domain.Entities;

/// <summary>گروه خدمت — مثل ترمیمی، عصب‌کشی، جراحی</summary>
public class ServiceCategory
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;      // "restorative", "endo", ...
    public string Name { get; set; } = null!;      // "ترمیمی"
    public string? FaName { get; set; }
    public string? Icon { get; set; }              // "fa-tooth"
    public string? Color { get; set; }             // "#22d3ee"
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
}