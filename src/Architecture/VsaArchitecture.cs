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

        Placement feature = placement.AddGroup<Feature>(Closed);
        feature.Add<Domain>(Open).Add<SharedDomain>(Open);
        feature.Add<Infrastructure>(Open);
        feature.Add<Presenters>(Open);
        feature.AddGroup<Slice>(Open).Add<PublicMessage>();
        feature.Add<SharedSlice>(Open);

        Placement plugin = placement.AddGroup<Plugin>(Closed);
        plugin.Add<Domain>(Open).Add<SharedDomain>(Open);
        plugin.Add<Infrastructure>(Open);
        plugin.Add<Contracts>(Open);
        plugin.Add<Handlers>(Open);

        placement.For<Feature>(Own).Has<Installer>(AtMostOne);
        placement.For<Plugin>(Own).Has<Installer>(One);
        placement.For<Slice>().Has<IHandler>();
        placement.For<Slice>().HasOneKindOfMessage();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Feature>().Denies<Feature>().InOther<Feature>().Except<PublicMessage>().And<SharedDomain>();
        ruleBook.For<Feature>().Denies<Plugin>().Except<Contracts>().And<Handlers>().And<SharedDomain>();
        ruleBook.For<Plugin>().Denies<Plugin>().InOther<Plugin>().Except<Contracts>().And<Handlers>().And<SharedDomain>();
        ruleBook.For<Plugin>().Denies<Feature>();
        ruleBook.For<Domain>().Or<Infrastructure>().Or<Slice>().Or<SharedSlice>().Or<Presenters>().Or<Contracts>().Or<Handlers>().Denies<Installer>();

        ruleBook.For<Domain>().Denies<Infrastructure>().And<Slice>().And<SharedSlice>().And<Presenters>().And<Contracts>().And<Handlers>();
        ruleBook.For<SharedDomain>().Denies<Domain>(Own);
        ruleBook.For<SharedDomain>().Are(Immutable);
        ruleBook.For<Infrastructure>().Denies<Slice>().And<SharedSlice>().And<Presenters>().And<Handlers>();
        ruleBook.For<Slice>().Or<SharedSlice>().Denies<Presenters>();
        ruleBook.For<Presenters>().Or<Contracts>().Denies<Domain>(Own).And<Infrastructure>().And<Handlers>();
        ruleBook.For<Views>().Denies<Domain>(Own).And<Infrastructure>();

        ruleBook.For<Feature>().Denies<IBehaviour>().Except<IHandler>().And<Presenter>();
        ruleBook.For<Feature>().Denies<PipelineBuilder>();
        ruleBook.For<ICommand>().Are(Record);
        ruleBook.For<Request<object>>(!Abstract).Or<ICommand>(!Abstract).AreHandledOnce();
        ruleBook.For<Request<object>>(!Abstract).Or<ICommand>(!Abstract).AreHandledInTheirSlice();
    }
}
