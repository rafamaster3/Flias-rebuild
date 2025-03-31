using UnityEngine;

[CreateAssetMenu(fileName = "Note", menuName = "Scriptable Objects/Note")]
public class Note : ScriptableObject
{
    public int num;

    [TextArea(5,20)]
    public string NoteString;
}
