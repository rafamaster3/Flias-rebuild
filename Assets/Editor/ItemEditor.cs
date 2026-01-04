using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Item), true)]
public class ItemEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        Item item = (Item)target;

        EditorGUILayout.Space(10);

        GUIStyle warningStyle = new GUIStyle(GUI.skin.label);
        warningStyle.normal.textColor = Color.yellow;
        EditorGUILayout.LabelField("⚠ Regenerating the ID will break save files.", warningStyle);

        if (GUILayout.Button("Regenerate ID"))
        {
            bool confirm = EditorUtility.DisplayDialog(
                "Regenerate Item ID?",
                $"Are you sure you want to regenerate the ID for '{item.name}'?\n\n" +
                "This will break any save files or references that use the old ID.",
                "Yes, regenerate",
                "Cancel"
            );

            if (confirm)
            {
                item.RegenerateID();
            }
        }
    }
}