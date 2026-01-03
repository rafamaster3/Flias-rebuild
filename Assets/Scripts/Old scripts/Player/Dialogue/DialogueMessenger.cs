using UnityEngine;

public class DialogueMessenger : MonoBehaviour
{

    private DialogueManager dialogueManager;

    private void Start()
    {
        dialogueManager = FindAnyObjectByType<DialogueManager>();
    }
    public void SendDialogue(FamilyData familyData)
    {
        dialogueManager.LoadFamilyData(familyData);
    }
}
