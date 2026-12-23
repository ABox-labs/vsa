using ABox.Vsa.Rules.Layers;
using ABox.Vsa.Rules.Modules;
using Umpire.Definition.Architectures;
using Umpire.Definition.Placements;
using Umpire.Definition.Rules;

namespace ABox.Vsa.Rules;

public class VsaArchitecture: Architecture
{
    protected sealed override void DefinePlacement(Placement placement)
    {
        Placement app = placement.Add<App>();
        app.AddFeatures();
        app.AddPlugins();
        DefineAppPlacement(app);
    }

    protected sealed override void DefineRules(RuleBook ruleBook)
    {
        ruleBook.AddModuleRules();
        ruleBook.AddLayerRules();
        DefineAppRules(ruleBook);
    }

    protected virtual void DefineAppPlacement(Placement app)
    {
    }

    protected virtual void DefineAppRules(RuleBook ruleBook)
    {
    }
}
