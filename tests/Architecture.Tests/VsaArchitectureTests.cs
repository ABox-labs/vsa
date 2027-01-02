using System.Reflection;
using ABox.Umpire.Validation;
using ABox.Umpire.Validation.Validate;

namespace ABox.Vsa.Rules.Tests;

public sealed class VsaArchitectureTests
{
    [TestCase("shop")]
    [TestCase("custom")]
    public async Task Validate_matches_expected_findings(string name)
    {
        string folder = FullPath($"tests/fixtures/{name}");

        Report report = await new Validator().Validate(folder);

        IEnumerable<string> findings = report.Findings.Select(finding => finding.Replace(folder + Path.DirectorySeparatorChar, string.Empty).Replace('\\', '/'));
        Assert.That(findings, Is.EqualTo(File.ReadAllLines(Path.Combine(folder, "findings.txt"))));
    }

    [TestCase("Notes")]
    [TestCase("Game")]
    public async Task Sample_has_no_findings_and_each_type_has_a_concept(string name)
    {
        Report report = await new Validator().Validate(FullPath($"samples/{name}"));

        using(Assert.EnterMultipleScope())
        {
            Assert.That(report.Findings, Is.Empty);
            Assert.That(report.Summary, Does.Contain("Types not checked: 0."));
        }
    }

    private static string FullPath(string path)
    {
        string root = typeof(VsaArchitectureTests).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Single(attribute => attribute.Key == "Root").Value!;
        return Path.GetFullPath(Path.Combine(root, path));
    }
}
