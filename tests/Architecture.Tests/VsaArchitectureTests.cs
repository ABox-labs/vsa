using System.Reflection;
using ABox.Messages;
using ABox.Messages.Bus;
using ABox.Messages.Envelopes.Results;
using ABox.Types;
using ABox.Types.Scan;
using ABox.Umpire.Validation;
using ABox.Umpire.Validation.Validate;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Vsa.Rules.Tests;

public sealed class VsaArchitectureTests
{
    [TestCase("shop")]
    [TestCase("custom")]
    public async Task Validate_matches_expected_findings(string name)
    {
        string folder = FullPath($"tests/fixtures/{name}");

        Report report = await ValidateAsync(folder);

        IEnumerable<string> findings = report.Findings.Select(finding => finding.Replace(folder + Path.DirectorySeparatorChar, string.Empty).Replace('\\', '/'));
        Assert.That(findings, Is.EqualTo(File.ReadAllLines(Path.Combine(folder, "findings.txt"))));
    }

    [TestCase("samples/Notes")]
    [TestCase("samples/Library/Prose")]
    [TestCase("samples/Library/Blog")]
    public async Task Sample_has_no_findings_and_each_type_has_a_concept(string folder)
    {
        Report report = await ValidateAsync(FullPath(folder));

        using(Assert.EnterMultipleScope())
        {
            Assert.That(report.Findings, Is.Empty);
            Assert.That(report.Summary, Does.Contain("Types with no concept: 0."));
        }
    }

    private static async Task<Report> ValidateAsync(string folder)
    {
        ServiceCollection services = new();
        services.AddTypeScan(new TypeScope([typeof(ValidateCommand).Assembly], ["ABox.Umpire"], []));
        services.AddBus();
        await using ServiceProvider serviceProvider = services.BuildServiceProvider();
        await using AsyncServiceScope asyncServiceScope = serviceProvider.CreateAsyncScope();
        Result<Report> result = await asyncServiceScope.ServiceProvider.GetRequiredService<IBus>().Send(new ValidateCommand(folder));
        return result.Value;
    }

    private static string FullPath(string path)
    {
        string root = typeof(VsaArchitectureTests).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Single(attribute => attribute.Key == "Root").Value!;
        return Path.GetFullPath(Path.Combine(root, path));
    }
}
