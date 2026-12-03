using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MudBlazor.Services;
using RotationTracker.Components;
using RotationTracker.Features.Projects;
using RotationTracker.Features.Services;
using RotationTracker.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddHealthChecks();
builder.Services.AddMudServices();

builder.Services.AddScoped<CreateProjectHandler>();
builder.Services.AddScoped<CreateServiceHandler>();
builder.Services.AddScoped<DeleteServiceHandler>();
builder.Services.TryAddSingleton(TimeProvider.System);

var app = builder.Build();

// ponytail: migrates on startup; with several replicas move this to a Kubernetes init Job.
await using (var db = await app.Services.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContextAsync())
{
    await db.Database.MigrateAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

app.UseAntiforgery();

app.MapStaticAssets();
app.MapHealthChecks("/healthz");
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

await app.RunAsync();

public sealed partial class Program;
