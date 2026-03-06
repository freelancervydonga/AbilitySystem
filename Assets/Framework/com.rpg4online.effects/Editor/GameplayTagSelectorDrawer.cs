using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace com.rpg4online.effects.tools
{
    [CustomPropertyDrawer(typeof(GameplayTagSelectorAttribute))]
    public class GameplayTagSelectorDrawer : PropertyDrawer
    {
        private void SetFlag(int tagIndex, SerializedProperty property, SerializedProperty chunksProp, Func<int, uint, uint> setter)
        {
            int chunkIdx = tagIndex >> 5;
            int bitIdx = tagIndex & 31;
            if (chunksProp.arraySize <= chunkIdx)
            {
                chunksProp.arraySize = chunkIdx + 1;
            }
            SerializedProperty element = chunksProp.GetArrayElementAtIndex(chunkIdx);
            uint currentVal = (uint)element.longValue;

            element.longValue = setter.Invoke(bitIdx, currentVal);
            property.serializedObject.ApplyModifiedProperties();
        }
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            SerializedProperty chunksProp = property.FindPropertyRelative("_chunks");

            position = EditorGUI.PrefixLabel(position, new GUIContent(label));

            FieldInfo[] fields = typeof(GameplayTags).GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);
            string fieldName;
            int chunkIdx;
            int bitIdx;
            SerializedProperty element;
            uint currentVal;
            bool on;
            string dropLabel = "";
            bool everything = true;
            bool nothing = true;
            int tagIndex;
            for (int i = 0; i < fields.Length; i++)
            {
                fieldName = fields[i].Name;
                tagIndex = (int)fields[i].GetRawConstantValue();
                chunkIdx = tagIndex >> 5;
                bitIdx = tagIndex & 31;
                if (chunksProp.arraySize <= chunkIdx)
                {
                    chunksProp.arraySize = chunkIdx + 1;
                }
                element = chunksProp.GetArrayElementAtIndex(chunkIdx);
                currentVal = (uint)element.longValue;
                on = (currentVal & (1u << bitIdx)) != 0;
                if (on)
                {
                    if (dropLabel != "")
                    {
                        dropLabel = $"{dropLabel},{fieldName}";
                    }
                    else
                    {
                        dropLabel = fieldName;
                    }
                    nothing = false;
                }
                else
                {
                    everything = false;
                }
            }

            GUIContent dropContent = new GUIContent(dropLabel);
            if (everything)
                dropContent = new GUIContent("Everything");
            else if (nothing)
                dropContent = new GUIContent("Nothing");
            else
            {
                GUIStyle miniPullDown = EditorStyles.miniPullDown;
                float preferredWidth = miniPullDown.CalcSize(dropContent).x;
                if (preferredWidth > position.width)
                {
                    dropContent = new GUIContent("Mixed...");
                }
            }

            if (EditorGUI.DropdownButton(position, dropContent, FocusType.Keyboard))
            {
                GenericMenu menu = new GenericMenu();
                menu.AddItem(new GUIContent("Nothing"), nothing, () =>
                {
                    for (int i = 0; i < fields.Length; i++)
                    {
                        tagIndex = (int)fields[i].GetRawConstantValue();
                        element = chunksProp.GetArrayElementAtIndex(tagIndex >> 5);
                        element.longValue = 0;
                        property.serializedObject.ApplyModifiedProperties();
                    }
                });

                menu.AddItem(new GUIContent("Everything"), everything, () =>
                {
                    for (int i = 0; i < fields.Length; i++)
                    {
                        tagIndex = (int)fields[i].GetRawConstantValue();
                        SetFlag(tagIndex, property, chunksProp, (int bitIdx, uint currentVal) =>
                        {
                            return currentVal |= (1u << bitIdx);
                        });
                    }
                });
                for (int i = 0; i < fields.Length; i++)
                {
                    fieldName = fields[i].Name;
                    tagIndex = (int)fields[i].GetRawConstantValue();
                    chunkIdx = tagIndex >> 5;
                    bitIdx = tagIndex & 31;
                    element = chunksProp.GetArrayElementAtIndex(chunkIdx);
                    currentVal = (uint)element.longValue;
                    on = (currentVal & (1u << bitIdx)) != 0;
                    menu.AddItem(new GUIContent(fieldName), on, (object userData) =>
                    {
                        tagIndex = (int)userData;
                        SetFlag(tagIndex, property, chunksProp, (int bitIdx, uint currentVal) =>
                        {
                            return currentVal ^= (1u << bitIdx);
                        });
                    }, tagIndex);
                }

                menu.DropDown(position);
            }
        }
    }

}