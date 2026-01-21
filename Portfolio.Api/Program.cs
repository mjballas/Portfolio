using Portfolio.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });

});

var app = builder.Build();
app.UseCors();

var projects = new List<Project>
{
    new Project
    {
        Id = 1,
        Title = "GIS Site Suitability Analysis",
        Description = "Analyzed zoning and infrastructure constraints using ArcGIS.",
        Tech = "ArcGIS, Python, Spatial Analysis"
    }, 
    new Project
    {
        Id = 2,
        Title = "Network Mapping Project",
        Description = "Mapped physical network infrastructure for documentation.",
        Tech = "GIS, Networking"
    }
};

app.MapGet("/", () => "Portfolio API is running");

app.MapGet("/api/projects", () => Results.Json(projects));

app.Run();


