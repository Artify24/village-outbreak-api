using Microsoft.EntityFrameworkCore;
using VillageOutbreakAPI.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddHttpClient();


// Add DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ✅ Correct CORS setup
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(MyAllowSpecificOrigins, policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:3000"
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

var app = builder.Build();

// ✅ Apply migrations automatically on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
   if (app.Environment.IsDevelopment())
    {
        db.Database.Migrate();
    } // This will create any missing tables like "Patients"
}
app.UseHttpsRedirection();
app.UseCors(MyAllowSpecificOrigins);
app.UseRouting();

app.MapControllers();

app.MapGet("/", () => "✅ API is running successfully!");

app.MapGet("/dbcheck", async (AppDbContext db) =>
{
    try
    {
        var canConnect = await db.Database.CanConnectAsync();
        return canConnect
            ? Results.Ok("✅ Database connection successful!")
            : Results.Problem("❌ Database connection failed.");
    }
    catch (Exception ex)
    {
        return Results.Problem($"❌ Error: {ex.Message}");
    }
});

app.Run();
