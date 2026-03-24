using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Shop : MonoBehaviour
{
    [Header("UI References")]
    public GameObject shopWindows;

    [Header("Thông báo")]
    public Text messageText;
    private Coroutine messageCoroutine;

    void Start()
    {
        shopWindows.SetActive(false);
    }

    public void OpenShop()
    {
        shopWindows.SetActive(true);
    }

    public void ExitShop()
    {
        shopWindows.SetActive(false);
    }

    public void ShowMessage(string message, bool success)
    {
        if (messageText == null) return;
        messageText.text = message;
        messageText.color = success ? Color.green : Color.red;
        messageText.gameObject.SetActive(true);
        if (messageCoroutine != null) StopCoroutine(messageCoroutine);
        messageCoroutine = StartCoroutine(HideMessageAfterDelay(2f));
    }

    private IEnumerator HideMessageAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (messageText != null) messageText.gameObject.SetActive(false);
    }
}