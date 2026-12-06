namespace DentalManager.Domain.Entities;

public static class AppointmentStatus
{
    public const short Scheduled = 0; // تأیید شده
    public const short Completed = 1; // مراجعه شده
    public const short Cancelled = 2; // لغو شده
    public const short NoShow = 3;    // عدم مراجعه
    public const short Moved = 4;     // جابجا شده
}