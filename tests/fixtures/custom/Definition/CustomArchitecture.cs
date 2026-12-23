using ABox.Umpire.Definition.Rules;
using ABox.Vsa.Rules;
using ABox.Vsa.Rules.Layers;

namespace Custom.Definition;

public sealed class CustomArchitecture: VsaArchitecture
{
    protected override void DefineAppRules(RuleBook ruleBook)
    {
        ruleBook.For<Slice>().Denies<Infrastructure>();
    }
}
