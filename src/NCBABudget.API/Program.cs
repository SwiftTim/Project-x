using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;
using Microsoft.OpenApi.Models;
using NCBABudget.API.Configurations;
using NCBABudget.API.Data;
using NCBABudget.API.Middleware;
using NCBABudget.API.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Add DB Context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrEmpty(connStr) || connStr.Contains("placeholder", StringComparison.OrdinalIgnoreCase))
    {
        // Use in-memory / local SQLite if connection string is placeholder for development
        options.UseInMemoryDatabase("NCBABudgetDb");
    }
    else
    {
        options.UseSqlServer(connStr);
    }
});

// 2. Add Azure AD Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));

// 3. Add CORS for React Frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                      ?? new[] { "http://localhost:3000", "http://127.0.0.1:3000" };
        policy.WithOrigins(origins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// 4. Register Domain Services
builder.Services.AddScoped<ICycleService, CycleService>();
builder.Services.AddScoped<IVendorService, VendorService>();
builder.Services.AddScoped<ICostLineService, CostLineService>();
builder.Services.AddScoped<IFinanceService, FinanceService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<IScenarioService, ScenarioService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IAuditService, AuditService>();

// 5. Add Controllers
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// 6. Add Swagger with Bearer Token Auth
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "NCBA Bank - Annual Budget Planning & Optimisation API",
        Version = "v0.2",
        Description = "Core API supporting NCBA Technology & Operations OPEX budget workflows, vendor register, challenge scenarios, and Finance resource validation."
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Seed initial test data in dev
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    if (!db.Departments.Any())
    {
        db.Departments.AddRange(
            new NCBABudget.API.Models.Department { Name = "Commercial Services", Code = "CS", HeadUserId = "user-cs-head" },
            new NCBABudget.API.Models.Department { Name = "Technology Architecture", Code = "TECH-ARCH", HeadUserId = "user-tech-head" },
            new NCBABudget.API.Models.Department { Name = "IT Operations & Infrastructure", Code = "OPS-INFRA", HeadUserId = "user-ops-head" },
            new NCBABudget.API.Models.Department { Name = "Enterprise Portfolio Management (EPM)", Code = "EPM", HeadUserId = "user-epm-head" },
            new NCBABudget.API.Models.Department { Name = "Data Management Office (DMO)", Code = "DMO", HeadUserId = "user-dmo-head" }
        );
        db.TaxTreatments.AddRange(
            new NCBABudget.API.Models.TaxTreatment { Country = "Kenya", TreatmentCode = "VAT-16", Description = "Kenya Standard VAT (16%)", Rate = 16.0m },
            new NCBABudget.API.Models.TaxTreatment { Country = "Kenya", TreatmentCode = "WHT-5", Description = "Kenya Professional Services Withholding (5%)", Rate = 5.0m, IsWithholding = true },
            new NCBABudget.API.Models.TaxTreatment { Country = "Kenya", TreatmentCode = "WHT-20", Description = "Kenya Maintenance / Exported Services Withholding (20%)", Rate = 20.0m, IsWithholding = true },
            new NCBABudget.API.Models.TaxTreatment { Country = "United Kingdom", TreatmentCode = "DTA-UK", Description = "UK Double Taxation Agreement", Rate = 0.0m, IsDta = true }
        );
        db.SaveChanges();
    }
}

// Global Exception Handler
app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "NCBA Budget API v0.2");
    c.RoutePrefix = "swagger";
});

app.UseCors("AllowFrontend");

// In dev environment or offline sandbox, allow bypassing auth if not configured
app.UseAuthentication();
app.UseAuthorization();

// Audit logging middleware for mutations
app.UseMiddleware<AuditMiddleware>();

app.MapControllers();

app.Run();
