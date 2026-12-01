namespace DentalManager.Domain.Entities;



public class PatientFileCounter
{
    public int Id { get; set; } = 1;
    public long LastNumber { get; set; } = 500;   // ⭐ از ۱۰۰۰ شروع می‌شود
}