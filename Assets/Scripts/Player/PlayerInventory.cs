using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Item
{
    public string          Name;
    public GameObject      ItemObject;
    public Vector3         Size;
    public List<Behaviour> ComponantsToDisable;
    public Sprite          Icon;
}

public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory Instance;

    [Header("Items")]
    public List<Item> Items = new();

    public int ItemIndex = 1;

    [SerializeField] private GameboySelection selection;
    [SerializeField] private float            ScrollSensityvity;
    [SerializeField] private GameObject       SelectionScreenGB;
    [SerializeField] private GameObject       NightVisionGB;

    private float _scroll = 200;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        SelectItem(0);
    }

    public void SetNightVision()
    {
        NightVisionGB.SetActive(true);
        SelectionScreenGB.SetActive(false);
    }

    public void SelectItem(int index)
    {
        ItemIndex = Mathf.Clamp(index, 0, Items.Count - 1);
        _scroll    = ItemIndex * 200;
    }

    private void ChangeItemIndex()
    {
        if (Input.GetAxis("Mouse ScrollWheel") > 0 && selection.gameboyMode == GameboyMode.SelectionScreen)
        {
            if (_scroll >= (Items.Count - 1) * 200)
                _scroll = 0;
            else
                _scroll += ScrollSensityvity;
        }

        if (Input.GetAxis("Mouse ScrollWheel") < -0 && selection.gameboyMode == GameboyMode.SelectionScreen)
        {
            if (_scroll <= 0)
                _scroll = (Items.Count - 1) * 200;
            else
                _scroll -= ScrollSensityvity;
        }

        _scroll    = Mathf.Clamp(_scroll, 0, (Items.Count - 1) * 200);
        ItemIndex = Mathf.RoundToInt(_scroll                  / 200);
        ItemIndex = Mathf.Clamp(ItemIndex, 0, Items.Count - 1);
    }

    private void ChangeItem()
    {
        for (var i = 0; i < Items.Count; i++)
        {
            if (Items[i] == null || Items[i].ItemObject == null) continue;
            
            if (i == ItemIndex)
            {
                Items[i].ItemObject.transform.localScale =
                    Vector3.Lerp(Items[i].ItemObject.transform.localScale, Items[i].Size, Time.deltaTime * 5);
                foreach (var c in Items[i].ComponantsToDisable)
                {
                    c.enabled = true;
                }

                if (Items[i].Name == "Banana")
                {
                    Items[i].ItemObject.GetComponent<BananaController>().OnEquip();
                }
            }
            else
            {
                Items[i].ItemObject.transform.localScale =
                    Vector3.Lerp(Items[i].ItemObject.transform.localScale, Vector3.zero, Time.deltaTime * 25);
                foreach (var c in Items[i].ComponantsToDisable)
                {
                    c.enabled = false;
                }

                if (Items[i].Name == "Banana")
                {
                    Items[i].ItemObject.GetComponent<BananaController>().OnUnEquip();
                }
            }
        }
    }


    private void Update()
    {
        ChangeItem();
        ChangeItemIndex();
    }
}