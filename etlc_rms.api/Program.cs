using System.Text;
using System.Text.Json;
using etlc_rms.api.Authorization;
using etlc_rms.api.BackgroundServices;
using etlc_rms.api.Extensions;
using etlc_rms.api.Middleware;
using etlc_rms.api.Services.Audit;
using etlc_rms.api.Services.Auth;
using etlc_rms.api.Services.Common;
using etlc_rms.api.Services.Crm;
using etlc_rms.api.Services.Disbursement;
using etlc_rms.api.Services.Inventory;
using etlc_rms.api.Services.Pos;
using etlc_rms.api.Services.Purchasing;
using etlc_rms.api.Services.Reports;
using etlc_rms.api.Services.Settings;
using etlc_rms.api.Services.Sync;
using etlc_rms.api.Services.Users;
using etlc_rms.contracts.Common;
using etlc_rms.infrastructure;
using etlc_rms.infrastructure.Data;
using etlc_rms.infrastructure.Data.Seed;
using etlc_rms.infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseWindowsService();

var appMode = builder.Configuration["App:Mode"] ?? "Store";

builder.Services.AddHttpContextAccessor();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddScoped<IDocumentNumberService, DocumentNumberService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<IPurchasingService, PurchasingService>();
builder.Services.AddScoped<ICrmService, CrmService>();
builder.Services.AddScoped<ICrmExtendedService, CrmExtendedService>();
builder.Services.AddScoped<IPosService, PosService>();
builder.Services.AddScoped<IDisbursementService, DisbursementService>();
builder.Services.AddScoped<IReportsService, ReportsService>();
builder.Services.AddScoped<ISettingsService, SettingsService>();
builder.Services.AddScoped<ISyncService, SyncService>();
builder.Services.AddHttpClient("CloudSync", client => { client.Timeout = TimeSpan.FromSeconds(15); });
builder.Services.AddHostedService<SyncSenderService>();

var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };

        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                var payload = JsonSerializer.Serialize(
                    ApiResponse<object>.Fail("Authentication required."),
                    new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                await context.Response.WriteAsync(payload);
            },
            OnForbidden = async context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";
                var payload = JsonSerializer.Serialize(
                    ApiResponse<object>.Fail("You do not have permission to perform this action."),
                    new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                await context.Response.WriteAsync(payload);
            }
        };
    });

builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
builder.Services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
builder.Services.AddAuthorization();

builder.Services.AddControllers(options =>
{
    options.Conventions.Add(new CloudModeControllerConvention(appMode));
});
builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RmsDbContext>();
    if (await db.Database.CanConnectAsync())
    {
        var pending = await db.Database.GetPendingMigrationsAsync();
        if (!pending.Any())
        {
            var seeder = scope.ServiceProvider.GetRequiredService<RmsDbSeeder>();
            await seeder.SeedAsync();
        }
    }
}

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
