using UnityEngine;
using UnityEngine.UI;

public class SeedButtonUI : MonoBehaviour
{
    public PlantData plantData;
    public Text countText;
    public CounterAnimator counterAnimator; // ← kéo Text số lượng vào đây

    private FarmManager farmManager;
    private int lastQuantity = -1; // track số cũ

    void Start()
    {
        farmManager = Object.FindFirstObjectByType<FarmManager>();
    }

    void Update()
    {
        if (farmManager == null || plantData == null) return;

        int current = farmManager.GetSeedQuantity(plantData);

        // So sánh với lần trước để biết tăng hay giảm
        if (lastQuantity != -1 && current != lastQuantity)
        {
            bool isIncrease = current > lastQuantity;
            counterAnimator?.PlayPunch(isIncrease);
        }

        lastQuantity = current;
        countText.text = current.ToString();
    }

    public void OnClick()
    {
        farmManager.SetPlantMode(plantData);
    }
}