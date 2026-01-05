using Ink.Runtime;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    [SerializeField] GameObject dialogueUI;
    [SerializeField] TextMeshProUGUI dialogueTextDisplay;
    [SerializeField] RectTransform dialogueScrollContent;
    [SerializeField] RectTransform buttonsScrollContent;
    [SerializeField] Button buttonPrefab;
    [SerializeField] bool buttonsInSameContainer;
    //Takes a Dialogue file from a FamilyData and reproduces it according to input
    FamilyData _familyData;
    TextAsset dialogue;
    Story story;
    List<Button> activeButtons = new List<Button>();
    bool activeChoices = false;
    RectTransform content;




    private void Start()
    {         
        dialogueUI?.SetActive(false);

        if (dialogueTextDisplay)
            dialogueTextDisplay.text = "";

        content = buttonsInSameContainer ? dialogueScrollContent : buttonsScrollContent;
    }
    public void DialogueInteraction( FamilyData familyData )
    {
        if (familyData != _familyData)
        {
            _familyData = familyData;
            LoadFamilyData( familyData );
        }
        ContinueStory();
    }

    public void LoadFamilyData(FamilyData familyData)
    {
        dialogue = _familyData.Dialogue;
        story = new Story(dialogue.text);
    }

    // Ink moves one line when continue is called.
    // If there are choices in that line they load at the same time as the line. (Therefore some cases is good to delay the choices load as done here with bool hasChoicesevaluated before story.continue called but used after
    // When a choice is made it stores the correct point of the story but doesn't moves until continue is called.
    // A choice without immediate text will show blank for a line so an extra continue is needed to move forward
    public void ContinueStory()
    {
        dialogueUI?.gameObject.SetActive(true);

        bool canContinue = story.canContinue; // Avoids asking canContinue after story.continue has been called
        bool hasChoices = story.currentChoices.Count > 0;

        // Display next line
        if (canContinue)
        {
            activeChoices = false;
            story.Continue();
            if (!string.IsNullOrEmpty(story.currentText.Trim()))
            {
                PrintCurrentText();

            }
            else
                ContinueStory(); // Skip empty lines
        }

        // If no choices are being display, create choices buttons
        else if (story.currentChoices.Count > 0 && !activeChoices) 
        {
            CreateChoiceButtons(story.currentChoices); 
            activeChoices = true;
        }
        
        // If no more story to continue and no choices, end dialogue
         if (!canContinue && !hasChoices) // Uses the bool haschoices value before story.continue was called to delay one frame loading choices
        { CloseDialogue(); }
    }
    void CreateChoiceButtons(List<Choice> choices)
    {

        foreach (Choice choice in choices)
        {
            if(buttonsInSameContainer) ClearCurrentText();
            Button button = Instantiate(buttonPrefab, content);
            activeButtons.Add(button);
            if (button.GetComponentInChildren<TextMeshProUGUI>())
                button.GetComponentInChildren<TextMeshProUGUI>().text = choice.text;

            button.onClick.AddListener(delegate { ChooseStoryChoice(choice); });
        }

        if (buttonsInSameContainer) dialogueTextDisplay.gameObject.SetActive(false);
        ScrollToTop();

    }
    public void ChooseStoryChoice(Choice choice)
    {
        ClearButtons();
        story.ChooseChoiceIndex(choice.index);
        if (buttonsInSameContainer) dialogueTextDisplay.gameObject.SetActive(true);
        ContinueStory();
    }
    void PrintCurrentText()
    {
            dialogueTextDisplay.text = story.currentText;
        ScrollToTop();
    }
    void ClearCurrentText()
    { dialogueTextDisplay.text = "";
    }
    void ClearButtons()
    {
        foreach (var button in activeButtons)
                {
                    button.onClick.RemoveAllListeners();
                    Destroy(button.gameObject);
                }

                activeButtons.Clear();
    }
    public void ScrollToTop()
    {
        StartCoroutine(ScrollToTopAfterLayout());
    }
    IEnumerator ScrollToTopAfterLayout()
    {
        yield return new WaitForEndOfFrame();
        LayoutRebuilder.ForceRebuildLayoutImmediate(dialogueScrollContent);

        ScrollRect scroll = dialogueScrollContent.GetComponentInParent<ScrollRect>();
        if (scroll != null)
            scroll.verticalNormalizedPosition = 1f;
    }


    public void CloseDialogue()
    {
        _familyData = null;
        story = null;
        dialogueTextDisplay.text = "";
        ClearButtons();
        dialogueUI?.gameObject.SetActive(false);
    }
}
