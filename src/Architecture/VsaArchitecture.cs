using ABox.Umpire.Definition.Architectures;
using ABox.Umpire.Definition.Placements;
using ABox.Umpire.Definition.Rules;
using ABox.Vsa.Rules.Concepts;
using static ABox.Umpire.Definition.Placements.Traits.PlacementTraits;

namespace ABox.Vsa.Rules;

public class VsaArchitecture: Architecture
{
    protected override void DefinePlacement(Placement placement)
    {
        Placement app = placement.Add<App>();

        Placement feature = app.AddGroup<Feature>(Exclusive);
        feature.Add<Domain>().Add<SharedDomain>();
        feature.Add<Infrastructure>();
        feature.AddGroup<Slice>(Exclusive);

        Placement plugin = app.AddGroup<Plugin>(Exclusive);
        plugin.Add<Domain>().Add<SharedDomain>();
        plugin.Add<Infrastructure>();
        plugin.Add<Contracts>();
        plugin.Add<Handlers>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Feature>().Denies<Feature>().And<Slice>().And<Domain>().And<Infrastructure>().InOther<Feature>();
        ruleBook.For<Feature>().Denies<Plugin>().And<Domain>().And<Infrastructure>().Under<Plugin>();
        ruleBook.For<Plugin>().Denies<Plugin>().And<Domain>().And<Infrastructure>().InOther<Plugin>();
        ruleBook.For<Plugin>().Denies<Feature>().And<Slice>().And<Domain>().And<SharedDomain>().And<Infrastructure>().Under<Feature>();

        ruleBook.For<Domain>().Denies<Infrastructure>().And<Slice>().And<Handlers>();
        ruleBook.For<SharedDomain>().Denies<Domain>();
        ruleBook.For<Infrastructure>().Denies<Slice>().And<Handlers>();
    }
}
