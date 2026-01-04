using Ink.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class DialogueManager : MonoBehaviour
{
    [SerializeField] GameObject dialogueUI;
    [SerializeField] TextMeshProUGUI dialogueTextDisplay;
    [SerializeField] RectTransform dialogueScrollContent;
    [SerializeField] RectTransform buttonsScrollContent;
    [SerializeField] Button buttonPrefab;
    //Takes a Dialogue file from a FamilyData and reproduces it according to input
    FamilyData familyData;
    TextAsset dialogue;
    Story story;
    bool activeChoices = false;

    

    private void Start()
    {         
        dialogueUI?.SetActive(false);

        if (dialogueTextDisplay)
            dialogueTextDisplay.text = "";

    }

    public void LoadFamilyData(FamilyData foundFamilyData)
    {
        familyData = foundFamilyData;
        Debug.Log("FamilyData in player found: " + familyData.itemName);
        dialogue = familyData.Dialogue;
        story = new Story(dialogue.text);
    }

    public void ContinueStory()
    {
        dialogueUI?.gameObject.SetActive(true);

        Debug.Log("Dialogue started with" + familyData.itemName);
        if (story.canContinue)
        {
            story.Continue();
            dialogueTextDisplay.text = story.currentText;
            activeChoices = false;
        }
        if (story.currentChoices.Count > 0 && !activeChoices)
        {
            CreateChoiceButtons(story.currentChoices);
            activeChoices = true;
        }
    }
    void CreateChoiceButtons(List<Choice> choices)
    {
        Debug.Log("enterCreateCHoice");
        foreach (Choice choice in choices)
        {
            Button button = Instantiate(buttonPrefab,buttonsScrollContent.transform);
            if (button.GetComponentInChildren<TextMeshProUGUI>())
                button.GetComponentInChildren<TextMeshProUGUI>().text = choice.text;

            button.onClick.AddListener(delegate { ChooseStoryChoice(choice); });
        }
    }
    public void ChooseStoryChoice(Choice choice)
    {
        story.ChooseChoiceIndex(choice.index);
        ContinueStory();
    }
   public void CloseDialogue()
    {
        dialogueTextDisplay.text = "";
        dialogueUI?.gameObject.SetActive(false);
    }
}
