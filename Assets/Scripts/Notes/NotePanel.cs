using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using UnityEditor.IMGUI.Controls;

public class NotePanel : MonoBehaviour
{
    public List<Note> notes = new List<Note>();
    public Note selectedNote;

    public void LoadNotes()
    {
        notes.Clear();
        string[] assetPaths = Directory.GetFiles("Assets/Notes", "*.asset");

        foreach (string assetPath in assetPaths)
        {
            Note note = AssetDatabase.LoadAssetAtPath<Note>(assetPath);
            if (note != null)
            {
                notes.Add(note);
            }
        }
    }

    public void CreateNote()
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

    public void DeleteNote(Note noteToDelete)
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

    private void OnEnable()
    {
        LoadNotes();
    }
}