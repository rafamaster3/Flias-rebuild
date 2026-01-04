using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class OpenShop : InteractionScript
{
    [SerializeField] private GameObject shop;

    [SerializeField] private GameObject firstSelectedUIObject;
    PlayerInput playerInput;
    InputActionMap initialActionMap;

    public override void Interact()
    {
        // Activates the Shop GameObject in hierarchy and switches input action map to UI
        shop.SetActive(true);
        playerInput = FindAnyObjectByType<PlayerInput>();
        if (playerInput != null)
        {
            initialActionMap = playerInput.currentActionMap;
            playerInput.SwitchCurrentActionMap("UI");
            Debug.Log("Action map changed to UI, make sure it changes back to Player");

            // Select the first object of the shop to initialize UI navigation
            if (firstSelectedUIObject)
                EventSystem.current.SetSelectedGameObject(firstSelectedUIObject);
            else
            {
                firstSelectedUIObject = shop.GetComponentInChildren<GridLayoutGroup>().transform.GetChild(0).gameObject;
                EventSystem.current.SetSelectedGameObject(firstSelectedUIObject);
            }
        }
    }
    public override void Disable()
    {
        if (playerInput && playerInput.actions.enabled)
        {
            playerInput.SwitchCurrentActionMap(initialActionMap.name);
            Debug.Log("Action map changed back to " + initialActionMap.name);
        }
        if (shop)
            shop.SetActive(false);
    }
}
