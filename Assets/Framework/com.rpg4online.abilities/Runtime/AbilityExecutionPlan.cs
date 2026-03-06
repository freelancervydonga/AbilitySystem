namespace com.rpg4online.abilities
{
    [System.Serializable]
    public sealed class AbilityExecutionPlan
    {
        public Instruction[] Instructions;
        public int LocalVariableCount;
        public int MaxStackDepth;
    }
}