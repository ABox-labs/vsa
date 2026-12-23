using ABox.Umpire.Definition.Rules;
using ABox.Vsa.Rules.Layers;

namespace ABox.Vsa.Rules.Modules;

internal static class ModuleRules
{
    public static void AddModuleRules(this RuleBook ruleBook)
    {
        ruleBook.For<Feature>().Denies<Feature>().And<Slice>().And<Domain>().And<Infrastructure>().InOther<Feature>();
        ruleBook.For<Feature>().Denies<Plugin>().And<Domain>().And<Infrastructure>().Under<Plugin>();
        ruleBook.For<Plugin>().Denies<Plugin>().And<Domain>().And<Infrastructure>().InOther<Plugin>();
        ruleBook.For<Plugin>().Denies<Feature>().And<Slice>().And<Domain>().And<SharedDomain>().And<Infrastructure>().And<Contracts>().Under<Feature>();
    }
}
