using System.Text.Json;
using DentalManager.Application.DTOs.Shifts;
using DentalManager.Application.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Core.Services;

public class ShiftService : IShiftService
{
    private readonly DentalContext _ctx;

    public ShiftService(DentalContext ctx) => _ctx = ctx;

    private async Task EnsureDefaultDefinitionsAsync(CancellationToken ct)
    {
        if (await _ctx.ShiftDefinitions.AnyAsync(ct)) return;

        var defaults = new List<ShiftDefinition>
        {
            new() { Key = "morning",   Name = "صبح",   Icon = "🌅", StartTime = new(8, 0, 0),  EndTime = new(14, 0, 0), IsSystem = true, SortOrder = 1 },
            new() { Key = "noon",      Name = "ظهر",   Icon = "☀️", StartTime = new(12, 0, 0), EndTime = new(18, 0, 0), IsSystem = true, SortOrder = 2 },
            new() { Key = "afternoon", Name = "عصر",   Icon = "🌇", StartTime = new(14, 0, 0), EndTime = new(20, 0, 0), IsSystem = true, SortOrder = 3 },
            new() { Key = "night",     Name = "شب",    Icon = "🌙", StartTime = new(20, 0, 0), EndTime = new(8, 0, 0),  IsSystem = true, SortOrder = 4 },
            new() { Key = "full",      Name = "تمام",  Icon = "🔆", StartTime = new(8, 0, 0),  EndTime = new(20, 0, 0), IsSystem = true, SortOrder = 5 },
            new() { Key = "off",       Name = "تعطیل", Icon = "❌", StartTime = null,          EndTime = null,          IsSystem = true, SortOrder = 6 },
        };

        _ctx.ShiftDefinitions.AddRange(defaults);
        await _ctx.SaveChangesAsync(ct);
    }

    public async Task<ShiftBoardDto> GetBoardAsync(CancellationToken ct = default)
    {
        await EnsureDefaultDefinitionsAsync(ct);

        var defs = await _ctx.ShiftDefinitions
            .AsNoTracking()
            .OrderBy(d => d.SortOrder)
            .ToListAsync(ct);

        var users = await _ctx.AppUsers
            .AsNoTracking()
            .Include(u => u.Doctor)
            .Include(u => u.Employee)
            .Include(u => u.Shifts)
            .Where(u => (u.IsActive ?? true) && (u.Doctor != null || u.Employee != null))
            .OrderBy(u => u.FirstName)
            .ThenBy(u => u.LastName)
            .ToListAsync(ct);

        var rotations = await _ctx.UserShiftRotations
            .AsNoTracking()
            .ToDictionaryAsync(r => r.UserId, ct);

        var staffList = users.Select(u =>
        {
            var shiftsByDay = u.Shifts
                .GroupBy(s => s.DayOfWeek)
                .ToDictionary(g => g.Key, g => g.First().ShiftType);

            var weekly = Enumerable.Range(0, 7)
                .Select(day => shiftsByDay.TryGetValue(day, out var st) ? st : "off")
                .ToList();
            RotatingScheduleDto? rotDto = null;
            if (rotations.TryGetValue(u.Id, out var rot))
            {
                rotDto = new RotatingScheduleDto
                {
                    Period = rot.Period,
                    StartDate = rot.StartDate,
                    Shifts = JsonSerializer.Deserialize<List<string>>(rot.ShiftsJson) ?? new()
                };
            }

            return new StaffShiftDto
            {
                Id = u.Id,
                DoctorId = u.Doctor?.Id,
                FullName = $"{u.FirstName} {u.LastName}".Trim(),
                Role = u.Doctor != null ? "doctor" : "staff",
                Specialty = u.Doctor?.Specialty,
                Position = u.Employee?.Position,
                Active = u.IsActive ?? true,
                WeeklyShifts = weekly,
                RotatingSchedule = rotDto
            };
        }).ToList();

        return new ShiftBoardDto
        {
            ShiftTypes = defs.Select(d => new ShiftDefinitionDto
            {
                Key = d.Key,
                Name = d.Name,
                Icon = d.Icon,
                Start = d.StartTime?.ToString(@"hh\:mm"),
                End = d.EndTime?.ToString(@"hh\:mm")
            }).ToList(),
            Staff = staffList
        };
    }

    public async Task SaveDefinitionsAsync(List<ShiftDefinitionDto> definitions, CancellationToken ct = default)
    {
        var existing = await _ctx.ShiftDefinitions.ToListAsync(ct);
        var incomingKeys = definitions.Select(d => d.Key).ToHashSet();

        // حذف شیفت‌های پاک‌شده (به جز off)
        var toRemove = existing.Where(e => !incomingKeys.Contains(e.Key) && e.Key != "off").ToList();
        if (toRemove.Count > 0) _ctx.ShiftDefinitions.RemoveRange(toRemove);

        int order = 1;
        foreach (var dto in definitions)
        {
            TimeSpan? start = TimeSpan.TryParse(dto.Start, out var s) ? s : null;
            TimeSpan? end = TimeSpan.TryParse(dto.End, out var e) ? e : null;

            var entity = existing.FirstOrDefault(x => x.Key == dto.Key);
            if (entity == null)
            {
                _ctx.ShiftDefinitions.Add(new ShiftDefinition
                {
                    Key = dto.Key,
                    Name = dto.Name,
                    Icon = dto.Icon,
                    StartTime = dto.Key == "off" ? null : start,
                    EndTime = dto.Key == "off" ? null : end,
                    SortOrder = order++
                });
            }
            else
            {
                entity.Name = dto.Name;
                entity.Icon = dto.Icon;
                entity.StartTime = dto.Key == "off" ? null : start;
                entity.EndTime = dto.Key == "off" ? null : end;
                entity.SortOrder = order++;
            }
        }

        await _ctx.SaveChangesAsync(ct);
    }

