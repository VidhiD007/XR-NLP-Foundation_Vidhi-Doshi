using UnityEngine;

public class AwardAnnouncementTrigger : MonoBehaviour
{
    [Header("References")]
    public GuideAudioManager guideAudioManager;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;
        if (!other.CompareTag("Player")) return;

        hasTriggered = true;
        Debug.Log("Award announcement trigger hit!");

        if (guideAudioManager != null)
            guideAudioManager.PlayAwardAnnouncement();
        else
            Debug.LogError("GuideAudioManager not assigned on AwardAnnouncementTrigger!");
    }
}
