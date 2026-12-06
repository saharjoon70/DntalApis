namespace DentalManager.Domain.Entities;

public class UserShiftRotation
{
    public long Id { get; set; }
    public string UserId { get; set; } = null!;
    public string Period { get; set; } = "weekly"; // weekly | biweekly | monthly
    public string StartDate { get; set; } = "";    // yyyy-MM-dd
    public string ShiftsJson { get; set; } = "[]"; // ["morning","afternoon"]

    public virtual ApplicationUser User { get; set; } = null!;
}