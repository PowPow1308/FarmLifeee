using UnityEngine;

[CreateAssetMenu(fileName = "NewBuilding", menuName = "Farm/Building Data")]
public class BuildingData : ScriptableObject
{
    public int id;
    public string buildingName;
    public int cost;
    public float timeBuild;
    public Sprite icon;
    public GameObject prefab;
}