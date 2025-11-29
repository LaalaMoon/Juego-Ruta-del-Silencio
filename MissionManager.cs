using UnityEngine;
using TMPro;

public class MissionManager : MonoBehaviour
{
    public TextMeshProUGUI missionText;

    public void ShowMission(string message, float duration = 4f)
    {
        if (missionText == null) return;

        missionText.text = message;
        missionText.gameObject.SetActive(true);

        // Ocultar después de un tiempo
        CancelInvoke(nameof(HideMission));
        Invoke(nameof(HideMission), duration);
    }

    void HideMission()
    {
        if (missionText != null)
            missionText.gameObject.SetActive(false);
    }
}
