using ABox.Composition.Installers;
using ABox.Messages.Behaviours;
using ABox.Messages.Behaviours.Hooks;
using ABox.Messages.Behaviours.Validators;
using ABox.Messages.Bus;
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
        plugin.Add<Model>();
        plugin.Add<Infrastructure>();
        plugin.Add<Contracts>();
        plugin.Add<Handlers>();
    }

    protected override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.For<Slice>().Except<IValidator>().Has<IBehaviour>(One);
        ruleBook.For(typeof(Message<>), !Abstract).Under<Slice>().IsGenericArgumentOf<IHandler>(One);
        ruleBook.For<IHandler>().Under<Feature>().HasGenericArgument(typeof(Message<>), Optional).InSame<Slice>();
        ruleBook.For(typeof(Command<>), !Abstract).HasGenericArgument<IResponse>(One).Or<Unit>(One);
        ruleBook.For<ICommand>().Or<IResponse>().Are(Record);
        ruleBook.For<IBeforeHook>().Or<IAfterHook>().NameEndsWith("Hook");

        ruleBook.For<Feature>().Denies<Feature>().InOther<Feature>().Except<SharedDomain>().And<IntegrationEvent>().And(typeof(Request<>)).ExceptGenericArgumentOf(typeof(Request<>));
        ruleBook.For<Feature>().Denies<Plugin>().Except<Contracts>().And<Handlers>().And<SharedDomain>().And<Model>();
        ruleBook.For<Plugin>().Denies<Plugin>().InOther<Plugin>().Except<Contracts>().And<Handlers>().And<SharedDomain>().And<Model>();
        ruleBook.For<Plugin>().Denies<Feature>().And<ICommand>();
        ruleBook.For<Feature>().Or<Plugin>().Denies<Views>();
        ruleBook.For<Domain>().Or<Infrastructure>().Or<Slice>().Or<SharedSlice>().Or<Presenters>().Or<Contracts>().Or<Handlers>().Or<Model>().Denies<Installer>();

        ruleBook.For<Domain>().Or<Model>().Denies<Infrastructure>().And<Slice>().And<SharedSlice>().And<Presenters>().And<Contracts>().And<Handlers>().And<IMessage>().And<IBus>();
        ruleBook.For<SharedDomain>().Denies<Domain>(Direct).And<Model>();
        ruleBook.For<Model>().Denies<Domain>(Direct);
        ruleBook.For<SharedDomain>().Are(Immutable);
        ruleBook.For<Infrastructure>().Denies<Slice>().And<SharedSlice>().And<Presenters>().And<Handlers>();
        ruleBook.For<Slice>().Or<SharedSlice>().Denies<Presenters>();
        ruleBook.For<Slice>().Or<Presenters>().Denies<IHandler>().Under<Slice>();
        ruleBook.For<IHandler>().Under<Slice>().Denies<ICommand>().InOther<Slice>();
        ruleBook.For<Presenters>().Denies(typeof(Request<>)).Under<Slice>();
        ruleBook.For<Presenters>().Or<IMessage>().Or<IResponse>().Denies<Slice>().InOther<Feature>();
        ruleBook.For<SharedSlice>().Denies<Slice>();
        ruleBook.For<SharedSlice>().Or<Presenters>().Or<Contracts>().Denies<Domain>(Direct).And<Model>().And<Infrastructure>().And<Handlers>();
        ruleBook.For<IMessage>().Or<IResponse>().Denies<Domain>(Direct).And<Model>().And<Infrastructure>();
        ruleBook.For<IValidator>().Denies<Infrastructure>();
        ruleBook.For<IValidator>().Denies<Slice>().InOther<Slice>();
        ruleBook.For<Views>().Denies<Domain>(Direct).And<Model>().And<Infrastructure>().And<Slice>().And<SharedSlice>();

        ruleBook.For<Feature>().Denies<IBehaviour>().Except<IHandler>().And<Presenter>().And<IValidator>().And<IBeforeHook>().And<IAfterHook>();
        ruleBook.For<Feature>().Denies<PipelineBuilder>();
    }
}
