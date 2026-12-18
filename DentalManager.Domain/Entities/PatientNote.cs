namespace DentalManager.Domain.Entities;

public class PatientNote
{
    public int Id { get; set; }
    public long PatientFolderId { get; set; }
    public string Author { get; set; } = "کاربر جاری";
    public string Content { get; set; } = "";
    public string Priority { get; set; } = "medium"; // high | medium | low
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public virtual PatientFolder PatientFolder { get; set; } = null!;
}