using SSC.API.Extensions;
using SSC.API.Hubs;
using SSC.API.Middleware;
using SSC.API.Services.Realtime;
using SSC.API.Services.Workflow;
using SSC.Application;
using SSC.Application.Interfaces.Realtime;
using SSC.Infrastructure;
using SSC.Persistence;
using SSC.Persistence.Seeding;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddInfrastructure();

builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerDocumentation();
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddScoped<IRealtimeEventPublisher, SignalRRealtimeEventPublisher>();
builder.Services.AddHostedService<AutoInTransitHostedService>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("ConfiguredOrigins", policy =>
    {
        var origins = builder.Configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? Array.Empty<string>();

        if (origins.Length > 0)
        {
            policy.WithOrigins(origins)
                .AllowAnyHeader()
                .AllowAnyMethod();
        }
    });
});
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHsts();
}

app.UseHttpsRedirection();

app.Use(async (context, next) =>
{
    context.Response.Headers.TryAdd("X-Content-Type-Options", "nosniff");
    context.Response.Headers.TryAdd("X-Frame-Options", "DENY");
    context.Response.Headers.TryAdd("Referrer-Policy", "strict-origin-when-cross-origin");
    context.Response.Headers.TryAdd("Content-Security-Policy", "frame-ancestors 'none'");

    await next();
});

app.UseAuthentication();
app.UseCors("ConfiguredOrigins");
app.UseAuthorization();

app.MapControllers();
app.MapHub<StatusHub>("/hubs/status");

await app.Services.RunDatabaseSeederAsync(app.Configuration, app.Lifetime.ApplicationStopping);

app.Run();
