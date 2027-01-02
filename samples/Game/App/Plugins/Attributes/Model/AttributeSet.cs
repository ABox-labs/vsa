using Game.App.Plugins.Attributes.Domain.Shared;

namespace Game.App.Plugins.Attributes.Model;

public sealed class AttributeSet
{
    private readonly Dictionary<AttributeKind, AttributeValue> values = [];

    public AttributeValue this[AttributeKind attributeKind]
    {
        get
        {
            if(!values.TryGetValue(attributeKind, out AttributeValue? attributeValue))
            {
                attributeValue = new AttributeValue();
                values.Add(attributeKind, attributeValue);
            }
            return attributeValue;
        }
    }
}
