using ABox.Vsa.Rules.Modules;
using Umpire.Definition.Rules;

namespace ABox.Vsa.Rules.Layers;

internal static class LayerRules
{
    public static void AddLayerRules(this RuleBook ruleBook)
    {
        ruleBook.For<Domain>().Denies<Infrastructure>().And<Slice>().And<Handlers>();
        ruleBook.For<SharedDomain>().Denies<Domain>();
        ruleBook.For<Infrastructure>().Denies<Slice>().And<Handlers>();
    }
}
