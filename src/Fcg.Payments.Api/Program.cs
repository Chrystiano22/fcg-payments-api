using Fcg.Payments.Application.DependencyInjection;
using Fcg.Payments.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => Results.Redirect("/swagger"))
    .ExcludeFromDescription();

app.MapGet("/health", () => Results.Ok(new
{
    service = "PaymentsAPI",
    status = "Healthy",
    checkedAt = DateTimeOffset.UtcNow
}))
.WithName("GetHealth")
.WithOpenApi();

app.MapGet("/info", () => Results.Ok(new
{
    service = "PaymentsAPI",
    responsibility = "OrderPlacedEvent processing simulation and PaymentProcessedEvent publication"
}))
.WithName("GetInfo")
.WithOpenApi();

app.MapControllers();

app.Run();

public partial class Program
{
}
