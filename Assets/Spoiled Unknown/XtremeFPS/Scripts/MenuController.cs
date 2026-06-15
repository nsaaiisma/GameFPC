using UnityEngine;

public class MenuController : MonoBehaviour
{
    public GameObject panelSetting;

    public void OpenSettings()
    {
        panelSetting.SetActive(true);
    }

    public void CloseSettings()
    {
        panelSetting.SetActive(false);
    }
}