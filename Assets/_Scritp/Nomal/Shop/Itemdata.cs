using UnityEngine;

public enum ItemType
{
    Seed,       // Hạt giống → FarmManager
    Placeable,  // Đặt xuống được (Dirt, Nhà, Cây trang trí...)
    Consumable, // Dùng được (potion, food...)
    Material    // Nguyên liệu thông thường (chỉ lưu kho)
}

[CreateAssetMenu(fileName = "NewItem", menuName = "Shop/Item Data")]
public class ItemData : ScriptableObject
{
    public int id;
    public string itemName;
    public int price;
    public Sprite icon;

    [Header("Chọn loại item")]
    public ItemType itemType;

    [Header("Chỉ dùng nếu itemType = Seed")]
    public PlantData plantData;

    [Header("Chỉ dùng nếu itemType = Placeable")]
    public GameObject spawnPrefab;
}