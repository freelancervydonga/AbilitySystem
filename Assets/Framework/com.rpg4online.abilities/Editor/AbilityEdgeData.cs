namespace com.rpg4online.abilities.tools
{

    /*
    
    Node A (outputNodeId)          Node B (inputNodeId)
┌─────────────┐               ┌─────────────┐
│         [○]─┼───────────────┼─[○]         │
│  Output Port│     edge      │  Input Port  │
└─────────────┘               └─────────────┘
    
    */
    [System.Serializable]
    public class AbilityEdgeData
    {
        public string outputNodeId;
        public string outputPortId;   // PortDefinition.PortId on the source node
        public string inputNodeId;
        public string inputPortId;    // PortDefinition.PortId on the target node
    }
}