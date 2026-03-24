using UnityEngine;
using UnityEngine.UI;

public class GoldSysTem : MonoBehaviour
{
    public static GoldSysTem Instance;

    public int gold;
    public Text goldText;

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

    public void AddGold(int amount)
    {
        gold += amount;
    }

    public bool SpendGold(int amount)
    {
        if (gold >= amount)
        {
            gold -= amount;
            return true;
        }
        return false;
    }

    void Update()
    {
        if (goldText != null)
            goldText.text = gold + "$";
    }
}