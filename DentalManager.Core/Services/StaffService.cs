using System.Security.Claims;
using DentalManager.Application.DTOs.Staff;
using DentalManager.Application.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Core.Services;

public class StaffService : IStaffService
{
    private readonly DentalContext _ctx;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ISmsService _sms;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public StaffService(
        DentalContext ctx,
        UserManager<ApplicationUser> userManager,
        ISmsService sms,
        IHttpContextAccessor httpContextAccessor)
    {
        _ctx = ctx;
        _userManager = userManager;
        _sms = sms;
        _httpContextAccessor = httpContextAccessor;
    }

    // ==================== GetList ====================
    public async Task<StaffListResult> GetListAsync(StaffQueryDto q, CancellationToken ct = default)
    {
        var query = _ctx.AppUsers
            .Include(u => u.Doctor)
            .Include(u => u.Employee)
            .Include(u => u.Contracts)
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .AsNoTracking()
            .AsQueryable();

        var currentOfficeId = GetCurrentOfficeId();
        if (currentOfficeId.HasValue)
            query = query.Where(u => u.OfficeId == currentOfficeId.Value);

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim();
            query = query.Where(u =>
                (u.FirstName != null && u.FirstName.Contains(s)) ||
                (u.LastName != null && u.LastName.Contains(s)) ||
                (u.UserName != null && u.UserName.Contains(s)) ||
                (u.Doctor != null && u.Doctor.MedicalCode != null && u.Doctor.MedicalCode.Contains(s)) ||
                (u.Doctor != null && u.Doctor.Specialty != null && u.Doctor.Specialty.Contains(s)) ||
                (u.Employee != null && u.Employee.Position != null && u.Employee.Position.Contains(s)) ||
                (u.PhoneNumber != null && u.PhoneNumber.Contains(s)));
        }

        if (q.Role == "doctor") query = query.Where(u => u.Doctor != null);
        else if (q.Role == "staff") query = query.Where(u => u.Employee != null);

        if (q.ActiveFilter == "active") query = query.Where(u => u.IsActive == true);
        else if (q.ActiveFilter == "inactive") query = query.Where(u => u.IsActive != true);

        if (q.ContractFilter == "has-contract")
            query = query.Where(u => u.Contracts.Any(c => c.Status != "terminated"));
        else if (q.ContractFilter == "no-contract")
            query = query.Where(u => !u.Contracts.Any(c => c.Status != "terminated"));

