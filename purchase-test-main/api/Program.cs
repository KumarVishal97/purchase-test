using Purchase.Api.Mapping;
using Purchase.Api.Models;

var builder = WebApplication.CreateBuilder(args);

// Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger middleware
app.UseSwagger();
app.UseSwaggerUI();

// Friendly root/health
app.MapGet("/", () => Results.Ok(new { status = "ok", service = "purchase-test.api" }));

// Your normalize endpoint
app.MapPost("/api/property/normalize", (ExternalProperty payload) =>
{
    var normalized = PropertyMapper.NormalizeProperty(payload);
    return Results.Ok(normalized);
});

app.Run();