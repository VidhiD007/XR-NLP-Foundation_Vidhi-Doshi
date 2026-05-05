using UnityEngine;

public class DomeTriggerHandler : MonoBehaviour
{
    [Header("Dome")]
    public GameObject domeModel;

    [Header("Triggered Objects")]
    public GameObject plane;
    public GameObject stage;
    public GameObject pathway;
    public GameObject populate;

    [Header("Audio")]
    public GuideAudioManager guideAudioManager;
    public AudioSource crowdAudioSource;
    public AudioClip crowdMurmur;

    [Header("Crowd Audio Settings")]
    [Range(0f, 1f)]
    public float crowdVolume = 0.4f;

    private bool hasTriggered = false;

    private void Start()
    {
        if (domeModel != null) domeModel.SetActive(false);
        if (plane != null) plane.SetActive(false);
        if (stage != null) stage.SetActive(false);
        if (pathway != null) pathway.SetActive(false);
        if (populate != null) populate.SetActive(false);

        if (crowdAudioSource != null)
            crowdAudioSource.Stop();
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger hit by: " + other.gameObject.name + " Tag: " + other.tag);

        if (hasTriggered) return;
        if (!other.CompareTag("Player")) return;

        hasTriggered = true;

        if (domeModel != null) domeModel.SetActive(true);
        if (plane != null) plane.SetActive(true);
        if (stage != null) stage.SetActive(true);
        if (pathway != null) pathway.SetActive(true);
        if (populate != null) populate.SetActive(true);

        if (crowdAudioSource != null && crowdMurmur != null)
        {
            crowdAudioSource.clip = crowdMurmur;
            crowdAudioSource.volume = crowdVolume;
            crowdAudioSource.loop = true;
            crowdAudioSource.Play();
            Debug.Log("Crowd murmur started");
        }
        else
        {
            //Debug.LogError("Audio null — Source: " + (crowdAudioSource == null) + " Clip: " + (crowdMurmur == null));
        }

        if (guideAudioManager != null)
            guideAudioManager.PlayDomeAudio();
    }
}