using UnityEditor;

namespace com.rpg4online.effects.tools
{
    [CustomEditor(typeof(BaseEffectData))]
    public class BaseEffectDataEditor : Editor
    {
        // private SerializedProperty m_attributes;
        protected virtual void OnEnable()
        {
            // m_attributes = serializedObject.FindProperty("_attributes");
        }
        public override void OnInspectorGUI()
        {
            // DrawDefaultInspector();
            // serializedObject.Update();
            // serializedObject.ApplyModifiedProperties();
        }
    }

}