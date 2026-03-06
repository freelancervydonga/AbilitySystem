using System.Collections.Generic;
using UnityEngine;
namespace com.rpg4online.attributes
{
    [CreateAssetMenu(fileName = "NewAttributeSet", menuName = "RPG/Attributes")]
    public class AttributeSet : ScriptableObject
    {
        public AttributeValue[] _attributes;
        public System.Action<AttributeType, float> OnValueChanged;
        private List<AttributeModifier> _activeModifiers;

        float PreAttributeChange(AttributeType type, float newValue)
        {
            switch (type)
            {
                case AttributeType.Health:
                    return Mathf.Clamp(newValue, 0, _attributes[(int)AttributeType.MaxHealth].CurrentValue);
                case AttributeType.Mana:
                    return Mathf.Clamp(newValue, 0, _attributes[(int)AttributeType.MaxMana].CurrentValue);
                case AttributeType.MoveSpeed:
                    return Mathf.Max(0, newValue);
                default:
                    return newValue;
            }
        }
        public void SetCurrentValue(AttributeType type, float newValue)
        {
            AttributeValue attributeValue = _attributes[(int)type];
            float clampedValue = PreAttributeChange(type, newValue);
            attributeValue.CurrentValue = clampedValue;
            OnValueChanged?.Invoke(type, clampedValue);
        }
        public void RefreshAttribute(AttributeType type)
        {
            float baseVal = _attributes[(int)type].BaseValue;
            float sumFlat = 0.0f, sumPer = 0.0f;
            for (int i = 0; i < _activeModifiers.Count; i++)
            {
                var mod = _activeModifiers[i];
                if (mod.ModifierType == ModifierType.Flat)
                    sumFlat += mod.Value;
                else
                    sumPer += mod.Value;
            }
            SetCurrentValue(type, (baseVal + sumFlat) * (1.0f + sumPer));
        }
        public void AddModifier(AttributeModifier mod)
        {
            _activeModifiers.Add(mod);
            RefreshAttribute(mod.TargetAttribute);
        }
        public void RemoveModifier(AttributeModifier mod)
        {
            if (_activeModifiers.Remove(mod))
                RefreshAttribute(mod.TargetAttribute);
        }
        public AttributeValue GetAttributeValue(AttributeType type)
        {
            int index = (int)type;
            if (index < 0 || index >= _attributes.Length)
            {
                Debug.LogError($"[AttributeSet] Attribute type {type} not found in array!");
                return default;
            }
            return _attributes[index];
        }

        public void CreateRuntimeInstance(ref AttributeSetRuntime runtimeInstance)
        {
            runtimeInstance._attributes = new AttributeValue[_attributes.Length];
            for (int i = 0; i < _attributes.Length; i++)
            {
                runtimeInstance._attributes[i] = new AttributeValue
                {
                    BaseValue = _attributes[i].BaseValue,
                    CurrentValue = _attributes[i].CurrentValue
                };
            }
        }
    }
}
