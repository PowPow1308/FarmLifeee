using UnityEngine;

public class SeedButton : MonoBehaviour
{
    public PlantData seedData;
    public FarmManager farmManager;

    public void SelectSeed()
    {
        farmManager.selectedSeed = seedData;
    }
}