using UnityEngine;

[CreateAssetMenu(fileName = "NewPlant", menuName = "Farm/Plant Data")]
public class PlantData : ScriptableObject
{
    public string plantName;
    public GameObject[] growthStages; // Các prefab theo từng giai đoạn
    public float[] growthTimes;       // Thời gian mỗi giai đoạn
    public int sellPrice;
    public float scaleMultiplier = 1f;
    public int goldReward;
}