    public async Task SaveBoardAsync(SaveShiftsRequestDto dto, CancellationToken ct = default)
    {
        if (dto.ShiftTypes.Count > 0)
            await SaveDefinitionsAsync(dto.ShiftTypes, ct);

        var defMap = await _ctx.ShiftDefinitions.AsNoTracking().ToDictionaryAsync(d => d.Key, ct);
        var userIds = dto.Staff.Select(s => s.Id).ToList();

        var existingShifts = await _ctx.UserShifts
            .Where(s => userIds.Contains(s.UserId))
            .ToListAsync(ct);

        var existingRots = await _ctx.UserShiftRotations
            .Where(r => userIds.Contains(r.UserId))
            .ToListAsync(ct);

        var shiftLookup = existingShifts
            .GroupBy(s => (s.UserId, s.DayOfWeek))
            .ToDictionary(g => g.Key, g => g.First());

        var rotLookup = existingRots
            .GroupBy(r => r.UserId)
            .ToDictionary(g => g.Key, g => g.First());

        foreach (var item in dto.Staff)
        {
            for (int day = 0; day < Math.Min(7, item.WeeklyShifts.Count); day++)
            {
                var key = item.WeeklyShifts[day] ?? "off";
                defMap.TryGetValue(key, out var def);

                if (!shiftLookup.TryGetValue((item.Id, day), out var shift))
                {
                    var newShift = new UserShift
                    {
                        UserId = item.Id,
                        DayOfWeek = day,
                        ShiftType = key,
                        StartTime = def?.StartTime,
                        EndTime = def?.EndTime
                    };
                    _ctx.UserShifts.Add(newShift);
                    shiftLookup[(item.Id, day)] = newShift;
                }
                else
                {
                    shift.ShiftType = key;
                    shift.StartTime = def?.StartTime;
                    shift.EndTime = def?.EndTime;
                }
            }

            rotLookup.TryGetValue(item.Id, out var rot);
            if (item.RotatingSchedule == null || item.RotatingSchedule.Shifts.Count == 0)
            {
                if (rot != null) _ctx.UserShiftRotations.Remove(rot);
            }
            else
            {
                var json = JsonSerializer.Serialize(item.RotatingSchedule.Shifts);
                if (rot == null)
                {
                    _ctx.UserShiftRotations.Add(new UserShiftRotation
                    {
                        UserId = item.Id,
                        Period = item.RotatingSchedule.Period,
                        StartDate = item.RotatingSchedule.StartDate,
                        ShiftsJson = json
                    });
                }
                else
                {
                    rot.Period = item.RotatingSchedule.Period;
                    rot.StartDate = item.RotatingSchedule.StartDate;
                    rot.ShiftsJson = json;
                }
            }
        }

        await _ctx.SaveChangesAsync(ct);
    }

    public async Task<List<DoctorDayShiftDto>> GetDoctorShiftsAsync(long? doctorId = null, CancellationToken ct = default)
    {
        await EnsureDefaultDefinitionsAsync(ct);
        var defMap = await _ctx.ShiftDefinitions.AsNoTracking().ToDictionaryAsync(d => d.Key, ct);

        var query = _ctx.Doctors
            .AsNoTracking()
            .Include(d => d.User)
                .ThenInclude(u => u.Shifts)
            .AsQueryable();

        if (doctorId.HasValue)
            query = query.Where(d => d.Id == doctorId.Value);

        var doctors = await query.ToListAsync(ct);
        var result = new List<DoctorDayShiftDto>();

        foreach (var doc in doctors)
        {
            var shiftsByDay = doc.User.Shifts
                .GroupBy(x => x.DayOfWeek)
                .ToDictionary(g => g.Key, g => g.First());

            for (int day = 0; day < 7; day++)
            {
                shiftsByDay.TryGetValue(day, out var s);
                var key = s?.ShiftType ?? "off";
                defMap.TryGetValue(key, out var def);

                var start = s?.StartTime ?? def?.StartTime;
                var end = s?.EndTime ?? def?.EndTime;

                result.Add(new DoctorDayShiftDto
                {
                    DoctorId = doc.Id,
                    DayOfWeek = day,
                    ShiftKey = key,
                    IsOff = key == "off" || start == null || end == null,
                    StartTime = start?.ToString(@"hh\:mm"),
                    EndTime = end?.ToString(@"hh\:mm")
                });
            }
        }

        return result;
    }
}