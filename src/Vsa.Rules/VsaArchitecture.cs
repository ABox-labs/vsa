namespace ABox.Vsa.Rules;

using ABox.Vsa.Rules.Concepts;
using Umpire.Definition.Architectures;
using Umpire.Definition.Placements;
using Umpire.Definition.Rules;
using static Umpire.Definition.Placements.Traits.PlacementTraits;

// The folders of a VSA app, and the uses that they deny. An app can derive its own architecture and add rules.
public class VsaArchitecture : Architecture {
    protected override void DefinePlacement(Placement placement) {
        var app = placement.Add<App>();
        var feature = app.AddGroup<Feature>(Exclusive);
        feature.Add<Domain>().Add<SharedDomain>();
        feature.Add<Infrastructure>();
        feature.AddGroup<Slice>(Exclusive);
        var plugin = app.AddGroup<Plugin>(Exclusive);
        plugin.Add<Domain>().Add<SharedDomain>();
        plugin.Add<Infrastructure>();
        plugin.Add<Contracts>();
        plugin.Add<Handlers>();
    }

    protected override void DefineRules(RuleBook ruleBook) {
        ModuleRules(ruleBook);
        LayerRules(ruleBook);
    }

    // A feature can use the shared domain of another feature. A module can use the contracts and the shared domain
    // of a plugin.
    static void ModuleRules(RuleBook ruleBook) {
        ruleBook.For<Feature>().Denies<Feature>().And<Slice>().And<Domain>().And<Infrastructure>().InOther<Feature>();
        ruleBook.For<Feature>().Denies<Plugin>().And<Domain>().And<Infrastructure>().And<Handlers>().Under<Plugin>();
        ruleBook.For<Plugin>().Denies<Plugin>().And<Domain>().And<Infrastructure>().And<Handlers>().InOther<Plugin>();
        ruleBook.For<Plugin>().Denies<Feature>().And<Slice>().And<Domain>().And<SharedDomain>().And<Infrastructure>().Under<Feature>();
    }

    static void LayerRules(RuleBook ruleBook) {
        ruleBook.For<Domain>().Denies<Infrastructure>().And<Slice>().And<Handlers>();
        ruleBook.For<SharedDomain>().Denies<Domain>();
        ruleBook.For<Infrastructure>().Denies<Slice>().And<Handlers>();
    }
}
