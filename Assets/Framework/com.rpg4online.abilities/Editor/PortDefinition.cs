using UnityEditor.Experimental.GraphView;

namespace com.rpg4online.abilities.tools
{
    /// <summary>
    /// Declares a single port on a node.
    /// Each <see cref="AbilityNodeData"/> subclass returns its own list of these
    /// via <see cref="AbilityNodeData.GetPortDefinitions"/>.
    /// No more hardcoded port keys in the window.
    /// </summary>
    [System.Serializable]
    public struct PortDefinition
    {
        /// <summary> Unique id within this node (e.g. "exec_in", "damage_out", "true", "false"). </summary>
        public string PortId;

        /// <summary> Display label on the port. </summary>
        public string DisplayName;

        /// <summary> Input or Output. </summary>
        public Direction Direction;

        /// <summary> Single or Multi connection. </summary>
        public Port.Capacity Capacity;

        public PortDefinition(string portId, string displayName, Direction direction,
            Port.Capacity capacity = Port.Capacity.Multi)
        {
            PortId = portId;
            DisplayName = displayName;
            Direction = direction;
            Capacity = capacity;
        }

        /// <summary> The key used in portDict: "{nodeId}_{portId}" </summary>
        public string GetKey(string nodeId) => $"{nodeId}_{PortId}";
    }
}
