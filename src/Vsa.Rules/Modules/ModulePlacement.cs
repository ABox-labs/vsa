using ABox.Umpire.Definition.Placements;
using ABox.Vsa.Rules.Layers;
using static ABox.Umpire.Definition.Placements.Traits.PlacementTraits;

namespace ABox.Vsa.Rules.Modules;

internal static class ModulePlacement
{
    public static void AddFeatures(this Placement app)
    {
        Placement feature = app.AddGroup<Feature>(Exclusive);
        feature.Add<Domain>().Add<SharedDomain>();
        feature.Add<Infrastructure>();
        feature.Add<Contracts>();
        feature.AddGroup<Slice>(Exclusive);
    }

    public static void AddPlugins(this Placement app)
    {
        Placement plugin = app.AddGroup<Plugin>(Exclusive);
        plugin.Add<Domain>().Add<SharedDomain>();
        plugin.Add<Infrastructure>();
        plugin.Add<Contracts>();
        plugin.Add<Handlers>();
    }
}
