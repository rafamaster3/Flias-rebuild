using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(ItemDatabase))]
public class ItemDatabaseEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        ItemDatabase db = (ItemDatabase)target;

        EditorGUILayout.Space(15);
        EditorGUILayout.LabelField("Backup Tools", EditorStyles.boldLabel);

        EditorGUILayout.HelpBox(
            "Creates a backup file listing all items and their IDs.\n" +
            "Backups are stored in: /ItemDatabaseBackups (next to your Assets folder).",
            MessageType.Info
        );

        if (GUILayout.Button("Create Item Database Backup"))
        {
            db.ExportBackup();
        }
    }
}