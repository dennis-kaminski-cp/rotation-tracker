using System.Reflection;
using Microsoft.AspNetCore.Components;
using NetArchTest.Rules;
using RotationTracker.Domain;

namespace RotationTracker.Tests;

public sealed class ArchitectureTests
{
    private static readonly Assembly App = typeof(Project).Assembly;

    private static readonly string[] SecretWords = ["Secret", "Password", "Token", "ApiKey", "PrivateKey", "ConnectionString"];

    [Fact]
    public void Domain_DoesNotDependOnEfCoreInfrastructureOrFeatures()
    {
        var result = Types.InAssembly(App)
            .That().ResideInNamespace("RotationTracker.Domain")
            .ShouldNot().HaveDependencyOnAny("Microsoft.EntityFrameworkCore", "RotationTracker.Infrastructure", "RotationTracker.Features")
            .GetResult();

        AssertSuccess(result);
    }

    [Fact]
    public void Slices_DoNotDependOnEachOther()
    {
        var areas = App.GetTypes()
            .Select(t => t.Namespace)
            .OfType<string>()
            .Where(n => n.StartsWith("RotationTracker.Features.", StringComparison.Ordinal))
            .Select(n => string.Join('.', n.Split('.').Take(3)))
            .Distinct()
            .ToArray();

        foreach (var area in areas)
        {
            var others = areas.Where(a => a != area).ToArray();
            if (others.Length == 0)
            {
                continue;
            }

            var result = Types.InAssembly(App)
                .That().ResideInNamespace(area)
                .ShouldNot().HaveDependencyOnAny(others)
                .GetResult();

            AssertSuccess(result);
        }
    }

    // docs/adr/0007: the domain owns validation rules; pages only map errors to text.
    [Fact]
    public void App_DoesNotUseDataAnnotations()
    {
        var result = Types.InAssembly(App)
            .ShouldNot().HaveDependencyOnAny(
                "System.ComponentModel.DataAnnotations",
                "Microsoft.AspNetCore.Components.Forms.DataAnnotationsValidator")
            .GetResult();

        AssertSuccess(result);
    }

    // CLAUDE.md hard rule: metadata only, never credential values.
    [Fact]
    public void NoPropertyHoldsACredentialValue()
    {
        var offenders = App.GetTypes()
            .SelectMany(t => t.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(p => SecretWords.Any(w => p.Name.Contains(w, StringComparison.OrdinalIgnoreCase)))
            .Select(p => $"{p.DeclaringType?.FullName}.{p.Name}")
            .ToArray();

        Assert.Empty(offenders);
    }

    [Fact]
    public void Classes_AreSealedUnlessAbstract()
    {
        var result = Types.InAssembly(App)
            .That().AreClasses()
            .And().AreNotAbstract()
            .And().DoNotInherit(typeof(ComponentBase))
            .And().DoNotHaveName("_Imports")
            .And().DoNotResideInNamespace("RotationTracker.Infrastructure.Migrations")
            .Should().BeSealed()
            .GetResult();

        AssertSuccess(result);
    }

    // docs/adr/0006: expected failures are union values, not exceptions.
    [Fact]
    public void DomainFactoriesAndHandlers_ReturnUnions()
    {
        var factories = App.GetTypes()
            .Where(t => t.Namespace == "RotationTracker.Domain")
            .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(m => m.Name == "Create")
            .Select(m => (Method: m, Result: m.ReturnType));

        var handlers = App.GetTypes()
            .Where(t => t.Name.EndsWith("Handler", StringComparison.Ordinal))
            .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .Where(m => m.Name == "Handle")
            .Select(m => (Method: m, Result: UnwrapTask(m.ReturnType)));

        var checkedMethods = factories.Concat(handlers).ToArray();
        var offenders = checkedMethods
            .Where(x => !typeof(System.Runtime.CompilerServices.IUnion).IsAssignableFrom(x.Result))
            .Select(x => $"{x.Method.DeclaringType?.Name}.{x.Method.Name} returns {x.Result.Name}")
            .ToArray();

        Assert.NotEmpty(checkedMethods);
        Assert.Empty(offenders);
    }

    private static Type UnwrapTask(Type type)
    {
        return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Task<>)
            ? type.GetGenericArguments()[0]
            : type;
    }

    // Analyzers and dotnet format skip @code in .razor files; logic goes in a .razor.cs code-behind.
    [Fact]
    public void RazorFiles_HaveNoCodeBlocks()
    {
        var src = Path.Combine(RepoRoot(), "src");
        var offenders = FilesContaining(src, "*.razor", "@code")
            .Concat(FilesContaining(src, "*.razor", "@functions"))
            .ToArray();

        Assert.Empty(offenders);
    }

    // docs/adr/0009: static SSR by default; a page that takes input opts into interactive server, prerender off.
    [Fact]
    public void RenderModes_AreStaticByDefaultAndInteractiveWithoutPrerender()
    {
        const string Allowed = "@rendermode @(new InteractiveServerRenderMode(prerender: false))";
        var src = Path.Combine(RepoRoot(), "src");
        var offenders = Directory.EnumerateFiles(src, "*.razor", SearchOption.AllDirectories)
            .Select(f => (File: Path.GetRelativePath(src, f), Text: File.ReadAllText(f)))
            .Where(x => x.Text.Replace(Allowed, "", StringComparison.Ordinal).Contains("@rendermode", StringComparison.Ordinal)
                || (IsRoot(x.File) && x.Text.Contains(Allowed, StringComparison.Ordinal)))
            .Select(x => x.File)
            .Concat(FilesContaining(src, "*.razor*", "[RenderMode"))
            .ToArray();

        Assert.Empty(offenders);
    }

    // docs/adr/0008: custom CSS lives in app.css or a scoped .razor.css; assets (fonts, scripts, styles) are served by the app itself.
    [Fact]
    public void RazorFiles_HaveNoInlineStylesOrExternalAssets()
    {
        var src = Path.Combine(RepoRoot(), "src");
        var offenders = FilesContaining(src, "*.razor", "style=")
            .Concat(FilesContaining(src, "*.razor", "<style"))
            .Concat(FilesContaining(src, "*.razor", "href=\"http"))
            .Concat(FilesContaining(src, "*.razor", "src=\"http"))
            .Concat(FilesContaining(src, "*.css", "url(http"))
            .Concat(FilesContaining(src, "*.css", "@import"))
            .ToArray();

        Assert.Empty(offenders);
    }

    private static IEnumerable<string> FilesContaining(string src, string pattern, string text)
    {
        return Directory.EnumerateFiles(src, pattern, SearchOption.AllDirectories)
            .Where(f => File.ReadAllText(f).Contains(text, StringComparison.OrdinalIgnoreCase))
            .Select(f => Path.GetRelativePath(src, f));
    }

    private static bool IsRoot(string file)
    {
        var name = Path.GetFileName(file);
        return name is "App.razor" or "Routes.razor";
    }

    private static void AssertSuccess(TestResult result)
    {
        Assert.True(result.IsSuccessful, "Failing types: " + string.Join(", ", result.FailingTypeNames ?? []));
    }

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "RotationTracker.slnx")))
        {
            dir = dir.Parent;
        }

        return dir?.FullName ?? throw new InvalidOperationException("Repo root (RotationTracker.slnx) not found.");
    }
}
