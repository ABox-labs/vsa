namespace ABox.Vsa.Tests;

using System.Reflection;
using System.Reflection.Emit;
using Microsoft.Extensions.DependencyInjection;
using Module = ABox.Vsa.Module;

public sealed class ModuleTests {
    [Test]
    public void Plugins_install_before_features_and_then_by_name() {
        var services = new ServiceCollection();

        services.AddModules(typeof(ModuleTests).Assembly);

        Assert.That(services.Select(service => service.ImplementationInstance), Is.EqualTo(new[] { "clock", "billing", "orders" }));
    }

    [Test]
    public void Module_without_an_empty_constructor_stops_the_start() {
        var error = Assert.Throws<InvalidOperationException>(() => new ServiceCollection().AddModules(AssemblyWithBadModule()));

        Assert.That(error?.Message, Is.EqualTo("The module BadModule needs a public constructor with no parameters."));
    }

    // In its own assembly, because the scan of the first test reads each module of this one.
    static Assembly AssemblyWithBadModule() {
        var assembly = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName("Bad"), AssemblyBuilderAccess.Run);
        var type = assembly.DefineDynamicModule("Bad").DefineType("BadModule", TypeAttributes.Public, typeof(Module));
        type.DefineConstructor(MethodAttributes.Public, CallingConventions.Standard, [typeof(string)]).GetILGenerator().Emit(OpCodes.Ret);
        type.CreateType();
        return assembly;
    }
}

public sealed class OrdersModule : Module {
    protected override void Configure(IServiceCollection services) => services.AddSingleton("orders");
}

public sealed class BillingModule : Module {
    protected override void Configure(IServiceCollection services) => services.AddSingleton("billing");
}

public sealed class ClockPlugin : Plugin {
    protected override void Configure(IServiceCollection services) => services.AddSingleton("clock");
}
