using com.rpg4online.attributes;
using UnityEngine;
namespace com.rpg4online.effects
{
    public struct EffectExecutionContext
    {
        public readonly AttributeSet SourceAttributes;
        public readonly AttributeSet TargetAttributes;
        public Vector3 HitResult;
        public bool IsCritical;
    }
}
