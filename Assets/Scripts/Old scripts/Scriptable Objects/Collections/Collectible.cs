using UnityEngine;


//Creates a collectible with its data as a script object

[CreateAssetMenu(fileName = "Collectible", menuName = "Scriptable Objects/Collectible")]
public class Collectible : ScriptableObject
{
    public int number;
    public string collectibleName;
    public Sprite sprite;
    [field: TextArea]
    public string description;
    public bool collected;

}
