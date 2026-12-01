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
public sealed partial class TestRun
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

        foreach (var file in Directory.CreateDirectory(EvidenceDirectory).EnumerateFiles())
        {
            try
            {
                file.Delete();
            }
            catch (IOException)
            {
                // Still open in a trace viewer or editor: leave it, the run goes on.
            }
        }

        appLog = new FileLoggerProvider(Path.Combine(EvidenceDirectory, "app.log"), TimeProvider.System);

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
        // BeforeTestRun may have failed partway (e.g. Docker not running): dispose only what started.
        try
        {
            if (browser is not null)
            {
                await browser.DisposeAsync();
            }

            playwright?.Dispose();
            if (app is not null)
            {
                await app.DisposeAsync();
            }

            if (database is not null)
            {
                await database.DisposeAsync();
            }
        }
        finally
        {
            appLog?.Dispose();
        }
    }

    [BeforeScenario]
    public static async Task StartScenarioAsync(IObjectContainer container)
    {
        await ResetDatabaseAsync();
        var context = await browser.NewContextAsync(new() { BaseURL = app.ClientOptions.BaseAddress.ToString() });
        container.RegisterInstanceAs(context);
        await context.Tracing.StartAsync(new() { Screenshots = true, Snapshots = true });
        container.RegisterInstanceAs(await context.NewPageAsync());
    }

    [AfterScenario]
    public static async Task StopScenarioAsync(IBrowserContext context, ScenarioContext scenario)
    {
        var number = Interlocked.Increment(ref scenarioNumber);
        var trace = scenario.ScenarioExecutionStatus == ScenarioExecutionStatus.OK ? null : TracePath(number, scenario.ScenarioInfo.Title);
        try
        {
            await context.Tracing.StopAsync(new() { Path = trace });
        }
        catch (PlaywrightException e)
        {
            LogTraceNotSaved(appLog.CreateLogger(nameof(TestRun)), e, scenario.ScenarioInfo.Title);
        }
        finally
        {
            await context.CloseAsync();
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Saving the trace of '{Scenario}' failed")]
    private static partial void LogTraceNotSaved(ILogger logger, Exception exception, string scenario);

    // Artifact uploads reject characters like " : < > | * ?, so keep only safe ones.
    private static string TracePath(int number, string title)
    {
        var name = new string([.. title.Select(c => char.IsAsciiLetterOrDigit(c) || c is ' ' or '-' ? c : '_')]);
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
