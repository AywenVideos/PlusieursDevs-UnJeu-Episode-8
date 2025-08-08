using UnityEngine;

public class ItemController : Interactable
{
    [Header("Item Settings")]
    [SerializeField] private string itemName;

    [SerializeField] private Sprite     itemIcon;
    [SerializeField] private GameObject itemModel;
    [SerializeField] private bool       destroyOnPickup = true;
    [SerializeField] private AudioClip  pickupSound;

    [SerializeField] private Behaviour  ComponantsToDisable;
    [SerializeField] private GameObject indicator;

    private void Start()
    {
        // Configuration automatique des interactions
        interactions = new Interaction[]
        {
            new()
            {
                InteractionName     = "ramasser " + itemName,
                InteractionPriority = 1,
                NeededItem          = "Any",
                StopCamera          = false,
                StopMouvement       = false,
                StopInteraction     = false
            }
        };
    }

    public override void Interact(Interaction interaction, PlayerInteraction playerInteraction)
    {
        base.Interact(interaction, playerInteraction);

        // Ajouter l'item à l'inventaire
        if (!playerInteraction.TryGetComponent<InventoryManager>(out var inventory)) return;
        Destroy(indicator);

        if (Name == "Banana")
            FindFirstObjectByType<BananaSpawn>().OnBananaPickedUp(gameObject);

        inventory.AddItem(itemName, itemIcon, itemModel, ComponantsToDisable);
        GetComponent<GameboyMouvement>().enabled = true;

        // Jouer le son de ramassage
        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);
        }

        // Sélectionner automatiquement le nouvel item
        if (playerInteraction.TryGetComponent<PlayerInventory>(out var playerInv))
        {
            playerInv.SelectItem(playerInv.Items.Count - 1);
        }

        // Désactiver l'interaction
        GetComponent<Collider>().enabled = false;
        enabled                          = false;

        if (GetComponent<FloatingObject>()) // code spécifique à la hache
        {
            GetComponent<FloatingObject>().enabled = false;
        }

        //FindObjectOfType<BananaSpawn>()?.OnBananaPickedUp();
        //FindObjectOfType<BananaSpawn>()?.RemoveBanana(gameObject);
    }
}