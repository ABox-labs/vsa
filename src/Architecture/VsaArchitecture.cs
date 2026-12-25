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
        feature.Add<Domain>().Add<SharedDomain>();
        feature.Add<Infrastructure>();
        feature.AddGroup<Slice>(Exclusive);
        feature.Add<SharedSlice>();

        Placement plugin = placement.AddGroup<Plugin>(Exclusive);
        plugin.Add<Domain>().Add<SharedDomain>();
        plugin.Add<Infrastructure>();
        plugin.Add<Contracts>();
        plugin.Add<Handlers>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Feature>().Denies<Feature>().And<Slice>().And<SharedSlice>().And<Domain>().And<Infrastructure>().InOther<Feature>();
        ruleBook.For<Feature>().Denies<Plugin>().And<Domain>().And<Infrastructure>().Under<Plugin>();
        ruleBook.For<Plugin>().Denies<Plugin>().And<Domain>().And<Infrastructure>().InOther<Plugin>();
        ruleBook.For<Plugin>().Denies<Feature>().And<Slice>().And<SharedSlice>().And<Domain>().And<SharedDomain>().And<Infrastructure>().Under<Feature>();

        ruleBook.For<Domain>().Denies<Infrastructure>().And<Slice>().And<SharedSlice>().And<Handlers>();
        ruleBook.For<SharedDomain>().Denies<Domain>();
        ruleBook.For<Infrastructure>().Denies<Slice>().And<SharedSlice>().And<Handlers>();
        ruleBook.For<Slice>().Denies<Slice>().InOther<Slice>();
        ruleBook.For<SharedSlice>().Denies<Slice>();
    }
}
