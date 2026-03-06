using System;
using com.rpg4online.attributes;
using UnityEngine;
namespace com.rpg4online.effects
{
    [CreateAssetMenu(fileName = "NewDamageEffectData", menuName = "RPG/EffectData/Damage")]
    public class DamageEffectData : BaseEffectData
    {
        public float BaseDamage;
        public DamageType Type = DamageType.Pure;
        public override void Execute(EffectExecutionContext context)
        {
            AttributeSet targetAttr = context.TargetAttributes;
            targetAttr.SetCurrentValue(AttributeType.Health, targetAttr.GetAttributeValue(AttributeType.Health).CurrentValue - CalculateFinalDamage(context.SourceAttributes, ref context));
            VFXManager.Instance.PlayEffect(VFXType.Cast, context.HitResult, Quaternion.identity);
        }

        private float CalculateFinalDamage(AttributeSet source, ref EffectExecutionContext context)
        {
            float dmg = this.BaseDamage + source.GetAttributeValue(AttributeType.AttackPower).CurrentValue;
            if (this.Type == DamageType.Magical)
                dmg *= 1f + source.GetAttributeValue(AttributeType.MagicBonus).CurrentValue;

            float finalDmg = dmg / (1 + (source.GetAttributeValue(AttributeType.Defense).CurrentValue / 100f));
            if (UnityEngine.Random.value < source.GetAttributeValue(AttributeType.CritChance).CurrentValue)
            {
                finalDmg *= source.GetAttributeValue(AttributeType.CritDamage).CurrentValue;
                context.IsCritical = true;
            }
            return Mathf.Max(0, finalDmg);
        }
    }
}
