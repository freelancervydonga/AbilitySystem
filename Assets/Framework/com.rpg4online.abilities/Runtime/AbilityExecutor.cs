using System;
using com.rpg4online.attributes;
using com.rpg4online.pattern;
namespace com.rpg4online.abilities
{
    public struct AbilityExecutionContext
    {
        public AttributeSetRuntime SourceAttributes;
        public AttributeSetRuntime TargetAttributes;
        public IMessageBus bus;
        public int TargetId;
    }
    public enum ConditionType
    {
        HasStatus = 0,
        ResourceEnough = 1,
        TargetLowHP = 2
    }
    public sealed class AbilityExecutor
    {
        public void Execute(AbilityExecutionPlan plan, ref AbilityExecutionContext ctx)
        {
            var stack = new object[plan.MaxStackDepth];
            var locals = new object[plan.LocalVariableCount];
            int pc = 0;//program counter
            while (pc < plan.Instructions.Length)
            {
                var instr = plan.Instructions[pc];
                switch (instr.Op)
                {
                    case InstructionType.Compare:
                        switch ((ConditionType)instr.A)
                        {
                            case ConditionType.TargetLowHP:
                                stack[++pc] = ctx.TargetAttributes.GetAttributeValue(AttributeType.Health).CurrentValue < instr.F0 ? 1f : 0f;
                                break;
                            default:
                                break;
                        }
                        break;
                    case InstructionType.Nop:
                        break;
                    case InstructionType.Jump:
                        pc = instr.A;
                        break;
                    case InstructionType.ApplyDamage:
                        ctx.bus.Publish(new ApplyDamageMsg(ctx, instr.F0));
                        pc++;
                        break;
                    // float finalDmg = instr.F0 / (1 + (ctx.SourceAttributes.GetAttributeValue(AttributeType.Defense).CurrentValue / 100f));
                    // bool isCritical = false;
                    // if (UnityEngine.Random.value < ctx.SourceAttributes.GetAttributeValue(AttributeType.CritChance).CurrentValue)
                    // {
                    //     finalDmg *= ctx.SourceAttributes.GetAttributeValue(AttributeType.CritDamage).CurrentValue;
                    //     isCritical = true;
                    // }
                    // finalDmg = UnityEngine.Mathf.Max(0, finalDmg);
                    // ctx.TargetAttributes.SetCurrentValue(AttributeType.Health, ctx.TargetAttributes.GetAttributeValue(AttributeType.Health).CurrentValue - finalDmg);


                    default:
                        break;
                }
            }
        }
    }
}