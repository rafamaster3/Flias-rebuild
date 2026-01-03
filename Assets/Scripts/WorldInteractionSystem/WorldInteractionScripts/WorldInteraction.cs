using System;
using UnityEngine;
using UnityEngine.InputSystem;


public class WorldInteraction : MonoBehaviour
{
    /// <summary>
    /// Assign to an object you want to give interaction. 
    /// This script will handle recognition and activate interaction with the player.
    /// Should assign specific interaction script to each object
    /// </summary>
    /// 

    /// <summary>
    /// Instructions: Tag player with "Player" tag.
    /// Assign collider to the interaction object, set as trigger.
    /// Assign this script to the interaction object.
    /// Assign interactionScript to the specific interaction script that defines the interaction.
    /// Add an interaction sign (Sprite) if desired and assign to this script
    /// Player must have collider too
    /// Add a player input component to the object with this script, additional to the player's (even if it uses the same input asset)
    /// On action map of the player input remove the Hold interaction from Interact action, or reduce the hold time to achieve desired effects 
    /// </summary>

    [SerializeField] private InteractionScript interactionScript; //To Get the Script that defines the specific interaction of the interaction-object
    [SerializeField] private SpriteRenderer interactSign;
    [SerializeField] private bool disableWithPlayerMove = true;
    [SerializeField] private PlayerInput playerInput; //To get the player input system

    private bool inRange;
    private bool interacted;


    private void Start()
    {
        interactSign.enabled = false;
    }
    private void OnEnable()
    {
        // Suscribe to OnInteract event of the player input
        if (playerInput)
            playerInput.actions["Interact"].performed += InteractPerformed;
    }
    private void OnDisable()
    {
        // Unsuscribe to OnInteract event of the player input
        if (playerInput)
            playerInput.actions["Interact"].performed -= InteractPerformed;
    }
    void InteractPerformed(InputAction.CallbackContext ctx)
    {
        OnInteract();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Entered trigger");
        if (collision.gameObject.CompareTag("Player"))
            {
                inRange = true;
                Debug.Log("inrange of " + gameObject.name +" ");

                //Activates object interaction sign
                InteractSign(true);
                // If available. Use an override method to prepare interaction script for use
                interactionScript.Enable();

        }
    }



    private void OnTriggerExit2D(Collider2D collision)
    {        
        if (collision.gameObject.CompareTag("Player"))
            {
                inRange = false;
                //Debug.Log("Out of range of " + gameObject.name);

            //Dectivates player interaction sign
            InteractSign(false);
            if(interacted && disableWithPlayerMove && interactionScript)
            {
                interactionScript.Disable();
            }

            interacted = false;

        }
    }
    public void OnInteract()
    {

        if (inRange)
        {
            //Debug.Log("Interact succesfull");
            interactionScript.Interact();
            interacted = true;


        }

    }

    public void InteractSign(bool state)
    {
        interactSign.enabled = state;
    }

}
