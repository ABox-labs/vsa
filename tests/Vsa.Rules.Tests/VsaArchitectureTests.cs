namespace ABox.Vsa.Rules.Tests;

using System.Reflection;
using ABox.Messages.Contracts;
using ABox.Messages.Handlers;
using ABox.TypeScan;
using Microsoft.Extensions.DependencyInjection;
using Umpire.App.Features.Validation.Domain.Shared;
using Umpire.App.Features.Validation.Slices.Validate;

public sealed class VsaArchitectureTests {
    static readonly string Root = Path.GetFullPath(
        typeof(VsaArchitectureTests).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Single(a => a.Key == "Root").Value!);

    [Test]
    public async Task Shop_breaks_each_rule_one_time() {
        var folder = Path.Combine(Root, "tests", "Fixtures", "Shop");

        var report = await ValidateAsync(folder);

        var findings = report.Findings.Select(finding => finding.Replace(folder + Path.DirectorySeparatorChar, "").Replace('\\', '/'));
        Assert.That(findings, Is.EqualTo(File.ReadAllLines(Path.Combine(folder, "findings.txt"))));
    }

    [Test]
    public async Task Notes_obeys_the_rules_and_each_type_has_a_place() {
        var report = await ValidateAsync(Path.Combine(Root, "samples", "Notes"));

        using (Assert.EnterMultipleScope()) {
            Assert.That(report.Findings, Is.Empty);
            Assert.That(report.Summary, Does.Contain("Types with no concept: 0."));
        }
    }

    static async Task<Report> ValidateAsync(string folder) {
        var services = new ServiceCollection();
        services.AddTypeScan(new TypeScope([typeof(ValidateCommand).Assembly], ["Umpire"], []));
        services.AddBus();
        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var result = await scope.ServiceProvider.GetRequiredService<IBus>().Publish(new ValidateCommand(folder));
        Assert.That(result.Error, Is.Null);
        return result.Value;
    }
}
