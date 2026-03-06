namespace com.rpg4online.attributes
{
    public enum ModifierType
    {
        Flat,
        Persent,
        Override
    }
    public struct AttributeModifier
    {
        public float Value;
        public ModifierType ModifierType;
        public AttributeType TargetAttribute;
        public object Source;
    }
}
