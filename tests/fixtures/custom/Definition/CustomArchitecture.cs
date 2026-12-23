using ABox.Vsa.Rules;
using ABox.Vsa.Rules.Layers;
using ABox.Vsa.Rules.Modules;
using Umpire.Definition.Rules;

namespace Custom.Definition;

public sealed class CustomArchitecture: VsaArchitecture
{
    protected override void DefineAppRules(RuleBook ruleBook)
    {
        ruleBook.For<Slice>().Denies<Infrastructure>();
    }
}
