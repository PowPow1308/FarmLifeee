using UnityEngine;
using System.Collections.Generic;

public class FarmManager : MonoBehaviour
{
    public PlantData selectedSeed;

    [System.Serializable]
    public class SeedEntry
    {
        public PlantData plant;
        public int quantity;
    }

    public List<SeedEntry> startingSeeds;

    private Dictionary<PlantData, int> seedInventory = new Dictionary<PlantData, int>();
    private FarmTile lastHoveredTile;

    public enum FarmMode
    {
        None,
        Plant,
        Harvest
    }

    public FarmMode currentMode = FarmMode.None;

    void Start()
    {
        foreach (var entry in startingSeeds)
        {
            if (entry.plant != null)
                seedInventory[entry.plant] = entry.quantity;
        }
    }

    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                FarmTile tile = hit.collider.GetComponent<FarmTile>();

                if (tile != null && tile != lastHoveredTile) // chỉ xử lý khi sang ô mới
                {
                    lastHoveredTile = tile;

                    if (currentMode == FarmMode.Plant)
                    {
                        if (selectedSeed == null)
                        {
                            Debug.Log("Chưa chọn loại hạt giống!");
                            return;
                        }

                        int qty = GetSeedQuantity(selectedSeed);
                        if (qty <= 0)
                        {
                            Debug.Log("Hết hạt: " + selectedSeed.plantName);
                            return;
                        }

                        bool success = tile.PlantSeed(selectedSeed);
                        if (success)
                        {
                            seedInventory[selectedSeed] = qty - 1;
                            Debug.Log($"[{selectedSeed.plantName}] Còn lại: {seedInventory[selectedSeed]}");
                        }
                    }

                    if (currentMode == FarmMode.Harvest)
                    {
                        int gold = tile.Harvest();
                        GoldSysTem.Instance.AddGold(gold);
                    }
                }
            }
        }
        else
        {
            lastHoveredTile = null; // reset khi nhả chuột
        }
    }

    public void SetPlantMode(PlantData seed)
    {
        selectedSeed = seed;
        currentMode = FarmMode.Plant;
    }

    public void SetHarvestMode()
    {
        currentMode = FarmMode.Harvest;
    }

    public int GetSeedQuantity(PlantData plant)
    {
        if (plant == null) return 0;
        return seedInventory.TryGetValue(plant, out int qty) ? qty : 0;
    }

    public void AddSeeds(PlantData plant, int amount)
    {
        if (plant == null) return;

        if (seedInventory.ContainsKey(plant))
            seedInventory[plant] += amount;
        else
            seedInventory[plant] = amount;

        Debug.Log($"Thêm {amount} hạt [{plant.plantName}]. Tổng: {seedInventory[plant]}");
    }
}