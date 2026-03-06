namespace com.rpg4online.attributes
{
    [System.Serializable]
    public struct AttributeValue
    {
        public float BaseValue;// persistent - level points.
        public float CurrentValue;// effects (Buff/Debuff)
        public AttributeValue(float value)
        {
            BaseValue = value;
            CurrentValue = value;
        }
    }
}
