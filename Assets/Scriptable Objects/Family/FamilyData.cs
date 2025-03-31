using Unity.Properties;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "FamilyData", menuName = "Scriptable Objects/FamilyData")]
public class FamilyData : ScriptableObject
{
    public Sprite photo;
    public Sprite sprite;
    public string familyName;
    public Animation animation;

}
