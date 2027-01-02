using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;
using ABox.Vsa.Rules;
using ABox.Vsa.Rules.Concepts;

namespace Custom.Definition;

public sealed class CustomArchitecture: VsaArchitecture
{
    protected override void DefineRules(RuleBook ruleBook)
    {
        base.DefineRules(ruleBook);
        ruleBook.For<Slice>().Denies<Infrastructure>();
    }
}
