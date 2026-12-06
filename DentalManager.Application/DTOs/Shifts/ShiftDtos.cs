namespace DentalManager.Application.DTOs.Shifts;

public class ShiftDefinitionDto
{
    public string Key { get; set; } = "";
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "🕐";
    public string? Start { get; set; } // "08:00"
    public string? End { get; set; }   // "14:00"
}

public class RotatingScheduleDto
{
    public List<string> Shifts { get; set; } = new();
    public string StartDate { get; set; } = "";
    public string Period { get; set; } = "weekly";
}

public class StaffShiftDto
{
    public string Id { get; set; } = "";         // UserId
    public long? DoctorId { get; set; }
    public string FullName { get; set; } = "";
    public string Role { get; set; } = "staff";  // doctor | staff
    public string? Specialty { get; set; }
    public string? Position { get; set; }
    public bool Active { get; set; } = true;
    public List<string> WeeklyShifts { get; set; } = new(); // 7 آیتم: شنبه تا جمعه
    public RotatingScheduleDto? RotatingSchedule { get; set; }
}

public class ShiftBoardDto
{
    public List<ShiftDefinitionDto> ShiftTypes { get; set; } = new();
    public List<StaffShiftDto> Staff { get; set; } = new();
}

public class SaveShiftsRequestDto
{
    public List<ShiftDefinitionDto> ShiftTypes { get; set; } = new();
    public List<StaffShiftUpdateItemDto> Staff { get; set; } = new();
}

public class StaffShiftUpdateItemDto
{
    public string Id { get; set; } = "";
    public List<string> WeeklyShifts { get; set; } = new();
    public RotatingScheduleDto? RotatingSchedule { get; set; }
}

public class DoctorDayShiftDto
{
    public long DoctorId { get; set; }
    public int DayOfWeek { get; set; }          // 0=شنبه ... 6=جمعه
    public string ShiftKey { get; set; } = "off";
    public bool IsOff { get; set; }
    public string? StartTime { get; set; }      // "08:00"
    public string? EndTime { get; set; }        // "14:00"
}