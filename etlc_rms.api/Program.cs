using etlc_rms.infrastructure;
using etlc_rms.infrastructure.Data;
using etlc_rms.infrastructure.Data.Seed;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseWindowsService();

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddControllers();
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

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
