using Finlab.Models;
using Microsoft.EntityFrameworkCore;
using Finlab.Data;
using Finlab.Services;
using DotNetEnv; 

var builder = WebApplication.CreateBuilder(args);

Env.Load();

// ✅ PostgreSQL UTC fix
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

// ✅ Http Clients & Services
builder.Services.AddHttpClient<DotyposService>();
builder.Services.AddScoped<BankImportService>();
builder.Services.AddControllersWithViews();
builder.Services.AddAuthorization();

// ✅ Email ingestion
var emailEnabled = builder.Configuration.GetSection("EmailIngestion")?.GetValue<bool>("Enabled") ?? false;
if (emailEnabled)
{
    builder.Services.Configure<EmailIngestionSettings>(builder.Configuration.GetSection("EmailIngestion"));
    builder.Services.AddHostedService<EmailInvoiceIngestionWorker>();
}

// ✅ Bank Service
builder.Services.AddSingleton<BankService>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var logger = sp.GetRequiredService<ILogger<BankService>>();

    // Merr connection string nga .env ose appsettings.json
    var connectionString = config.GetConnectionString("DefaultConnection")
        ?? $"Host={Environment.GetEnvironmentVariable("DB_HOST")};Database={Environment.GetEnvironmentVariable("DB_NAME")};Username={Environment.GetEnvironmentVariable("DB_USER")};Password={Environment.GetEnvironmentVariable("DB_PASS")};Port={Environment.GetEnvironmentVariable("DB_PORT")}";

    return new BankService(connectionString, logger);
});

// ✅ Workers
builder.Services.AddHostedService<PaymentToBankWorker>();

// ✅ EF DbContext (nga .env ose appsettings.json)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? $"Host={Environment.GetEnvironmentVariable("DB_HOST")};Database={Environment.GetEnvironmentVariable("DB_NAME")};Username={Environment.GetEnvironmentVariable("DB_USER")};Password={Environment.GetEnvironmentVariable("DB_PASS")};Port={Environment.GetEnvironmentVariable("DB_PORT")}";
    options.UseNpgsql(connectionString);
});

// ✅ Dapper service (nga .env ose appsettings.json)
builder.Services.AddScoped<InvoiceService>(sp =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? $"Host={Environment.GetEnvironmentVariable("DB_HOST")};Database={Environment.GetEnvironmentVariable("DB_NAME")};Username={Environment.GetEnvironmentVariable("DB_USER")};Password={Environment.GetEnvironmentVariable("DB_PASS")};Port={Environment.GetEnvironmentVariable("DB_PORT")}";
    return new InvoiceService(connectionString);
});

var app = builder.Build();

// ✅ Error handling / HTTPS
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

if (app.Configuration["ASPNETCORE_URLS"]?.Contains("https") == true ||
    app.Configuration["Kestrel:Endpoints:Https"] != null)
{
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Finlab}/{action=Index}/{id?}"
);

app.Run();
