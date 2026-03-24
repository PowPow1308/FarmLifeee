using UnityEngine;

public class HarvestButton : MonoBehaviour
{
    public FarmManager farmManager;

    public void SelectHarvest()
    {
        farmManager.SetHarvestMode();
    }
}