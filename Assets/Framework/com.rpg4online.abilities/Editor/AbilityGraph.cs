using System.Collections.Generic;
using UnityEngine;

namespace com.rpg4online.abilities.tools
{
    [CreateAssetMenu(menuName = "RPG/Ability Graph")]
    public class AbilityGraph : ScriptableObject
    {
        [SerializeReference]
        public List<AbilityNodeData> nodes = new();
        public List<AbilityEdgeData> edges = new();
    }
}