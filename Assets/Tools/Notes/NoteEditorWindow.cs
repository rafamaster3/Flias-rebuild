using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;

public class NoteEditorWindow : EditorWindow
{
    public List<Note> notes = new List<Note>();
    public Note selectedNote;
    private Vector2 scrollPos;

    [MenuItem("Window/Note Editor")]
    public static void ShowWindow()
    {
        GetWindow<NoteEditorWindow>("Note Editor");
    }

    private void OnEnable()
    {
        LoadNotes();
        EditorApplication.projectChanged += OnProjectChanged;
    }

    private void OnDisable()
    {
        EditorApplication.projectChanged -= OnProjectChanged;
    }

    private void OnProjectChanged()
    {
        LoadNotes();
    }

    private void LoadNotes()
    {
        notes.Clear();
        string[] assetPaths = Directory.GetFiles("Assets/Components/Notes", "*.asset");

        foreach (string assetPath in assetPaths)
        {
            Note note = AssetDatabase.LoadAssetAtPath<Note>(assetPath);
            if (note != null)
            {
                notes.Add(note);
            }
        }
    }

    private void CreateNote()
    {
        string noteName = "New Note";
        int noteIndex = 1;
        while (File.Exists("Assets/Notes/" + noteName + ".asset"))
        {
            noteName = "New Note (" + noteIndex + ")";
            noteIndex++;
        }

        Note newNote = ScriptableObject.CreateInstance<Note>();
        newNote.NoteString = "New Note Text";
        notes.Add(newNote);
        AssetDatabase.CreateAsset(newNote, "Assets/Notes/" + noteName + ".asset");
        AssetDatabase.SaveAssets();
        LoadNotes();
    }

    private void DeleteNote(Note noteToDelete)
    {
        if (noteToDelete == null) return;
        if (EditorUtility.DisplayDialog("Delete Note", "Are you sure you want to delete " + noteToDelete.name + "?", "Delete", "Cancel"))
        {
            string assetPath = AssetDatabase.GetAssetPath(noteToDelete);
            AssetDatabase.DeleteAsset(assetPath);
            AssetDatabase.SaveAssets();
            LoadNotes();
        }
    }

    private void OnGUI()
    {
        if (GUILayout.Button("Create Note"))
        {
            CreateNote();
        }

        EditorGUILayout.LabelField("Notes:");

        scrollPos = EditorGUILayout.BeginScrollView(scrollPos, GUILayout.Height(Mathf.Min(notes.Count * 25, 75)));

        for (int i = 0; i < notes.Count; i++)
        {
            if (GUILayout.Button(notes[i].name))
            {
                selectedNote = notes[i];
            }
        }

        EditorGUILayout.EndScrollView();

        if (selectedNote != null)
        {
            EditorGUILayout.LabelField("Selected Note:");

            GUILayout.BeginHorizontal();
            string newName = EditorGUILayout.TextField(selectedNote.name, GUILayout.Width(200));
            if (newName != selectedNote.name)
            {
                AssetDatabase.RenameAsset(AssetDatabase.GetAssetPath(selectedNote), newName);
                AssetDatabase.SaveAssets();
                LoadNotes();
            }

            if (GUILayout.Button("Delete", GUILayout.Width(60)))
            {
                DeleteNote(selectedNote);
            }
            GUILayout.EndHorizontal();

            selectedNote.NoteString = EditorGUILayout.TextArea(selectedNote.NoteString, GUILayout.MinHeight(200));
        }

        if (GUI.changed)
        {
            EditorUtility.SetDirty(this);
        }
    }
}