using UnityEngine;
using System.Collections.Generic;
using System;

[System.Serializable]
public class InventoryItem
{
    public int id;
    public string itemName;
    public int quantity;
    public Sprite icon;
    public GameObject prefab;

    public InventoryItem(int id, string itemName, Sprite icon = null, GameObject prefab = null)
    {
        this.id = id;
        this.itemName = itemName;
        this.quantity = 1;
        this.icon = icon;
        this.prefab = prefab;
    }
}

public class Inventory : MonoBehaviour
{
    public static Inventory Instance;
    public GameObject InventoryWD;
    public List<InventoryItem> items = new List<InventoryItem>();

    public static event Action OnInventoryChanged;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public static void NotifyChanged()
    {
        OnInventoryChanged?.Invoke();
    }

    public void AddItem(int id, string itemName, Sprite icon = null, GameObject prefab = null)
    {
        InventoryItem existing = items.Find(item => item.id == id);
        if (existing != null)
        {
            existing.quantity++;
        }
        else
        {
            items.Add(new InventoryItem(id, itemName, icon, prefab));
        }

        Debug.Log($"[Inventory] Đã thêm: {itemName} (ID: {id}). Số lượng: {GetQuantity(id)}");
        OnInventoryChanged?.Invoke();
    }

    public int GetQuantity(int id)
    {
        InventoryItem existing = items.Find(item => item.id == id);
        return existing != null ? existing.quantity : 0;
    }

    public void PrintInventory()
    {
        Debug.Log("=== INVENTORY ===");
        foreach (var item in items)
            Debug.Log($"  [{item.id}] {item.itemName} x{item.quantity}");
    }

    public void OPenInventory()
    {
        InventoryWD.SetActive(true);
    }

    public void ExitInventory()
    {
        InventoryWD.SetActive(false);
    }
}