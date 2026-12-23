using ABox.Umpire.Definition.Rules;
using ABox.Vsa.Rules.Modules;

namespace ABox.Vsa.Rules.Layers;

internal static class LayerRules
{
    public static void AddLayerRules(this RuleBook ruleBook)
    {
        ruleBook.For<Domain>().Denies<Infrastructure>().And<Slice>().And<Handlers>();
        ruleBook.For<SharedDomain>().Denies<Domain>();
        ruleBook.For<Contracts>().Denies<Domain>().And<Infrastructure>().And<Slice>().And<Handlers>();
        ruleBook.For<Infrastructure>().Denies<Slice>().And<Handlers>();
    }
}
