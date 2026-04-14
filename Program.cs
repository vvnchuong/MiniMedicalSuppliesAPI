using MiniMedicalSuppliesAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSingleton<MedicalSupplyService>();

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Add middleware
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// endpoint check app is running
app.MapGet("/health", () => Results.Ok(new { Status = "Healthy", App = "Mini Medical Supplies API" }));

// endpoint check environment variables
app.MapGet("/env", (IWebHostEnvironment env) => 
    Results.Ok(new { EnvironmentName = env.EnvironmentName }));

// endpoint show config from appsettings.json
app.MapGet("/config", (IConfiguration config) => 
    Results.Ok(new { 
        HospitalName = config["HospitalSettings:Name"],
        MaxCapacity = config["HospitalSettings:MaxCapacity"] 
    }));

app.Run();
