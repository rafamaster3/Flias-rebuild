using UnityEngine;

public class OpenShop : InteractionScript
{
    [SerializeField] private GameObject shop;

    public override void Interact()
    {
        shop.SetActive(true);
    }
}
