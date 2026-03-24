using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [Header("References")]
    public Transform grid;
    public GameObject slotPrefab;
    public Button btnPrev;
    public Button btnNext;

    [Header("Settings")]
    public int itemsPerPage = 9;

    private int currentPage = 0;
    private List<GameObject> spawnedSlots = new List<GameObject>();

    void OnEnable()
    {
        // Xóa hết child có sẵn trong grid (tránh slot rỗng từ scene)
        foreach (Transform child in grid)
            Destroy(child.gameObject);
        spawnedSlots.Clear();

        currentPage = 0;
        Inventory.OnInventoryChanged += RefreshPage;
        RefreshPage();
    }

    void OnDisable()
    {
        Inventory.OnInventoryChanged -= RefreshPage; // Hủy đăng ký khi ẩn
        foreach (GameObject slot in spawnedSlots)
            if (slot != null) slot.SetActive(false);
    }

    public void PrevPage()
    {
        if (currentPage > 0) { currentPage--; RefreshPage(); }
    }

    public void NextPage()
    {
        int count = Inventory.Instance.items.FindAll(
            item => item.quantity > 0 && !string.IsNullOrEmpty(item.itemName)
        ).Count;
        int total = Mathf.CeilToInt((float)count / itemsPerPage);
        if (currentPage < total - 1) { currentPage++; RefreshPage(); }
    }

    void RefreshPage()
    {
        // Ẩn hết slot cũ
        foreach (GameObject slot in spawnedSlots)
            if (slot != null) slot.SetActive(false);

        // Lọc bỏ item rỗng (quantity = 0 hoặc tên trống)
        List<InventoryItem> allItems = Inventory.Instance.items.FindAll(
            item => item.quantity > 0 && !string.IsNullOrEmpty(item.itemName)
        );

        if (allItems.Count == 0) return;

        int startIndex = currentPage * itemsPerPage;

        for (int i = 0; i < itemsPerPage; i++)
        {
            int dataIndex = startIndex + i;
            if (dataIndex >= allItems.Count) break;

            // Tái sử dụng slot cũ nếu có, không thì spawn mới
            GameObject slot;
            if (i < spawnedSlots.Count && spawnedSlots[i] != null)
            {
                slot = spawnedSlots[i];
                slot.SetActive(true);
            }
            else
            {
                slot = Instantiate(slotPrefab, grid);
                if (i < spawnedSlots.Count)
                    spawnedSlots[i] = slot;
                else
                    spawnedSlots.Add(slot);
            }

            slot.GetComponent<ProductSlot>().Setup(allItems[dataIndex], allItems[dataIndex].icon);
        }

        // Cập nhật trạng thái nút prev/next
        int totalPages = Mathf.CeilToInt((float)allItems.Count / itemsPerPage);
        if (btnPrev != null) btnPrev.interactable = currentPage > 0;
        if (btnNext != null) btnNext.interactable = currentPage < totalPages - 1;
    }
}