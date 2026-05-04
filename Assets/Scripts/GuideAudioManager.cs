using UnityEngine;
using System.Collections;

public class GuideAudioManager : MonoBehaviour
{
    [Header("Guide Voice Clips")]
    public AudioClip clip_BeStill;
    public AudioClip clip_YouAreInside;
    public AudioClip clip_AwardAnnouncement;
    public AudioClip clip_Applause;

    [Header("Crowd Murmur")]
    public AudioClip clip_CrowdMurmur;
    public float crowdMurmurTargetVolume = 0.4f;
    public float crowdFadeInDuration = 5f;
    public float crowdFadeOutDuration = 3f;

    [Header("References")]
    public XRPlayerMove playerMovement;
    public SpotlightController spotlightController;
    public Module1Sequence module1Sequence;

    private AudioSource guideAudioSource;
    private AudioSource crowdAudioSource;

    void Start()
    {
        AudioSource[] sources = GetComponents<AudioSource>();

        if (sources.Length < 2)
        {
            Debug.LogError("GuideAudioManager needs 2 Audio Sources!");
            return;
        }

        guideAudioSource = sources[0];
        crowdAudioSource = sources[1];

        crowdAudioSource.loop = false; // default off; PlayDomeAudio sets it true for murmur
        crowdAudioSource.volume = 0f;
        crowdAudioSource.playOnAwake = false;

        if (playerMovement == null)
        {
            Debug.LogError("PlayerMovement is NOT assigned!");
            return;
        }

        StartCoroutine(PlayThenUnlockMovement());
    }

    // ─── Guide 01 ────────────────────────────────────────────
    private IEnumerator PlayThenUnlockMovement()
    {
        if (clip_BeStill == null)
        {
            playerMovement.canMove = true;
            yield break;
        }

        yield return new WaitForSeconds(3f);
guideAudioSource.clip = clip_BeStill;
guideAudioSource.Play();
Debug.Log("Guide_01 started");

        yield return new WaitForSeconds(clip_BeStill.length);

        playerMovement.canMove = true;
        Debug.Log("Movement UNLOCKED after Guide_01");
    }

    // ─── Guide 02 + Crowd Fade In ─────────────────────────────
    public void PlayDomeAudio()
    {
        if (clip_YouAreInside == null)
        {
            Debug.LogError("clip_YouAreInside not assigned!");
            return;
        }

        guideAudioSource.Stop();
        guideAudioSource.clip = clip_YouAreInside;
        guideAudioSource.Play();
        Debug.Log("Guide_02 playing");

        if (clip_CrowdMurmur != null)
        {
            crowdAudioSource.clip = clip_CrowdMurmur;
            crowdAudioSource.volume = 0f;
            crowdAudioSource.loop = true; // crowd murmur loops as ambient background
            crowdAudioSource.Play();
            StartCoroutine(FadeInCrowd());
        }
        else
        {
            Debug.LogError("clip_CrowdMurmur not assigned!");
        }
    }

    private IEnumerator FadeInCrowd()
    {
        float elapsed = 0f;
        while (elapsed < crowdFadeInDuration)
        {
            elapsed += Time.deltaTime;
            crowdAudioSource.volume = Mathf.Lerp(0f, crowdMurmurTargetVolume, elapsed / crowdFadeInDuration);
            yield return null;
        }
        crowdAudioSource.volume = crowdMurmurTargetVolume;
        Debug.Log("Crowd fade in complete");
    }

    // ─── Award Announcement + Fade Out + Applause ─────────────
    public void PlayAwardAnnouncement()
    {
        StartCoroutine(AwardSequence());
    }

    private IEnumerator AwardSequence()
    {
        // Step 1: Lock player movement
        playerMovement.canMove = false;
        Debug.Log("Movement LOCKED for announcement");

        // Step 2: Play announcement audio
        if (clip_AwardAnnouncement != null)
        {
            guideAudioSource.Stop();
            guideAudioSource.clip = clip_AwardAnnouncement;
            guideAudioSource.Play();
            Debug.Log("Award announcement playing");

            yield return new WaitForSeconds(clip_AwardAnnouncement.length);
        }
        else
        {
            Debug.LogError("clip_AwardAnnouncement not assigned!");
        }

        // Step 3: Fade out crowd murmur
        Debug.Log("Fading out crowd murmur");
        yield return StartCoroutine(FadeOutCrowd());

        // Step 4: Wait 3 seconds in silence
        Debug.Log("Waiting 3 seconds...");
        yield return new WaitForSeconds(3f);

        // Step 5: Play applause once (no loop) + activate spotlights
        if (clip_Applause != null)
        {
            crowdAudioSource.loop = false; // applause plays once only
            crowdAudioSource.clip = clip_Applause;
            crowdAudioSource.volume = crowdMurmurTargetVolume;
            crowdAudioSource.Play();
            Debug.Log("Applause started (no loop)");

            if (spotlightController != null)
                spotlightController.ActivateSpotlights();
            else
                Debug.LogWarning("SpotlightController not assigned!");
        }
        else
        {
            Debug.LogError("clip_Applause not assigned!");
        }

        // Step 6: Unlock movement
        playerMovement.canMove = true;
        Debug.Log("Movement UNLOCKED after announcement sequence");

        // Step 7: Hand off to Module1Sequence
        if (module1Sequence != null)
        {
            Debug.Log("Handing off to Module1Sequence");
            module1Sequence.OnAnnouncerDone();
        }
        else
        {
            Debug.LogWarning("module1Sequence not assigned on GuideAudioManager — " +
                             "drag Module1Manager into the Module1Sequence slot.");
        }
    }

    private IEnumerator FadeOutCrowd()
    {
        float startVolume = crowdAudioSource.volume;
        float elapsed = 0f;

        while (elapsed < crowdFadeOutDuration)
        {
            elapsed += Time.deltaTime;
            crowdAudioSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / crowdFadeOutDuration);
            yield return null;
        }

        crowdAudioSource.volume = 0f;
        crowdAudioSource.Stop();
        Debug.Log("Crowd fade out complete");
    }
}