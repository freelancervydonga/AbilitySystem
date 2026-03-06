using System;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

namespace com.rpg4online.abilities.tools
{
    [System.Serializable]
    public class AbilityNodeData
    {
        public string nodeId;
        public string typeName;
        public Vector2 position;
        public List<string> nextNodeIds = new List<string>();

        /// <summary>
        /// Override in subclasses to declare custom ports.
        /// Default: one "Input" + one "Output" (exec flow).
        /// </summary>
        public virtual List<PortDefinition> GetPortDefinitions()
        {
            return new List<PortDefinition>
            {
                new PortDefinition("in",  "Input",  Direction.Input),
                new PortDefinition("out", "Output", Direction.Output),
            };
        }
    }

    // === Flow Nodes ===

    [System.Serializable]
    public class StartNode : AbilityNodeData
    {
        public override List<PortDefinition> GetPortDefinitions() => new()
        {
            new PortDefinition("out", "Output", Direction.Output),
        };
    }

    [System.Serializable]
    public class BranchNode : AbilityNodeData
    {
        public override List<PortDefinition> GetPortDefinitions() => new()
        {
            new PortDefinition("in",    "Input", Direction.Input),
            new PortDefinition("true",  "True",  Direction.Output),
            new PortDefinition("false", "False", Direction.Output),
        };
    }

    [System.Serializable]
    public class WaitNode : AbilityNodeData
    {
        public float duration;
    }

    // === Target Nodes ===
    [Serializable]
    public class TargetingNode : AbilityNodeData
    {
        public override List<PortDefinition> GetPortDefinitions() => new()
        {
            new PortDefinition("in", "Input", Direction.Input),
            new PortDefinition("out", "Output", Direction.Output)
        };
    }

    public class TargetsInRadiusNode : AbilityNodeData
    {
        public float radius;
    }

    public class ClearTargetsNode : AbilityNodeData { }

    // === Combat Nodes ===

    public class DamageNode : AbilityNodeData
    {
        public float multiplier = 1f;
    }

    public class HealNode : AbilityNodeData
    {
        public float multiplier = 1f;
    }

    public class BuffNode : AbilityNodeData
    {
        public string buffName;
        public float duration;
    }

    public class ModifyStatNode : AbilityNodeData
    {
        public string statName;
        public float amount;
    }

    // === Spawn Nodes ===

    public class SpawnProjectileNode : AbilityNodeData
    {
        public string projectilePrefab;
        public float speed;
    }

    public class TeleportNode : AbilityNodeData { }

    // === Visual Nodes ===

    public class PlayAnimationNode : AbilityNodeData { }

    public class SpawnVFXNode : AbilityNodeData
    {
        public string vfxPrefab;
    }

    // === Logic Nodes ===
    [Serializable]
    public class ConditionNode : AbilityNodeData
    {
        public ConditionType conditionType;
        public float threshold;

        public override List<PortDefinition> GetPortDefinitions() => new()
        {
            new PortDefinition("in",    "Input", Direction.Input),
            new PortDefinition("true",  "True",  Direction.Output),
            new PortDefinition("false", "False", Direction.Output),
        };
    }

    

    public class RandomNode : AbilityNodeData
    {
        public override List<PortDefinition> GetPortDefinitions() => new()
        {
            new PortDefinition("in",     "Input",  Direction.Input),
            new PortDefinition("out",    "Output", Direction.Output),
            new PortDefinition("result", "Value",  Direction.Output, Port.Capacity.Multi),
        };
    }

    public class MathNode : AbilityNodeData
    {
        public MathOperation operation;

        public override List<PortDefinition> GetPortDefinitions() => new()
        {
            new PortDefinition("a",   "A",      Direction.Input),
            new PortDefinition("b",   "B",      Direction.Input),
            new PortDefinition("out", "Result", Direction.Output),
        };
    }

    public enum MathOperation
    {
        Add,
        Subtract,
        Multiply,
        Divide,
        Min,
        Max
    }

    public class CompareNode : AbilityNodeData
    {
        public CompareOperation operation;

        public override List<PortDefinition> GetPortDefinitions() => new()
        {
            new PortDefinition("a",     "A",     Direction.Input),
            new PortDefinition("b",     "B",     Direction.Input),
            new PortDefinition("true",  "True",  Direction.Output),
            new PortDefinition("false", "False", Direction.Output),
        };
    }

    public enum CompareOperation
    {
        Equal,
        NotEqual,
        Greater,
        Less,
        GreaterOrEqual,
        LessOrEqual
    }

    public class GetValueNode : AbilityNodeData
    {
        public ValueType valueType;
        public string parameterName;

        public override List<PortDefinition> GetPortDefinitions() => new()
        {
            new PortDefinition("out", "Value", Direction.Output),
        };
    }

    public enum ValueType
    {
        CasterMana,
        CasterHP,
        TargetHP,
        Distance,
        Stat
    }
}