using UnityEngine;

public class Guide02Trigger : MonoBehaviour
{
    [Header("References")]
    public GuideAudioManager guideAudioManager;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;
        if (!other.CompareTag("Player")) return;

        hasTriggered = true;
        Debug.Log("Player entered dome — playing Guide_02");

        if (guideAudioManager != null)
            guideAudioManager.PlayDomeAudio();
        else
            Debug.LogError("GuideAudioManager not assigned on Guide02Trigger!");
    }
}
