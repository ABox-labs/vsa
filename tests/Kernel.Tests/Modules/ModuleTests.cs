using System.Reflection;
using System.Reflection.Emit;
using Microsoft.Extensions.DependencyInjection;

namespace ABox.Vsa.Tests.Modules;

public sealed class ModuleTests
{
    [Test]
    public void Modules_install_by_name()
    {
        ServiceCollection services = new();

        new VsaKernel().Install(services, typeof(ModuleTests).Assembly);

        IEnumerable<string> names = services.Select(service => service.ImplementationInstance).OfType<string>();
        Assert.That(names, Is.EqualTo(new[] { nameof(BillingModule), nameof(OrdersModule) }));
    }

    [Test]
    public void Install_stops_on_module_without_empty_constructor()
    {
        InvalidOperationException? exception = Assert.Throws<InvalidOperationException>(() => new VsaKernel().Install(new ServiceCollection(), AssemblyWithBadModule()));

        Assert.That(exception?.Message, Is.EqualTo("The module BadModule needs a public constructor with no parameters."));
    }

    private static Assembly AssemblyWithBadModule()
    {
        AssemblyBuilder assemblyBuilder = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName("Bad"), AssemblyBuilderAccess.Run);
        TypeBuilder typeBuilder = assemblyBuilder.DefineDynamicModule("Bad").DefineType("BadModule", TypeAttributes.Public, typeof(Vsa.Modules.Module));
        typeBuilder.DefineConstructor(MethodAttributes.Public, CallingConventions.Standard, [typeof(string)]).GetILGenerator().Emit(OpCodes.Ret);
        typeBuilder.CreateType();
        return assemblyBuilder;
    }
}
