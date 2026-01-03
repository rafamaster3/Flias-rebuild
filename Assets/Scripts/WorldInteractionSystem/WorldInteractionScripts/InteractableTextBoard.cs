using TMPro;
using UnityEngine;

public class InteractableTextBoard : InteractionScript
{
    [SerializeField] private string boardText;
    [SerializeField] private TextMeshProUGUI textField;
    [SerializeField] private GameObject textBoardGameObject;

    public override void Interact()
    {
        textField.text = boardText;
        textBoardGameObject.SetActive(true);
    }

    public override void Disable()
    {
        textBoardGameObject.SetActive(false);
    }

}
