using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    [System.Serializable]
    public class InventoryItem
    {
        public string itemName;
        public Sprite itemIcon;
    }

    [SerializeField] private List<InventoryItem> inventory = new();
    [SerializeField] private int                 maxItems  = 10;
    [SerializeField] private PlayerInventory     playerInventory;

    private void Awake()
    {
        if (playerInventory == null)
        {
            playerInventory = GetComponent<PlayerInventory>();
        }
    }

    public void AddItem(string itemName, Sprite itemIcon, GameObject itemModel, Behaviour ComponantsToDisabled)
    {
        if (inventory.Count >= maxItems)
        {
            Debug.Log("Inventaire plein !");
            return;
        }

        inventory.Add(new InventoryItem { itemName = itemName, itemIcon = itemIcon });

        // Ajouter l'item au PlayerInventory
        if (playerInventory != null)
        {
            var newItem = new Item
            {
                Name                = itemName,
                Icon                = itemIcon,
                ItemObject          = itemModel,
                Size                = Vector3.one, // Taille par défaut
                ComponantsToDisable = new List<Behaviour> { ComponantsToDisabled }
            };
            playerInventory.Items.Add(newItem);
        }

        Debug.Log($"Item {itemName} ajouté à l'inventaire");
    }

    public bool HasItem(string itemName)
    {
        return inventory.Exists(item => item.itemName == itemName);
    }

    public void RemoveItem(string itemName)
    {
        inventory.RemoveAll(item => item.itemName == itemName);

        // Supprimer l'item du PlayerInventory
        if (playerInventory != null)
        {
            playerInventory.Items.RemoveAll(item => item.Name == itemName);
        }
    }

    public List<InventoryItem> GetInventory()
    {
        return inventory;
    }
}