namespace com.rpg4online.abilities
{
    public readonly struct ApplyDamageMsg
    {
        public readonly AbilityExecutionContext Context;
        public readonly float DamagePlan;

        public ApplyDamageMsg(AbilityExecutionContext context, float damagePlan)
        {
            Context = context;
            DamagePlan = damagePlan;
        }
    }
}