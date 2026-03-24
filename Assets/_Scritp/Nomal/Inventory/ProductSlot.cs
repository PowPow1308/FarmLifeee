using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ProductSlot : MonoBehaviour
{
    public Image itemIcon;
    public TextMeshProUGUI itemName;
    public TextMeshProUGUI itemQuantity;
    public Button btnPut;

    private InventoryItem currentItem;

    public void Setup(InventoryItem item, Sprite icon = null)
    {
        currentItem = item;

        if (itemName != null) itemName.text = item.itemName;
        else Debug.LogError("[ProductSlot] itemName chưa được gán!");

        if (itemQuantity != null) itemQuantity.text = "x" + item.quantity;
        else Debug.LogError("[ProductSlot] itemQuantity chưa được gán!");

        if (icon != null && itemIcon != null)
            itemIcon.sprite = icon;

        if (btnPut != null)
        {
            btnPut.onClick.RemoveAllListeners();
            btnPut.onClick.AddListener(OnClickPut);
        }
    }

    void OnClickPut()
    {
        if (currentItem == null || currentItem.prefab == null)
        {
            Debug.LogWarning("Item này không có prefab để đặt!");
            return;
        }

        if (currentItem.quantity <= 0)
        {
            Debug.LogWarning("Không còn item này!");
            return;
        }

        // Tìm SimpleBuilding phù hợp trong scene
        SimpleBuilding[] allBuildings = FindObjectsOfType<SimpleBuilding>();
        SimpleBuilding target = null;

        foreach (SimpleBuilding sb in allBuildings)
        {
            if (sb.buildingData != null && sb.buildingData.id == currentItem.id)
            {
                target = sb;
                break;
            }
        }

        if (target == null)
        {
            Debug.LogWarning("Không tìm thấy SimpleBuilding với id: " + currentItem.id);
            return;
        }

        // Trừ quantity
        currentItem.quantity--;
        if (currentItem.quantity <= 0)
            Inventory.Instance.items.Remove(currentItem);

        Inventory.NotifyChanged();

        // Đóng inventory rồi bắt đầu đặt
        Inventory.Instance.ExitInventory();
        target.StartPlacing();
    }

    public void Clear()
    {
        if (itemName != null) itemName.text = "";
        if (itemQuantity != null) itemQuantity.text = "";
    }
}