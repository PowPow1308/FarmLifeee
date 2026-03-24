using UnityEngine;

public class ButtonOpenFarm : MonoBehaviour
{
    [Header("References")]
    public GameObject FarmWindows;

    private bool _isOpen = false;

    void Start()
    {
        FarmWindows.SetActive(false);
    }

    public void OpenFarmWD()
    {
        _isOpen = !_isOpen;
        FarmWindows.SetActive(_isOpen);
    }
}