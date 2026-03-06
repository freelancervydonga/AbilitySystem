using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace com.rpg4online.abilities.tools
{
    public class AbilityGraphWindow : EditorWindow
    {
        private AbilityGraph graph;
        private AbilityGraphView graphView;
        private Dictionary<string, Node> nodeDict = new();
        private Dictionary<string, Port> portDict = new();

        [MenuItem("Window/Ability Graph")]
        static void ShowWindow()
        {
            var window = GetWindow<AbilityGraphWindow>();
            window.titleContent = new GUIContent("Ability Graph");
        }

        private void CreateGUI()
        {
            // Toolbar
            var toolbar = new VisualElement();
            toolbar.style.flexDirection = FlexDirection.Row;
            toolbar.style.paddingBottom = 4;
            toolbar.style.paddingLeft = 8;
            toolbar.style.paddingRight = 8;
            toolbar.style.paddingTop = 4;
            rootVisualElement.Add(toolbar);

            var graphField = new ObjectField("Graph") { objectType = typeof(AbilityGraph) };
            graphField.style.flexGrow = 1;
            graphField.RegisterValueChangedCallback(evt =>
            {
                var newGraph = evt.newValue as AbilityGraph;
                if (newGraph != null)
                    LoadGraph(newGraph);
                else
                    UnloadGraph();
            });
            toolbar.Add(graphField);

            // var saveButton = new Button(SaveGraph) { text = "Save" };
            var compileBtn = new Button(CompileGraph) { text = "Compile" };
            // toolbar.Add(saveButton);
            toolbar.Add(compileBtn);

            // Graph view
            graphView = new AbilityGraphView();
            graphView.OnNodeAdded = OnNodeAdded;
            graphView.OnNodeRemoved = OnNodeRemoved;
            graphView.OnNodeMoved = OnNodeMoved;
            graphView.OnEdgeCreated = OnEdgeCreated;
            graphView.OnEdgeRemoved = OnEdgeRemoved;
            rootVisualElement.Add(graphView);
        }

        // ── Graph loading ──

        public void LoadGraph(AbilityGraph graph)
        {
            UnloadGraph();
            this.graph = graph;
            titleContent = new GUIContent($"Ability Graph - {graph.name}");
            CreateViewFromModel();
        }

        private void UnloadGraph()
        {
            graphView.ClearGraph();
            nodeDict.Clear();
            portDict.Clear();
            graph = null;
            titleContent = new GUIContent("Ability Graph");
        }

        private void CreateViewFromModel()
        {
            foreach (var nodeData in graph.nodes)
            {
                var view = CreateNodeView(nodeData);
                if (view != null)
                    graphView.AddElement(view);
            }

            foreach (var edgeData in graph.edges)
            {
                ConnectEdgeView(edgeData);
            }
        }

        // ── Callbacks from GraphView ──

        private void OnNodeAdded(AbilityNodeData nodeData)
        {
            if (graph == null) return;

            graph.nodes.Add(nodeData);
            var view = CreateNodeView(nodeData);
            if (view != null)
                graphView.AddElement(view);
            MarkDirty();
        }

        private void OnNodeRemoved(AbilityNodeData nodeData)
        {
            if (graph == null) return;

            var id = nodeData.nodeId;

            // Find the actual node data to clean up its port keys
            var existing = graph.nodes.FirstOrDefault(n => n.nodeId == id);
            if (existing != null)
            {
                foreach (var def in existing.GetPortDefinitions())
                    portDict.Remove(def.GetKey(id));
            }

            graph.nodes.RemoveAll(n => n.nodeId == id);
            graph.edges.RemoveAll(e => e.outputNodeId == id || e.inputNodeId == id);
            nodeDict.Remove(id);
            MarkDirty();
        }

        private void OnNodeMoved(AbilityNodeData nodeData)
        {
            if (graph == null) return;

            var existing = graph.nodes.FirstOrDefault(n => n.nodeId == nodeData.nodeId);
            if (existing != null)
            {
                existing.position = nodeData.position;
                MarkDirty();
            }
        }

        private void OnEdgeCreated(AbilityEdgeData edgeData)
        {
            if (graph == null) return;

            graph.edges.Add(edgeData);
            RebuildNextNodeIds();
            MarkDirty();
        }

        private void OnEdgeRemoved(AbilityEdgeData edgeData)
        {
            if (graph == null) return;

            graph.edges.RemoveAll(e =>
                e.outputNodeId == edgeData.outputNodeId &&
                e.outputPortId == edgeData.outputPortId &&
                e.inputNodeId == edgeData.inputNodeId &&
                e.inputPortId == edgeData.inputPortId);
            RebuildNextNodeIds();
            MarkDirty();
        }

        /// <summary>
        /// Rebuild every node's nextNodeIds from the edge list.
        /// Called after any edge add/remove so the field stays in sync.
        /// </summary>
        private void RebuildNextNodeIds()
        {
            foreach (var node in graph.nodes)
                node.nextNodeIds.Clear();

            var nodeMap = graph.nodes.ToDictionary(n => n.nodeId);
            foreach (var edge in graph.edges)
            {
                bool srcValid = nodeMap.TryGetValue(edge.outputNodeId, out var srcNode);
                bool destValid = nodeMap.ContainsKey(edge.inputNodeId);
                if (srcValid && destValid && !srcNode.nextNodeIds.Contains(edge.inputNodeId))
                    srcNode.nextNodeIds.Add(edge.inputNodeId);
            }
        }

        // ── View creation helpers ──

        private Node CreateNodeView(AbilityNodeData nodeData)
        {
            var node = new Node
            {
                title = nodeData.typeName,
                viewDataKey = nodeData.nodeId
            };

            node.SetPosition(new Rect(nodeData.position, Vector2.zero));

            // ── Dynamic ports from PortDefinitions ──
            var portDefs = nodeData.GetPortDefinitions();
            foreach (var def in portDefs)
            {
                var port = Port.Create<Edge>(Orientation.Horizontal, def.Direction, def.Capacity, typeof(bool));
                port.portName = def.DisplayName;
                port.viewDataKey = def.PortId;  // store portId for edge lookup

                if (def.Direction == Direction.Output)
                    node.outputContainer.Add(port);
                else
                    node.inputContainer.Add(port);

                portDict[def.GetKey(nodeData.nodeId)] = port;
            }

            // ── Reflection-based field editors ──
            var fields = nodeData.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            foreach (var field in fields)
            {
                if (field.FieldType == typeof(float))
                {
                    var floatField = new FloatField(field.Name) { value = (float)field.GetValue(nodeData) };
                    floatField.RegisterValueChangedCallback(evt =>
                    {
                        field.SetValue(nodeData, evt.newValue);
                        MarkDirty();
                    });
                    node.extensionContainer.Add(floatField);
                }
                else if (field.FieldType == typeof(string))
                {
                    var textField = new TextField(field.Name) { value = (string)field.GetValue(nodeData) ?? "" };
                    textField.RegisterValueChangedCallback(evt =>
                    {
                        field.SetValue(nodeData, evt.newValue);
                        MarkDirty();
                    });
                    node.extensionContainer.Add(textField);
                }
                else if (field.FieldType.IsEnum)
                {
                    var enumField = new EnumField(field.Name, (Enum)field.GetValue(nodeData));
                    enumField.RegisterValueChangedCallback(evt =>
                    {
                        field.SetValue(nodeData, evt.newValue);
                        MarkDirty();
                    });
                    node.extensionContainer.Add(enumField);
                }
            }

            node.RefreshExpandedState();
            node.RefreshPorts();

            nodeDict[nodeData.nodeId] = node;
            return node;
        }

        private void ConnectEdgeView(AbilityEdgeData edgeData)
        {
            var outKey = $"{edgeData.outputNodeId}_{edgeData.outputPortId}";
            var inKey = $"{edgeData.inputNodeId}_{edgeData.inputPortId}";

            if (!portDict.TryGetValue(outKey, out var outputPort) ||
                !portDict.TryGetValue(inKey, out var inputPort))
                return;

            var edge = outputPort.ConnectTo(inputPort);
            graphView.AddElement(edge);
        }

        // ── Persistence ──

        private void SaveGraph()
        {
            if (graph == null) return;
            EditorUtility.SetDirty(graph);
            AssetDatabase.SaveAssets();
        }

        private void CompileGraph()
        {
            if (graph == null) return;

            try
            {
                List<Instruction> instructions = new List<Instruction>();
                StartNode start = FindStartNode();
                CompileNode(start, instructions);

                instructions.Add(new Instruction
                {
                    Op = InstructionType.EndAbility
                });

                var instrArray = instructions.ToArray();

                AbilityExecutionPlan plan = new AbilityExecutionPlan
                {
                    Instructions = instrArray,
                    LocalVariableCount = ComputeLocalVariableCount(instrArray),
                    MaxStackDepth = ComputeMaxStackDepth(instrArray)
                };

                string json = JsonUtility.ToJson(plan, true);

                var graphPath = AssetDatabase.GetAssetPath(graph);
                var dir = System.IO.Path.GetDirectoryName(graphPath);
                var jsonPath = System.IO.Path.Combine(dir, graph.name + "_plan.json");
                System.IO.File.WriteAllText(jsonPath, json);
                AssetDatabase.Refresh();

                Debug.Log($"[AbilityGraph] Compiled '{graph.name}' → {instrArray.Length} instructions " +
                          $"(vars={plan.LocalVariableCount}, stack={plan.MaxStackDepth}) → {jsonPath}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[AbilityGraph] Compile failed: {ex.Message}");
            }
        }

        private int ComputeLocalVariableCount(Instruction[] instructions)
        {
            int count = 0;
            for (int i = 0; i < instructions.Length; i++)
            {
                if (instructions[i].Op == InstructionType.SetVariable)
                    count = Math.Max(count, instructions[i].A + 1);
            }
            return count;
        }

        private int ComputeMaxStackDepth(Instruction[] instructions)
        {
            int depth = 0, max = 0;
            for (int i = 0; i < instructions.Length; i++)
            {
                depth += GetStackEffect(instructions[i].Op);
                if (depth > max) max = depth;
            }
            return max;
        }

        private int GetStackEffect(InstructionType op) => op switch
        {
            InstructionType.PushConstant => +1,
            InstructionType.RandomRange  => +1,
            InstructionType.SetVariable  => -1,
            InstructionType.Add          => -1,  // pop 2, push 1
            InstructionType.Compare      => -1,  // pop 2, push 1
            InstructionType.JumpIfTrue   => -1,
            InstructionType.JumpIfFalse  => -1,
            _ => 0
        };
        
        private void CompileNode(AbilityNodeData node, List<Instruction> instructions)
        {

            switch (node)
            {
                case ConditionNode cond:
                    instructions.Add(new Instruction
                    {
                        Op = InstructionType.Compare,
                        A = (int)cond.conditionType,
                        F0 = cond.threshold
                    });
                    break;

                case BranchNode branch:
                    CompileBranch(branch, instructions);
                    return;

                case DamageNode dmg:
                    instructions.Add(new Instruction
                    {
                        Op = InstructionType.ApplyDamage,
                        F0 = dmg.multiplier
                    });
                    break;
            }
            for (int i = 0; i < node.nextNodeIds.Count; i++)
            {
                var nextNodeId = node.nextNodeIds[i];
                var nextNode = graph.nodes.FirstOrDefault(n => n.nodeId == nextNodeId);
                if (nextNode != null)
                {
                    CompileNode(nextNode, instructions);
                }
            }
        }

        private void CompileBranch(BranchNode branch, List<Instruction> instructions)
        {
            int jumpFalseIndex = instructions.Count;
            instructions.Add(new Instruction { Op = InstructionType.JumpIfFalse, A = -1 }); // placeholder
            var trueNode = GetOuputNode(branch, "true");
            if(trueNode != null)
                CompileNode(trueNode, instructions);
            int jumpEndIndex = instructions.Count;
            instructions.Add(new Instruction { Op = InstructionType.Jump, A = -1 }); // placeholder
            int falseIndex = instructions.Count;
            var falseNode = GetOuputNode(branch, "false");
            if(falseNode != null)
                CompileNode(falseNode, instructions);
            int endIndex = instructions.Count;
            instructions[jumpFalseIndex] = new Instruction { Op = InstructionType.JumpIfFalse, A = falseIndex };
            instructions[jumpEndIndex] = new Instruction { Op = InstructionType.Jump, A = endIndex };
        }

        AbilityNodeData GetOuputNode(BranchNode branch, string portId)
        {
            var edge = graph.edges.Find(e => e.outputNodeId == branch.nodeId && e.outputPortId == portId);
            if (edge != null)
            {
                var node = graph.nodes.FirstOrDefault(n => n.nodeId == edge.inputNodeId);
                if (node != null)
                    return node;
            }
            return null;
        }

        private StartNode FindStartNode()
        {
            foreach (var node in graph.nodes)
            {
                if (node is StartNode start)
                    return start;
            }

            throw new Exception("No StartNode found in graph");
        }

        private void MarkDirty()
        {
            if (graph != null)
                EditorUtility.SetDirty(graph);
        }
    }
}