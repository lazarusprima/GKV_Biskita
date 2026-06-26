using UnityEngine;

public class OpenTapPopup : MonoBehaviour
{
    public GameObject panelTap;

    public void OpenPopup()
    {
        panelTap.SetActive(true);
    }
}