using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    //Takes a Dialogue file from a FamilyData and reproduces it according to input
    private FamilyData familyData;

    private void Start()
    {

    }

    public void LoadFamilyData(FamilyData foundFamilyData)
    {
        familyData = foundFamilyData;
        Debug.Log("FamilyData in player found: " + familyData.collectibleName);
    }

    public void StartDialogue()
    {
        Debug.Log("Dialogue started with" + familyData.collectibleName);

    }
}
