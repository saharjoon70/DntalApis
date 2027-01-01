using DentalManager.API.Extensions;
using DentalManager.Application.Interfaces;
using DentalManager.Core.Services;
using DentalManager.Domain.Entities;
using DentalManager.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.IO.Compression;

var builder = WebApplication.CreateBuilder(args);

// ========== Compression (Brotli + Gzip برای کاهش ۷۰–۸۵٪ حجم JSON) ==========
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
    options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
        new[] { "application/json", "text/json" });
});
builder.Services.Configure<BrotliCompressionProviderOptions>(o => o.Level = CompressionLevel.Fastest);
builder.Services.Configure<GzipCompressionProviderOptions>(o => o.Level = CompressionLevel.Fastest);

// ========== Database ==========
builder.Services.AddDbContext<DentalContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")));

// ========== Identity ==========
builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 10;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);

    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 4;   // ⭐ حتماً ۴ یا کمتر

    options.User.RequireUniqueEmail = false;
})
.AddEntityFrameworkStores<DentalContext>()
.AddDefaultTokenProviders();

// ========== CORS ==========
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod()
              .SetPreflightMaxAge(TimeSpan.FromHours(24));
    });
});

// ========== Services ==========
builder.Services.AddApplicationServices();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSwaggerWithJwt();
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddMemoryCache();


// ========== Pipeline ==========
var app = builder.Build();

//await DbSeeder.SeedAsync(app.Services);
using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<DentalContext>();
    await ServiceSeedData.SeedAsync(ctx);
    await LabSchemaInitializer.EnsureLabTablesAsync(ctx);
    await InventorySchemaInitializer.EnsureInventoryTablesAsync(ctx);
    await EquipmentSchemaInitializer.EnsureEquipmentTablesAsync(ctx);
}

// گرم‌کردن غیرمسدودکننده EF Core و connection pool در پس‌زمینه تا اولین لاگین و صفحه‌ی بیماران سریع باشد
_ = Task.Run(async () =>
{
    try
    {
        using var warmScope = app.Services.CreateScope();
        var warmCtx = warmScope.ServiceProvider.GetRequiredService<DentalContext>();
        await warmCtx.Users.AsNoTracking().Select(u => u.Id).FirstOrDefaultAsync();
        await warmCtx.PatientFolders.AsNoTracking().Select(p => p.Id).FirstOrDefaultAsync();
        await warmCtx.Appointments.AsNoTracking().Select(a => a.Id).FirstOrDefaultAsync();
        await warmCtx.Services.AsNoTracking().Select(s => s.Id).FirstOrDefaultAsync();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"⚠️ Warmup skipped: {ex.Message}");
    }
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Use(async (context, next) =>
{
    var sw = Stopwatch.StartNew();
    await next();
    Console.WriteLine($"⏱️ [{context.Request.Method}] {context.Request.Path} → {sw.ElapsedMilliseconds}ms");
});
app.UseResponseCompression();
app.UseStaticFiles();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();