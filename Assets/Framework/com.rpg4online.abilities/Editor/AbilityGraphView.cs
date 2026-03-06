using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace com.rpg4online.abilities.tools
{
    public class AbilityGraphView : GraphView
    {
        public Action<AbilityNodeData> OnNodeAdded;
        public Action<AbilityNodeData> OnNodeRemoved;
        public Action<AbilityNodeData> OnNodeMoved;
        public Action<AbilityEdgeData> OnEdgeCreated;
        public Action<AbilityEdgeData> OnEdgeRemoved;

        public AbilityGraphView()
        {
            SetupZoom(ContentZoomer.DefaultMinScale, ContentZoomer.DefaultMaxScale);
            this.AddManipulator(new ContentDragger());
            this.AddManipulator(new SelectionDragger());
            this.AddManipulator(new RectangleSelector());

            style.flexGrow = 1;

            var grid = new GridBackground();
            Insert(0, grid);
            grid.StretchToParentSize();

            graphViewChanged = OnGraphViewChanged;
        }

        private Vector2 GetScreenOffset()
        {
            return worldBound.position;
        }

        public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
        {
            return ports.Where(p => p.direction != startPort.direction && p.node != startPort.node).ToList();
        }

        private GraphViewChange OnGraphViewChanged(GraphViewChange change)
        {
            if (change.movedElements != null)
            {
                foreach (var element in change.movedElements)
                {
                    if (element is Node node)
                    {
                        OnNodeMoved?.Invoke(new AbilityNodeData
                        {
                            nodeId = node.viewDataKey,
                            position = node.GetPosition().position
                        });
                    }
                }
            }

            if (change.edgesToCreate != null)
            {
                foreach (var edge in change.edgesToCreate)
                {
                    OnEdgeCreated?.Invoke(new AbilityEdgeData
                    {
                        outputNodeId = edge.output.node.viewDataKey,
                        outputPortId = edge.output.viewDataKey,
                        inputNodeId = edge.input.node.viewDataKey,
                        inputPortId = edge.input.viewDataKey
                    });
                }
            }

            if (change.elementsToRemove != null)
            {
                foreach (var element in change.elementsToRemove)
                {
                    if (element is Node node)
                    {
                        OnNodeRemoved?.Invoke(new AbilityNodeData { nodeId = node.viewDataKey });
                    }
                    else if (element is Edge edge)
                    {
                        OnEdgeRemoved?.Invoke(new AbilityEdgeData
                        {
                            outputNodeId = edge.output.node.viewDataKey,
                            outputPortId = edge.output.viewDataKey,
                            inputNodeId = edge.input.node.viewDataKey,
                            inputPortId = edge.input.viewDataKey
                        });
                    }
                }
            }

            return change;
        }

        internal void ClearGraph()
        {
            graphElements.ForEach(ele => RemoveElement(ele));
        }

        public override void BuildContextualMenu(ContextualMenuPopulateEvent evt)
        {
            base.BuildContextualMenu(evt);

            Vector2 mousePos = this.ChangeCoordinatesTo(contentViewContainer, evt.localMousePosition);
            evt.menu.AppendAction("Add Node/Flow/Start", dropAction =>
            {
                OnNodeAdded?.Invoke(new StartNode()
                {
                    nodeId = Guid.NewGuid().ToString(),
                    typeName = "Start",
                    position = mousePos
                });
            });
            evt.menu.AppendAction("Add Node/Flow/Branch", dropAction =>
            {
                OnNodeAdded?.Invoke(new BranchNode()
                {
                    nodeId = Guid.NewGuid().ToString(),
                    typeName = "Branch",
                    position = mousePos
                });
            });
            evt.menu.AppendAction("Add Node/Flow/Wait", dropAction =>
            {
                OnNodeAdded?.Invoke(new WaitNode()
                {
                    nodeId = Guid.NewGuid().ToString(),
                    typeName = "Wait",
                    position = mousePos,
                    duration = 0f
                });
            });
            evt.menu.AppendAction("Add Node/Target/Target", dropAction =>
            {
                OnNodeAdded?.Invoke(new TargetingNode()
                {
                    nodeId = Guid.NewGuid().ToString(),
                    typeName = "Target",
                    position = mousePos
                });
            });
            evt.menu.AppendAction("Add Node/Logic/Condition", dropAction =>
            {
                OnNodeAdded?.Invoke(new ConditionNode()
                {
                    nodeId = Guid.NewGuid().ToString(),
                    typeName = "Condition",
                    position = mousePos,
                    conditionType = ConditionType.HasStatus,
                    threshold = 0f
                });
            });
        }

        private void CreateNode(Type nodeType, Vector2 position)
        {
            var nodeData = new AbilityNodeData
            {
                nodeId = Guid.NewGuid().ToString(),
                typeName = nodeType.Name,
                position = position
            };
            OnNodeAdded?.Invoke(nodeData);
        }
    }
}