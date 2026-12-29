using DentalManager.Application.DTOs.Backup;
using DentalManager.Application.Interfaces;
using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DentalManager.API.Services;

public class AutoBackupBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly BackupScheduleSignal _signal;
    private readonly ILogger<AutoBackupBackgroundService> _logger;

    public AutoBackupBackgroundService(
        IServiceScopeFactory scopeFactory,
        BackupScheduleSignal signal,
        ILogger<AutoBackupBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _signal = signal;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var signalToken = _signal.Token;
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken, signalToken);

            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<DentalContext>();
                var settings = await db.BackupSettings.AsNoTracking().FirstOrDefaultAsync(x => x.Id == 1, stoppingToken);

                if (settings == null || !settings.Enabled || !TimeSpan.TryParse(settings.Time, out var targetTime))
                {
                    await Task.Delay(Timeout.InfiniteTimeSpan, linked.Token);
                    continue;
                }

                var nextRun = CalculateNextRun(settings, targetTime, DateTime.Now);
                var delay = nextRun - DateTime.Now;

                if (delay > TimeSpan.Zero)
                {
                    _logger.LogInformation("بکاپ خودکار بعدی در تاریخ {NextRun} اجرا می‌شود.", nextRun);
                    await Task.Delay(delay, linked.Token);
                }

                _logger.LogInformation("شروع پشتیبان‌گیری خودکار زمان‌بندی‌شده...");
                var backupService = scope.ServiceProvider.GetRequiredService<IBackupService>();
                await backupService.CreateAsync(new CreateBackupRequestDto { Type = "auto" }, stoppingToken);

                var tracked = await db.BackupSettings.FirstOrDefaultAsync(x => x.Id == 1, stoppingToken);
                if (tracked != null)
                {
                    tracked.LastAutoRunAtUtc = DateTime.UtcNow;
                    await db.SaveChangesAsync(stoppingToken);
                }
            }
            catch (OperationCanceledException) when (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("زمان‌بندی بکاپ خودکار به‌روزرسانی شد.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطا در اجرای سرویس پشتیبان‌گیری خودکار");
                try
                {
                    await Task.Delay(TimeSpan.FromMinutes(5), linked.Token);
                }
                catch (OperationCanceledException) when (!stoppingToken.IsCancellationRequested) { }
            }
        }
    }

    private static DateTime CalculateNextRun(BackupSetting settings, TimeSpan targetTime, DateTime now)
    {
        var candidate = now.Date.Add(targetTime);

        switch (settings.Frequency)
        {
            case "weekly":
                var targetDotNetDay = (DayOfWeek)((settings.DayOfWeek + 6) % 7);
                while (candidate.DayOfWeek != targetDotNetDay || candidate <= now)
                {
                    candidate = candidate.AddDays(1);
                }
                return candidate;

            case "monthly":
                var day = Math.Clamp(settings.DayOfMonth, 1, DateTime.DaysInMonth(now.Year, now.Month));
                candidate = new DateTime(now.Year, now.Month, day).Add(targetTime);
                if (candidate <= now)
                {
                    var nextMonth = now.AddMonths(1);
                    var nextDay = Math.Clamp(settings.DayOfMonth, 1, DateTime.DaysInMonth(nextMonth.Year, nextMonth.Month));
                    candidate = new DateTime(nextMonth.Year, nextMonth.Month, nextDay).Add(targetTime);
                }
                return candidate;

            default: // daily
                if (candidate <= now)
                    candidate = candidate.AddDays(1);
                return candidate;
        }
    }
}