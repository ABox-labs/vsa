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
        placement.Add<Views>();

        Placement feature = placement.AddGroup<Feature>(Closed);
        feature.Add<Installer>(AtMostOne);
        feature.Add<Domain>().Add<SharedDomain>();
        feature.Add<Infrastructure>();
        feature.Add<Presenters>();
        feature.AddGroup<Slice>();
        feature.Add<SharedSlice>();

        Placement plugin = placement.AddGroup<Plugin>(Closed);
        plugin.Add<Installer>(One);
        plugin.Add<Domain>().Add<SharedDomain>();
        plugin.Add<Infrastructure>();
        plugin.Add<Contracts>();
        plugin.Add<Handlers>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Slice>().Has<IHandler>(One);
        ruleBook.For(typeof(Message<>), !Abstract).Under<Slice>().Or<Plugin>().IsGenericArgumentOf<IHandler>(One);
        ruleBook.For<IHandler>().Under<Feature>().HasGenericArgument(typeof(Message<>), Optional).InSame<Slice>();
        ruleBook.For<ICommand>().Are(Record);

        ruleBook.For<Feature>().Denies<Feature>().InOther<Feature>().Except<SharedDomain>().And<IntegrationEvent>().And(typeof(Request<>)).ExceptGenericArgumentOf(typeof(Request<>));
        ruleBook.For<Feature>().Denies<Plugin>().Except<Contracts>().And<Handlers>().And<SharedDomain>();
        ruleBook.For<Plugin>().Denies<Plugin>().InOther<Plugin>().Except<Contracts>().And<Handlers>().And<SharedDomain>();
        ruleBook.For<Plugin>().Denies<Feature>();
        ruleBook.For<Domain>().Or<Infrastructure>().Or<Slice>().Or<SharedSlice>().Or<Presenters>().Or<Contracts>().Or<Handlers>().Denies<Installer>();

        ruleBook.For<Domain>().Denies<Infrastructure>().And<Slice>().And<SharedSlice>().And<Presenters>().And<Contracts>().And<Handlers>();
        ruleBook.For<SharedDomain>().Denies<Domain>(Direct);
        ruleBook.For<SharedDomain>().Are(Immutable);
        ruleBook.For<Infrastructure>().Denies<Slice>().And<SharedSlice>().And<Presenters>().And<Handlers>();
        ruleBook.For<Slice>().Or<SharedSlice>().Denies<Presenters>();
        ruleBook.For<Presenters>().Or<Contracts>().Denies<Domain>(Direct).And<Infrastructure>().And<Handlers>();
        ruleBook.For<Views>().Denies<Domain>(Direct).And<Infrastructure>();

        ruleBook.For<Feature>().Denies<IBehaviour>().Except<IHandler>().And<Presenter>();
        ruleBook.For<Feature>().Denies<PipelineBuilder>();
    }
}
