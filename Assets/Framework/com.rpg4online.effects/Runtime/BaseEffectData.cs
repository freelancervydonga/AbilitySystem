using System;
using System.Collections.Generic;
using com.rpg4online.attributes;
using UnityEngine;
namespace com.rpg4online.effects
{
    public abstract class BaseEffectData : ScriptableObject
    {
        public string EffectID = Guid.NewGuid().ToString();
        public EffectDurationType DurationType = EffectDurationType.Instant;
        public float Duration = 0.0f;
        public float Period = 0.0f;
        [GameplayTagSelector] public GameplayTagContainer AssetTags = new GameplayTagContainer();
        public List<EffectVisualSettings> Visuals = new List<EffectVisualSettings>();
        public abstract void Execute(EffectExecutionContext context);
        // public virtual bool CanApply(Entity target)
        // {
        //     if (target.GetAttributeSet().GetAttributeValue(AttributeType.Health).CurrentValue <= 0)
        //         return false;
        //     return true;
        // }
    }
}
