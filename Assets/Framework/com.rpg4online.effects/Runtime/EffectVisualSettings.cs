using System;
using UnityEngine;

namespace com.rpg4online.effects
{
    [Serializable]
    public struct EffectVisualSettings
    {
        public VFXType Type;
        public GameObject Prefab;
        public TransformSettings LocalTransform;
    }
}