        // تجمیع ۳ کوئری آماری در یک کوئری واحد SQL
        var counts = await query
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Total = g.Count(),
                DoctorsCount = g.Count(u => u.Doctor != null && u.IsActive == true),
                StaffCount = g.Count(u => u.Employee != null && u.IsActive == true)
            })
            .FirstOrDefaultAsync(ct);

        var total = counts?.Total ?? 0;
        var doctorsCount = counts?.DoctorsCount ?? 0;
        var staffCount = counts?.StaffCount ?? 0;

        var todayStart = DateTime.UtcNow.Date;
        var tomorrowStart = todayStart.AddDays(1);
        var today = DateOnly.FromDateTime(todayStart);

        var absentToday = await _ctx.UserAbsences
            .AsNoTracking()
            .CountAsync(a => a.Date >= todayStart && a.Date < tomorrowStart && a.User.IsActive == true, ct);
        var presentToday = Math.Max(0, doctorsCount - absentToday);
        var activeContracts = await _ctx.Contracts
            .AsNoTracking()
            .CountAsync(c => c.Status != "terminated" && (c.EndDate == null || c.EndDate >= today), ct);

        var users = await query
            .AsSplitQuery()
            .OrderBy(u => u.LastName).ThenBy(u => u.FirstName).ThenBy(u => u.Id)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .ToListAsync(ct);

        return new StaffListResult
        {
            Items = users.Select(Map).ToList(),
            Total = total,
            Page = q.Page,
            PageSize = q.PageSize,
            DoctorsCount = doctorsCount,
            StaffCount = staffCount,
            PresentToday = presentToday,
            AbsentToday = absentToday,
            ActiveContracts = activeContracts
        };
    }

    // ==================== GetById ====================
    public async Task<StaffDto?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        var user = await _ctx.AppUsers
            .Include(u => u.Doctor)
            .Include(u => u.Employee)
            .Include(u => u.Contracts)
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id, ct);

        return user == null ? null : Map(user);
    }

    // ==================== CreateDoctor ====================
    public async Task<StaffDto> CreateDoctorAsync(StaffCreateDoctorDto dto, CancellationToken ct = default)
    {
        var (user, password) = await CreateUserBaseAsync(
            dto.FirstName, dto.LastName, dto.Phone, dto.NationalCode,
            dto.BirthDate, dto.Gender, dto.Email, dto.Address,
            dto.Password, roleKey: "doctor", ct);

        var doctor = new Doctor
        {
            UserId = user.Id,
            MedicalCode = dto.MedicalCode,
            Specialty = dto.Specialty
        };
        _ctx.Doctors.Add(doctor);
        await _ctx.SaveChangesAsync(ct);

        await _userManager.AddToRoleAsync(user, "Doctor");
        user.Doctor = doctor;

        var staffDto = Map(user);
        staffDto.GeneratedUsername = user.UserName;
        staffDto.GeneratedPassword = password;
        await SendCredentialsSmsAsync(user, staffDto, ct);
        return staffDto;
    }

    // ==================== CreateEmployee ====================
    public async Task<StaffDto> CreateEmployeeAsync(StaffCreateEmployeeDto dto, CancellationToken ct = default)
    {
        var (user, password) = await CreateUserBaseAsync(
            dto.FirstName, dto.LastName, dto.Phone, dto.NationalCode,
            dto.BirthDate, dto.Gender, dto.Email, dto.Address,
            dto.Password, roleKey: "employee", ct);

        var emp = new Employee { UserId = user.Id, Position = dto.Position };
        _ctx.Employees.Add(emp);
        await _ctx.SaveChangesAsync(ct);

        var role = ResolveRoleForPosition(dto.Position);
        await _userManager.AddToRoleAsync(user, role);
        user.Employee = emp;

        var staffDto = Map(user);
        staffDto.GeneratedUsername = user.UserName;
        staffDto.GeneratedPassword = password;
        await SendCredentialsSmsAsync(user, staffDto, ct);
        return staffDto;
    }

    // ==================== Update ====================
    public async Task<StaffDto> UpdateAsync(string id, StaffUpdateDto dto, CancellationToken ct = default)
    {
        var user = await _ctx.AppUsers
            .Include(u => u.Doctor).Include(u => u.Employee).Include(u => u.Contracts)
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == id, ct)
            ?? throw new KeyNotFoundException($"User {id} not found");

        if (dto.FirstName != null) user.FirstName = dto.FirstName;
        if (dto.LastName != null) user.LastName = dto.LastName;
        if (dto.NationalCode != null) user.CodeMelli = dto.NationalCode;
        if (dto.BirthDate != null) user.BirthDate = dto.BirthDate;
        if (dto.Gender != null) user.Gender = dto.Gender.Value;
        if (dto.Phone != null) user.PhoneNumber = dto.Phone;
        if (dto.Email != null) user.Email = dto.Email;
        if (dto.Address != null) user.Address = dto.Address;

        if (user.Doctor != null && (dto.MedicalCode != null || dto.Specialty != null))
        {
            if (dto.MedicalCode != null) user.Doctor.MedicalCode = dto.MedicalCode;
            if (dto.Specialty != null) user.Doctor.Specialty = dto.Specialty;
        }
        if (user.Employee != null && dto.Position != null)
            user.Employee.Position = dto.Position;

        await _ctx.SaveChangesAsync(ct);
        return Map(user);
    }

    // ==================== ToggleActive ====================
    public async Task<bool> ToggleActiveAsync(string id, CancellationToken ct = default)
    {
        var user = await _ctx.AppUsers.FirstOrDefaultAsync(u => u.Id == id, ct)
            ?? throw new KeyNotFoundException();
        user.IsActive = !(user.IsActive ?? true);
        await _ctx.SaveChangesAsync(ct);
        return user.IsActive.Value;
    }

    // ==================== Delete ====================
    public async Task DeleteAsync(string id, CancellationToken ct = default)
    {
        var user = await _ctx.AppUsers
            .Include(u => u.Contracts)
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == id, ct)
            ?? throw new KeyNotFoundException($"User {id} not found");

        // ۱) اگر قرارداد دارد (هر قراردادی، هر وضعیتی) → حذف نشود
        if (user.Contracts.Any())
            throw new InvalidOperationException(
                "این کاربر دارای قرارداد است و قابل حذف نیست. ابتدا قراردادها را حذف کنید یا کاربر را غیرفعال کنید.");

        // ۲) اگر نقش ادمین یا سوپرادمین دارد → حذف نشود
        var roleNames = user.UserRoles
            .Select(ur => ur.Role?.NormalizedName)
            .Where(n => n != null)
            .Select(n => n!.ToUpperInvariant())
            .ToList();

        if (roleNames.Contains("ADMIN") || roleNames.Contains("SUPERADMIN"))
            throw new InvalidOperationException(
                "کاربر ادمین قابل حذف نیست. ابتدا نقش ادمین را از او بگیرید یا او را غیرفعال کنید.");

        await _userManager.DeleteAsync(user);
    }

    public async Task<int> BulkDeleteAsync(IEnumerable<string> ids, CancellationToken ct = default)
    {
        var count = 0;
        foreach (var id in ids)
        {
            try { await DeleteAsync(id, ct); count++; }
            catch { /* ignore individual */ }
        }
        return count;
    }

    // ==================== ResendCredentials ====================
    public async Task<StaffDto> ResendCredentialsAsync(string id, CancellationToken ct = default)
    {
        var user = await _ctx.AppUsers
            .Include(u => u.Doctor)
            .Include(u => u.Employee)
            .Include(u => u.Contracts)
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == id, ct)
            ?? throw new KeyNotFoundException($"User {id} not found");

        if (string.IsNullOrWhiteSpace(user.PhoneNumber))
            throw new InvalidOperationException("شماره موبایل کاربر ثبت نشده است");

        // پسورد بر اساس حرف نقش + ۴ رقم آخر موبایل
        var roleKey = user.Doctor != null ? "doctor" : "employee";
        var prefix = roleKey == "doctor" ? "d" : "e";
        var digits = new string(user.PhoneNumber.Where(char.IsDigit).ToArray());
        var last4 = digits.Length >= 4 ? digits.Substring(digits.Length - 4) : "0000";
        var password = $"{prefix}{last4}";

        var dto = Map(user);
        dto.GeneratedUsername = user.UserName;
        dto.GeneratedPassword = password;
        await SendCredentialsSmsAsync(user, dto, ct);
        return dto;
    }

    // ==================== Helpers ====================

    private int? GetCurrentOfficeId()
    {
        var claimValue = _httpContextAccessor.HttpContext?.User?.FindFirstValue("officeId");
        return int.TryParse(claimValue, out var officeId) ? officeId : null;
    }

    private async Task<(ApplicationUser User, string Password)> CreateUserBaseAsync(
        string firstName, string lastName, string phone, string? nationalCode,
        DateTime? birthDate, bool gender, string? email, string? address,
        string? passwordFromDto, string roleKey, CancellationToken ct)
    {
        var currentOfficeId = GetCurrentOfficeId();
        if (!currentOfficeId.HasValue)
            throw new InvalidOperationException("مطب یا کلینیک کاربر جاری مشخص نیست.");

        var (userName, generatedPassword) = await GenerateUsernameAndPasswordAsync(phone, roleKey, ct);

        var effectivePassword = !string.IsNullOrWhiteSpace(passwordFromDto)
            ? passwordFromDto
            : generatedPassword;

        var user = new ApplicationUser
        {
            UserName = userName,
            Email = email,
            PhoneNumber = phone,
            FirstName = firstName,
            LastName = lastName,
            CodeMelli = nationalCode,
            BirthDate = birthDate,
            Gender = gender,
            Address = address,
            OfficeId = currentOfficeId.Value, // ارث‌بری خودکار از مدیر لاگین‌شده
            IsActive = true,
            RegisterDate = DateTime.UtcNow,
            EmailConfirmed = true,
            PhoneNumberConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, effectivePassword);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Any()
                ? string.Join(" | ", result.Errors.Select(e => $"{e.Code}: {e.Description}"))
                : "No errors reported (database constraint?)";

            throw new InvalidOperationException($"Create user failed for '{userName}': {errors}");
        }

        return (user, effectivePassword);
    }

    /// <summary>
    /// Username: prefix + شماره ترتیبی (مثلاً doc1, emp2)
    /// Password: prefix + ۴ رقم آخر موبایل (مثلاً d6789)
    /// </summary>
    private async Task<(string Username, string Password)> GenerateUsernameAndPasswordAsync(
        string phone, string roleKey, CancellationToken ct)
    {
        var (usernamePrefix, passwordPrefix) = roleKey switch
        {
            "doctor" => ("doc", "d"),
            "admin" => ("admin", "a"),
            _ => ("emp", "e")
        };

        var existing = await _ctx.AppUsers
            .Where(u => u.UserName != null && u.UserName.StartsWith(usernamePrefix))
            .Select(u => u.UserName!)
            .ToListAsync(ct);

        int max = 0;
        foreach (var name in existing)
        {
            var suffix = name.Substring(usernamePrefix.Length);
            if (int.TryParse(suffix, out var n) && n > max)
                max = n;
        }

        var username = $"{usernamePrefix}{max + 1}";

        var digits = new string(phone.Where(char.IsDigit).ToArray());
        if (digits.Length < 4)
            throw new InvalidOperationException("شماره موبایل حداقل باید ۴ رقم داشته باشد");

        var last4 = digits.Substring(digits.Length - 4);
        var password = $"{passwordPrefix}{last4}";

        return (username, password);
    }

    private async Task SendCredentialsSmsAsync(ApplicationUser user, StaffDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(user.PhoneNumber))
        {
            dto.SmsSent = false;
            dto.SmsError = "شماره موبایل ثبت نشده";
            return;
        }

        var fullName = $"{user.FirstName} {user.LastName}".Trim();
        var message =
            $"{fullName} عزیز، به سامانه دنتال خوش آمدید.\n" +
            $"نام کاربری: {dto.GeneratedUsername}\n" +
            $"رمز عبور: {dto.GeneratedPassword}\n" +
            $"لطفاً پس از ورود، رمز را تغییر دهید.";

        try
        {
            var sent = await _sms.SendAsync(user.PhoneNumber, message, ct);
            dto.SmsSent = sent;
            dto.SmsError = sent ? null : "ارسال پیامک ناموفق بود";
        }
        catch (Exception ex)
        {
            dto.SmsSent = false;
            dto.SmsError = ex.Message;
        }
    }

    private static string ResolveRoleForPosition(string position) => position switch
    {
        "منشی" or "پذیرش" => "Secretary",
        "دستیار" => "Asistant",
        "حسابداری" => "FinancialOfficer",
        _ => "Secretary"
    };

    private static StaffDto Map(ApplicationUser u)
    {
        var activeContracts = u.Contracts.Where(c => c.Status != "terminated").ToList();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var status = "none";
        if (activeContracts.Any())
        {
            status = activeContracts.Any(c => c.EndDate == null || c.EndDate >= today)
                ? "active" : "expired";
        }

        int? age = null;
        if (u.BirthDate.HasValue)
        {
            var todayDt = DateTime.UtcNow.Date;
            age = todayDt.Year - u.BirthDate.Value.Year;
            if (u.BirthDate.Value.Date > todayDt.AddYears(-age.Value)) age--;
        }

        var primaryRole = u.UserRoles.FirstOrDefault()?.Role;

        return new StaffDto
        {
            Id = u.Id,
            FullName = $"{u.FirstName} {u.LastName}".Trim(),
            Role = u.Doctor != null ? "doctor" : "staff",
            RoleName = primaryRole?.Name,
            RoleFaName = primaryRole?.FaName,
            MedicalCode = u.Doctor?.MedicalCode,
            Specialty = u.Doctor?.Specialty,
            Position = u.Employee?.Position,
            NationalCode = u.CodeMelli,
            BirthDate = u.BirthDate,
            Age = age,
            Gender = u.Gender ? "male" : "female",
            Phone = u.PhoneNumber,
            Email = u.Email,
            Address = u.Address,
            Photo = u.Photo,
            Active = u.IsActive ?? true,
            ContractStatus = status,
            ContractCount = u.Contracts.Count,
            CreatedAt = u.RegisterDate
        };
    }
}