using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;
using ABox.Vsa.Rules.Concepts;
using static ABox.Umpire.Architectures.Placements.Descriptors.PlaceDescriptors;

namespace ABox.Vsa.Rules;

public class VsaArchitecture: Architecture
{
    protected override void Configure(ArchitectureOptions architectureOptions)
    {
        architectureOptions.Root ??= "App";
    }

    protected override void DefinePlacement(Placement placement)
    {
        Placement feature = placement.AddGroup<Feature>(Exclusive);
        feature.Add<Domain>(Open).Add<SharedDomain>(Open);
        feature.Add<Infrastructure>(Open);
        feature.Add<Presenters>(Open);
        feature.AddGroup<Slice>(Exclusive);

        Placement plugin = placement.AddGroup<Plugin>(Exclusive);
        plugin.Add<Domain>(Open).Add<SharedDomain>(Open);
        plugin.Add<Infrastructure>(Open);
        plugin.Add<Contracts>(Open);
        plugin.Add<Handlers>(Open);
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Feature>().Denies<Feature>().And<Domain>().And<Infrastructure>().InOther<Feature>();
        ruleBook.For<Feature>().Denies<Plugin>().And<Domain>().And<Infrastructure>().Under<Plugin>();
        ruleBook.For<Plugin>().Denies<Plugin>().And<Domain>().And<Infrastructure>().InOther<Plugin>();
        ruleBook.For<Plugin>().Denies<Feature>().And<Slice>().And<Domain>().And<SharedDomain>().And<Infrastructure>().Under<Feature>();

        ruleBook.For<Domain>().Denies<Infrastructure>().And<Slice>().And<Handlers>();
        ruleBook.For<SharedDomain>().Denies<Domain>();
        ruleBook.For<Infrastructure>().Denies<Slice>().And<Handlers>();
    }
}
