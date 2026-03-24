using UnityEngine;
using UnityEngine.UI;

public class Product : MonoBehaviour
{
    [Header("Kéo ItemData ScriptableObject vào đây")]
    public ItemData itemData;

    [Header("UI References")]
    public Text nameText;
    public Text priceText;
    public Button buyButton;

    private Shop shop;

    void Start()
    {
        shop = GameObject.Find("Shop").GetComponent<Shop>();

        if (buyButton != null)
            buyButton.onClick.AddListener(Buy);

        RefreshUI();
    }

    public void RefreshUI()
    {
        if (itemData == null) return;
        if (nameText != null)  nameText.text  = itemData.itemName;
        if (priceText != null) priceText.text = itemData.price + " $";
    }

    public void Buy()
    {
        if (itemData == null)
        {
            Debug.LogError("Product chưa gán ItemData!");
            return;
        }

        if (!GoldSysTem.Instance.SpendGold(itemData.price))
        {
            shop?.ShowMessage($"Không đủ tiền! Cần {itemData.price}$", success: false);
            return;
        }

        switch (itemData.itemType)
        {
            case ItemType.Seed:
                FarmManager farmManager = Object.FindFirstObjectByType<FarmManager>();
                if (farmManager != null)
                {
                    farmManager.AddSeeds(itemData.plantData, 1);
                    int newQty = farmManager.GetSeedQuantity(itemData.plantData);
                    shop?.ShowMessage($"Mua: {itemData.itemName}! (x{newQty})", success: true);
                }
                break;

            case ItemType.Placeable:
            case ItemType.Consumable:
            case ItemType.Material:
                Inventory.Instance.AddItem(itemData.id, itemData.itemName, itemData.icon);
                int qty = Inventory.Instance.GetQuantity(itemData.id);
                shop?.ShowMessage($"Mua: {itemData.itemName}! (x{qty})", success: true);
                Debug.Log($"[Shop] Mua item: {itemData.itemName} (type: {itemData.itemType})");
                break;
        }
    }
}