using Booking.Api.Errors;
using Booking.Api.Options;
using Booking.Infrastructure;

using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Services: what the app can hand out (like the providers of a NestJS module)
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddHealthChecks();



builder.Services.AddOptions<BookingOptions>()
    .Bind(builder.Configuration.GetSection("Booking"))
    .ValidateDataAnnotations()
    .ValidateOnStart();

var app = builder.Build();

// 2. Pipeline: what happens to every request, in this order (like app.use in main.ts)
app.UseExceptionHandler();
app.UseStatusCodePages();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();               // /openapi/v1.json
    app.MapScalarApiReference();    // /scalar
}

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();