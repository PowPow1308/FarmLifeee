using UnityEngine;
using UnityEngine.UI;

public class PageShop : MonoBehaviour
{
    public GameObject Page1;
    public GameObject Page2;
    public Text pageText;

    void Start()
    {
        Page2.SetActive(false);
        pageText.text = "1/2";
    }

    public void Left()
    {
        Page1.SetActive(false);
        Page2.SetActive(true);
        pageText.text = "2/2";
    }

    public void Right()
    {
        Page1.SetActive(true);
        Page2.SetActive(false);
        pageText.text = "1/2";
    }
}