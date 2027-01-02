namespace Game.App.Plugins.Attributes.Model;

public sealed class AttributeValue
{
    private readonly Dictionary<string, int> modifiers = [];

    private int permanent;

    public int Value => permanent + modifiers.Values.Sum();

    public void Change(int amount)
    {
        permanent += amount;
    }

    public void Modify(string source, int amount)
    {
        modifiers[source] = amount;
    }

    public void RemoveModifier(string source)
    {
        modifiers.Remove(source);
    }
}
