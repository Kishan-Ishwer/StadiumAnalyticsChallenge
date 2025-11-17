using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using StadiumAnalytics.Api.Services;
using StadiumAnalytics.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AnalyticsDbContext>(options =>
{
    options.UseSqlite("Data Source=analytics.db");
});

builder.Services.AddSingleton<GateActivityChannel>();
builder.Services.AddScoped<IAnalyticsRepository, AnalyticsRepository>();
builder.Services.AddHostedService<EventConsumerService>();
builder.Services.AddHostedService<EventSimulatorService>();
builder.Services.AddLogging();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AnalyticsDbContext>();
    dbContext.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/api/analytics/summary", async (
    [FromServices] IAnalyticsRepository repository,
    [FromQuery] string? gate,
    [FromQuery] string? type,
    [FromQuery] DateTime? startTime,
    [FromQuery] DateTime? endTime,
    CancellationToken cancellationToken) =>
{
    var summary = await repository.GetGroupedSummaryAsync(gate, type, startTime, endTime, cancellationToken);
    return Results.Ok(summary);
})
.WithName("GetAnalyticsSummary")
.WithOpenApi();

app.Run();