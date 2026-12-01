using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using Reqnroll;
using Reqnroll.BoDi;
using RotationTracker.Infrastructure;
using Testcontainers.PostgreSql;

[assembly: Xunit.CollectionBehavior(DisableTestParallelization = true)]

namespace RotationTracker.E2E.Hooks;

// One Postgres container and one app instance per test run, on random ports,
// so several worktrees can run the suite at the same time.
// Failed scenarios leave a Playwright trace in EvidenceDirectory, next to the app log;
// open a trace with `pwsh bin/<config>/net11.0/playwright.ps1 show-trace <file>`.
[Binding]
public sealed class TestRun
{
    private static readonly string EvidenceDirectory = Path.Combine(AppContext.BaseDirectory, "e2e-evidence");
    private static FileLoggerProvider appLog = null!;
    private static int scenarioNumber;
    private static PostgreSqlContainer database = null!;
    private static AppFactory app = null!;
    private static IPlaywright playwright = null!;
    private static IBrowser browser = null!;

    [BeforeTestRun]
    public static async Task StartAsync()
    {
        if (Microsoft.Playwright.Program.Main(["install", "chromium"]) != 0)
        {
            throw new InvalidOperationException("Playwright browser install failed.");
        }

        if (Directory.Exists(EvidenceDirectory))
        {
            Directory.Delete(EvidenceDirectory, recursive: true);
        }

        Directory.CreateDirectory(EvidenceDirectory);
        appLog = new FileLoggerProvider(Path.Combine(EvidenceDirectory, "app.log"));

        database = new PostgreSqlBuilder("postgres:18").Build();
        await database.StartAsync();

        app = new AppFactory(database.GetConnectionString(), appLog);
        app.UseKestrel(0);
        app.StartServer();

        playwright = await Playwright.CreateAsync();
        browser = await playwright.Chromium.LaunchAsync();
    }

    [AfterTestRun]
    public static async Task StopAsync()
    {
        await browser.DisposeAsync();
        playwright.Dispose();
        await app.DisposeAsync();
        await database.DisposeAsync();
        appLog.Dispose();
    }

    [BeforeScenario]
    public static async Task StartScenarioAsync(IObjectContainer container)
    {
        await ResetDatabaseAsync();
        var context = await browser.NewContextAsync(new() { BaseURL = app.ClientOptions.BaseAddress.ToString() });
        await context.Tracing.StartAsync(new() { Screenshots = true, Snapshots = true });
        container.RegisterInstanceAs(await context.NewPageAsync());
        container.RegisterInstanceAs(context);
    }

    [AfterScenario]
    public static async Task StopScenarioAsync(IBrowserContext context, ScenarioContext scenario)
    {
        var number = Interlocked.Increment(ref scenarioNumber);
        var trace = scenario.TestError is null ? null : TracePath(number, scenario.ScenarioInfo.Title);
        await context.Tracing.StopAsync(new() { Path = trace });
        await context.CloseAsync();
    }

    private static string TracePath(int number, string title)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var name = new string([.. title.Select(c => invalid.Contains(c) ? '_' : c)]);
        return Path.Combine(EvidenceDirectory, $"{number:00} {name}.zip");
    }

    private static async Task ResetDatabaseAsync()
    {
        var dbFactory = app.Services.GetRequiredService<IDbContextFactory<AppDbContext>>();
        await using var db = await dbFactory.CreateDbContextAsync();
        var tables = db.Model.GetEntityTypes().Select(t => $"\"{t.GetTableName()}\"");
        var sql = $"TRUNCATE {string.Join(", ", tables)} CASCADE";
        await db.Database.ExecuteSqlRawAsync(sql);
    }

    private sealed class AppFactory(string connectionString, FileLoggerProvider log) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureLogging(logging => logging
                .AddProvider(log)
                .AddFilter<FileLoggerProvider>("Microsoft.AspNetCore.Components", LogLevel.Debug));
            builder.ConfigureAppConfiguration((_, config) =>
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:Default"] = connectionString,
                }));
        }
    }
}
