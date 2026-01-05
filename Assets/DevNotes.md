DevNotes - Flias Rebuild:

## General flow

See flow chart and mermaid sequence graph in the projects folder

Summary: Player prefab has its PlayerState, PlayerInput, Movement, Inventories, wallets. Interactable objects detect player and allow interaction through PlayerInput. Data is mostly stored directly in each interactable object so from here it is passed to managers and UI. Most data is passed through custom event system that can pass any type of data.

Tip: check eventListeners on the scene and events called in code to understand the flow.


## Save/Load System

* Saves different players PlayerState in PlayerManager to allow for future multiplayer or couch co-op
* Uses SaveData public class to store, save and load the PlayerState data
* Don't destroy PlayerState on load so it depends on PlayerState from previous scene
	* If PlayerState not available from previous scene a new one is created by PlayerSpawner


## ItemDatabase

Each item auto assigns an unique ID that is kept in itself and in a Scriptable Object: Resources/ItemDatabase.cs that autoupdates with each item created/deleted

ItemID may be regenerated with a custom button in the inspector, but this would break previous Save/Load files, only change ID before opening the game to public and if done after this make ItemDatabase backups and create custom scripts to avoid players losing items when updating the game.







## Inventory system

Manages:

* FoundFamily
* Found memories

Instructions:

* 1 Inventory manager per player, assign all desired inventories SO
* Items are added to inventory by listeners that call from theInventoryManager:
  * AddItemToCorrectInventory(Item) or
  * AddItemsFromList(List<GameObject>)
* The events (ItemEvent or ListOfGameObjectEvent) that these listeners listen are invoked (raised) in ItemCollector.cs, Family.cs or others

Inventories derive from Inventory, and are implemented for childs like GeneralInventory (SO) (all inventories so far)


## World Interaction system

Is centered on the interactable objects, each has:
* Generic WorldInteraction component: manages sprite, animation and input
* Specific InteractionScript component: defines the interaction and passes data


## Shopping system and wallets (Resource exchange)



## 


# Next:

* Crear nenorias coleccionables y script para agregarlas al album
* InteractSign not only Sprite renderer so the sign can be text for floating dialogues

Middle term:
* Add button to shops/interactables prefab to interact with a touch on mobile
* Objects don't destroy on the inventories
* If needed define a way to interact only with one object. Raycast may be the best to interact only with objects/persons you're looking at. Alternatively, suscribing OnInteract event from the player collider and use OverlapSphere to suscribe only the first object detected by the player collider

Long term:
* Make shop so they get the reference to the player buying and be able to call that player wallets from the shop, also assign a type of money to wallets an be able to design which type of money each shop accepts
