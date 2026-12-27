using ABox.Composition.Installers;
using ABox.Messages.Behaviours;
using ABox.Messages.Handlers;
using ABox.Messages.Messages;
using ABox.Messages.Pipelines;
using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Placements;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;
using ABox.Vsa.Messages;
using ABox.Vsa.Presenters;
using ABox.Vsa.Rules.Messages;

namespace ABox.Vsa.Rules;

using ABox.Vsa.Rules.Concepts;

public class VsaArchitecture: Architecture
{
    protected override void Configure(ArchitectureOptions architectureOptions)
    {
        architectureOptions.Root ??= "App";
    }

    protected override void DefinePlacement(Placement placement)
    {
        placement.Add<Views>(Open);

        Placement feature = placement.AddGroup<Feature>(Exclusive);
        feature.Add<Domain>(Open).Add<SharedDomain>(Open);
        feature.Add<Infrastructure>(Open);
        feature.Add<Presenters>(Open);
        feature.AddGroup<Slice>(Open).Add<PublicMessage>();

        Placement plugin = placement.AddGroup<Plugin>(Exclusive);
        plugin.Add<Domain>(Open).Add<SharedDomain>(Open);
        plugin.Add<Infrastructure>(Open);
        plugin.Add<Contracts>(Open);
        plugin.Add<Handlers>(Open);

        placement.For<Feature>().Has<Installer>(AtMostOne);
        placement.For<Plugin>().Has<Installer>(One);
        placement.For<Slice>().Has<IHandler>();
        placement.For<Slice>().HasOneKindOfMessage();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Feature>().Denies<Feature>().And<Domain>().And<Infrastructure>().And<Presenters>().InOther<Feature>();
        ruleBook.For<Feature>().Denies<Slice>().InOther<Feature>().Except<PublicMessage>();
        ruleBook.For<Feature>().Denies<Plugin>().And<Domain>().And<Infrastructure>().Under<Plugin>();
        ruleBook.For<Plugin>().Denies<Plugin>().And<Domain>().And<Infrastructure>().InOther<Plugin>();
        ruleBook.For<Plugin>().Denies<Feature>().And<Slice>().And<Domain>().And<SharedDomain>().And<Infrastructure>().And<Presenters>().Under<Feature>();
        ruleBook.For<Domain>().Or<Infrastructure>().Or<Slice>().Or<Presenters>().Or<Contracts>().Or<Handlers>().Denies<Feature>().And<Plugin>();

        ruleBook.For<Domain>().Denies<Infrastructure>().And<Slice>().And<Presenters>().And<Contracts>().And<Handlers>();
        ruleBook.For<SharedDomain>().Denies<Domain>();
        ruleBook.For<SharedDomain>().Are(Immutable);
        ruleBook.For<Infrastructure>().Denies<Slice>().And<Presenters>().And<Handlers>();
        ruleBook.For<Slice>().Denies<Presenters>();
        ruleBook.For<Presenters>().Or<Contracts>().Denies<Domain>().And<Infrastructure>().And<Handlers>();
        ruleBook.For<Views>().Denies<Domain>().And<Infrastructure>();

        ruleBook.For<Feature>().Denies<IBehaviour>().Except<IHandler>().And<Presenter>();
        ruleBook.For<Feature>().Denies<PipelineBuilder>();
        ruleBook.For<ICommand>().Are(Record);
        ruleBook.For<Request<object>>(!Abstract).Or<ICommand>(!Abstract).AreHandledOnce();
        ruleBook.For<Request<object>>(!Abstract).Or<ICommand>(!Abstract).AreHandledInTheirSlice();
    }
}
