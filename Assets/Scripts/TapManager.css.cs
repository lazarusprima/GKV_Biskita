using System.Collections;
using UnityEngine;

public class TapManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject panelTap;

    [Header("XR")]
    public Transform xrOrigin;

    [Header("Sphere")]
    public GameObject terminalSphere;
    public GameObject biskitaSphere;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip bipSound;

    public void OpenTapPanel()
    {
        panelTap.SetActive(true);
    }

    public void CardTapped()
    {
        StartCoroutine(TapSuccess());
    }

    IEnumerator TapSuccess()
    {
        // Bunyi bip
        if(audioSource != null && bipSound != null)
            audioSource.PlayOneShot(bipSound);

        yield return new WaitForSeconds(0.7f);

        // Tutup popup
        panelTap.SetActive(false);

        // Matikan panorama lama
        terminalSphere.SetActive(false);

        // Nyalakan panorama baru
        biskitaSphere.SetActive(true);

        // Pindahkan pemain ke posisi sphere baru
        xrOrigin.position = biskitaSphere.transform.position;
        xrOrigin.rotation = Quaternion.identity;
    }
}