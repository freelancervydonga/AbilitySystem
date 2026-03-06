using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace com.rpg4online.attributes.tools
{
    [CustomEditor(typeof(AttributeSet))]
    public class AttributeSetEditor : Editor
    {
        private SerializedProperty m_attributes;
        List<AttributeType> ignoredAttributes = new List<AttributeType>()
        {
          AttributeType.Health,
          AttributeType.Mana
        };
        protected virtual void OnEnable()
        {
            m_attributes = serializedObject.FindProperty("_attributes");
        }
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            string[] attributeTypes = System.Enum.GetNames(typeof(AttributeType)).Where(m => !ignoredAttributes.Contains((AttributeType)Enum.Parse(typeof(AttributeType), m))).ToArray();
            m_attributes.arraySize = attributeTypes.Length;

            for (int i = 0; i < m_attributes.arraySize; i++)
            {
                string attrName = attributeTypes[i];

                SerializedProperty element = m_attributes.GetArrayElementAtIndex(i);
                SerializedProperty propName = element.FindPropertyRelative("BaseValue");
                EditorGUILayout.BeginHorizontal("box");

                if (!attrName.Contains("Chance") && !attrName.Contains("Bonus"))
                {
                    EditorGUILayout.LabelField(attrName, GUILayout.Width(200));
                    EditorGUILayout.PropertyField(propName, GUIContent.none);
                }
                else
                    EditorGUILayout.Slider(propName, 0f, 100f, attrName);

                EditorGUILayout.EndHorizontal();
            }
            serializedObject.ApplyModifiedProperties();
        }
    }
}