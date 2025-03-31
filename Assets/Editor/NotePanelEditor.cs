using static UnityEngine.GraphicsBuffer;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(NotePanel))]
public class NotePanelEditor : Editor
{
    private Vector2 scrollPos;

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        NotePanel notePanel = (NotePanel)target;

        if (GUILayout.Button("Create Note"))
        {
            notePanel.CreateNote();
        }

        EditorGUILayout.LabelField("Notes:");

        scrollPos = EditorGUILayout.BeginScrollView(scrollPos, GUILayout.Height(Mathf.Min(notePanel.notes.Count * 25, 125))); // Scroll if more than 5 notes

        for (int i = 0; i < notePanel.notes.Count; i++)
        {
            if (GUILayout.Button(notePanel.notes[i].name))
            {
                notePanel.selectedNote = notePanel.notes[i];
            }
        }

        EditorGUILayout.EndScrollView();

        if (notePanel.selectedNote != null)
        {
            EditorGUILayout.LabelField("Selected Note:");

            GUILayout.BeginHorizontal();
            string newName = EditorGUILayout.TextField(notePanel.selectedNote.name, GUILayout.Width(200));
            if (newName != notePanel.selectedNote.name)
            {
                AssetDatabase.RenameAsset(AssetDatabase.GetAssetPath(notePanel.selectedNote), newName);
                AssetDatabase.SaveAssets();
                notePanel.LoadNotes();
            }

            if (GUILayout.Button("Delete", GUILayout.Width(60)))
            {
                notePanel.DeleteNote(notePanel.selectedNote);
            }
            GUILayout.EndHorizontal();

            notePanel.selectedNote.NoteString = EditorGUILayout.TextArea(notePanel.selectedNote.NoteString, GUILayout.MinHeight(200));
        }

        if (GUI.changed)
        {
            EditorUtility.SetDirty(notePanel);
        }
    }

    private void OnEnable()
    {
        EditorApplication.projectChanged += OnProjectChanged;
    }

    private void OnDisable()
    {
        EditorApplication.projectChanged -= OnProjectChanged;
    }

    private void OnProjectChanged()
    {
        NotePanel notePanel = (NotePanel)target;
        notePanel.LoadNotes();
    }
}
