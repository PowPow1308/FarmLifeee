using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FarmTile : MonoBehaviour
{
    public PlantData currentPlant;
    private int currentStage = -1;
    private float timer;
    private GameObject currentPlantObject;

    // public GameObejct SoundFarm;
    // public GameObejct SoundFarmHaver;

    void Update()
    {
        if (currentPlant == null) return;
        if (currentStage >= currentPlant.growthStages.Length - 1) return; // đã chín, dừng timer

        timer += Time.deltaTime;

        if (timer >= currentPlant.growthTimes[currentStage])
        {
            timer = 0;
            NextStage();
        }
    }

    public bool PlantSeed(PlantData plantData)
    {
        if (currentPlant != null)
        {
            Debug.Log("Ô này đã có cây rồi!");
            return false;
        }

        currentPlant = plantData;
        currentStage = 0;
        timer = 0;
        SpawnStage();
        return true;
    }

    void NextStage()
    {
        currentStage++;

        if (currentStage >= currentPlant.growthStages.Length) return;

        SpawnStage();
    }

    void SpawnStage()
    {
        if (currentPlantObject != null)
            Destroy(currentPlantObject);

        currentPlantObject = Instantiate(currentPlant.growthStages[currentStage], transform.position, Quaternion.Euler(0, 90, 0), transform);
        currentPlantObject.transform.localScale = Vector3.one * currentPlant.scaleMultiplier;
        //SoundFarm.SetActive(true);
    }

    public int Harvest()
    {
        if (currentPlant == null)
            return 0;

        if (currentStage == currentPlant.growthStages.Length - 1)
        {
            Debug.Log("Thu hoạch được " + currentPlant.plantName);

            int reward = currentPlant.goldReward;

            Destroy(currentPlantObject);
            currentPlant = null;
            currentStage = -1;
            timer = 0;
            //SoundFarmHaver.SetActive(true);
            return reward;
        }
        else
        {
            Debug.Log("Chưa được đâu!");
            return 0;
        }
    }
}