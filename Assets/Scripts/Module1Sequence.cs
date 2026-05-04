using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.SceneManagement;

/// <summary>
/// Module1Sequence.cs
/// - Applause plays once then stops (loop = false)
/// - Orchestra volume very low so WellDone audio is clear
/// - On mic enter: ALL lights dim to near zero, only micAreaLight (Point Light) glows softly
/// - Auto scene load after closing sequence
/// - Lever uses trigger-hold interaction (no XR hands needed)
/// </summary>
public class Module1Sequence : MonoBehaviour
{
    // ─── PLAYER ────────────────────────────────────────────────────────────
    [Header("─── PLAYER ───")]
    public XRPlayerMove playerMovement;
    public Transform    playerTransform;

    // ─── GUIDE VOICE ───────────────────────────────────────────────────────
    [Header("─── GUIDE VOICE ───")]
    public AudioSource guideVoice;

    // ─── GUIDE AUDIO CLIPS ─────────────────────────────────────────────────
    [Header("─── GUIDE AUDIO CLIPS ───")]
    public AudioClip clip_WalkToStage;
    public AudioClip clip_CloseYourEyes;
    public AudioClip clip_GrabTheLever;
    public AudioClip clip_NowGiveYourSpeech;
    public AudioClip clip_WellDone;

    // ─── AMBIENT AUDIO ─────────────────────────────────────────────────────
    [Header("─── AMBIENT AUDIO ───")]
    public AudioSource applauseSource;
    public AudioSource orchestraSource;

    [Header("─── AUDIO VOLUMES ───")]
    [Range(0f, 1f)] public float applauseVolume   = 0.8f;
    [Range(0f, 1f)] public float orchestraVolume  = 0.08f;
    public float applauseFadeIn  = 3f;
    public float applauseFadeOut = 2f;

    // ─── EXISTING SCENE OBJECTS ────────────────────────────────────────────
    [Header("─── EXISTING SCENE OBJECTS ───")]
    public Light playerSpotlight;
    public Light stageSpotlight;
    public Light sunLightGolden;
    public ParticleSystem goldenParticles;

    // ─── MIC AREA LIGHT ────────────────────────────────────────────────────
    [Header("─── MIC AREA ───")]
    public Light micAreaLight;
    public Color micLightColor     = new Color(1f, 0.82f, 0.45f); // warm amber
    public float micLightIntensity = 0.5f;                         // soft, not harsh

    // ─── LEVER ─────────────────────────────────────────────────────────────
    [Header("─── LEVER ───")]
    public LeverBuilder leverBuilder;

    // ─── LIGHTING ──────────────────────────────────────────────────────────
    [Header("─── LIGHTING ───")]
    public Color  spotPeakColor        = new Color(1f,  0.95f, 0.82f); // neutral warm white
    public float  spotPeakIntensity    = 4f;
    public Color  spotNeutralColor     = new Color(1f,  0.92f, 0.80f);
    public float  spotNeutralIntensity = 0.5f;
    public Color  sunPeakColor         = new Color(1f,  0.90f, 0.70f); // warm, not yellow-green
    public float  sunPeakIntensity     = 2.5f;
    public Color  sunNeutralColor      = new Color(1f,  0.85f, 0.65f);
    public float  sunNeutralIntensity  = 0.4f;

    // ─── TIMING ────────────────────────────────────────────────────────────
    [Header("─── TIMING ───")]
    public float eyesClosedDuration = 8f;
    public float speechDuration     = 10f;

    // ─── TRANSITION ────────────────────────────────────────────────────────
    [Header("─── TRANSITION ───")]
    public string nextSceneName = "Module 2";

    // ─── INTERNAL ──────────────────────────────────────────────────────────
    private bool _sequenceStarted = false;
    private bool _micTriggered    = false;

    // ───────────────────────────────────────────────────────────────────────
    void Start()
    {
        if (applauseSource)
        {
            applauseSource.volume      = 0f;
            applauseSource.loop        = false; // plays once only
            applauseSource.playOnAwake = false;
        }
        if (orchestraSource)
        {
            orchestraSource.volume      = 0f;
            orchestraSource.loop        = false;
            orchestraSource.playOnAwake = false;
        }

        if (micAreaLight) micAreaLight.intensity = 0f;
    }

    // ───────────────────────────────────────────────────────────────────────
    public void OnAnnouncerDone()
    {
        if (_sequenceStarted) return;
        _sequenceStarted = true;
        Debug.Log("[M1] OnAnnouncerDone");
        StartCoroutine(Phase_WalkToStage());
    }

    public void OnMicTriggerEntered()
    {
        if (_micTriggered) return;
        _micTriggered = true;
        Debug.Log("[M1] Mic trigger entered");
    }

    // ─────────────────────────────────────────────────────────────────────
    // PHASE 1 — WALK TO STAGE
    // ─────────────────────────────────────────────────────────────────────
    IEnumerator Phase_WalkToStage()
    {
        Debug.Log("[M1] Phase: Walk to Stage");

        yield return StartCoroutine(PlayClip(clip_WalkToStage));

        yield return new WaitUntil(() => _micTriggered);

        yield return new WaitForSeconds(0.8f);

        yield return StartCoroutine(Phase_CloseEyes());
    }

    // ─────────────────────────────────────────────────────────────────────
    // PHASE 2 — CLOSE EYES
    // ALL lights fade to near-zero. Only the Point Light (micAreaLight) glows softly.
    // ─────────────────────────────────────────────────────────────────────
    IEnumerator Phase_CloseEyes()
    {
        Debug.Log("[M1] Phase: Close Eyes");

        // Dim ALL lights down so only the point light is visible
        StartCoroutine(TransitionLight(playerSpotlight,
            spotPeakColor, spotNeutralColor,
            spotPeakIntensity, 0.0f, 2.5f));

        StartCoroutine(TransitionLight(stageSpotlight,
            spotPeakColor, spotNeutralColor,
            spotPeakIntensity, 0.0f, 2.5f));

        StartCoroutine(TransitionLight(sunLightGolden,
            sunPeakColor, sunNeutralColor,
            sunPeakIntensity, 0.0f, 2.5f));

        // Soft warm point light fades in — the only light source
        if (micAreaLight)
            StartCoroutine(FadeLight(micAreaLight, micLightColor, 0f, micLightIntensity, 2f));

        yield return StartCoroutine(PlayClip(clip_CloseYourEyes));

        yield return new WaitForSeconds(eyesClosedDuration);

        yield return StartCoroutine(Phase_LeverAppears());
    }

    // ─────────────────────────────────────────────────────────────────────
    // PHASE 3 — LEVER APPEARS
    // ─────────────────────────────────────────────────────────────────────
IEnumerator Phase_LeverAppears()
{
    Debug.Log("[M1] Phase: Lever Appears");

    if (leverBuilder != null)
        leverBuilder.ShowLever();
    else
        Debug.LogError("[M1] LeverBuilder not assigned!");

    // Bring lights back up gently — NOT to full peak, just a soft medium level
    StartCoroutine(TransitionLight(playerSpotlight,
        spotNeutralColor, spotPeakColor,
        0.0f, spotPeakIntensity * 0.35f, 3f));   // 35% of peak — soft, not blinding
    StartCoroutine(TransitionLight(sunLightGolden,
        sunNeutralColor, sunPeakColor,
        0.0f, sunPeakIntensity * 0.3f, 3f));

    if (goldenParticles) goldenParticles.Play();

    yield return new WaitForSeconds(1f);

    yield return StartCoroutine(PlayClip(clip_GrabTheLever));

    float elapsed = 0f;
    while (leverBuilder != null && !leverBuilder.LeverComplete && elapsed < 60f)
    {
        elapsed += Time.deltaTime;
        yield return null;
    }

    Debug.Log("[M1] Lever complete");

    yield return StartCoroutine(Phase_Speech());
}

    // ─────────────────────────────────────────────────────────────────────
    // PHASE 4 — GIVE YOUR SPEECH
    // ─────────────────────────────────────────────────────────────────────
    IEnumerator Phase_Speech()
    {
        Debug.Log("[M1] Phase: Speech");

        yield return StartCoroutine(PlayClip(clip_NowGiveYourSpeech));

        yield return new WaitForSeconds(speechDuration);

        yield return StartCoroutine(Phase_Applause());
    }

    // ─────────────────────────────────────────────────────────────────────
    // PHASE 5 — APPLAUSE (plays once, not looping)
    // ─────────────────────────────────────────────────────────────────────
    IEnumerator Phase_Applause()
    {
        Debug.Log("[M1] Phase: Applause");

        if (applauseSource)
        {
            applauseSource.loop = false; // belt-and-suspenders
            applauseSource.Play();
            StartCoroutine(FadeAudio(applauseSource, 0f, applauseVolume, applauseFadeIn));
        }

        if (orchestraSource)
        {
            orchestraSource.loop = false;
            orchestraSource.Play();
            StartCoroutine(FadeAudio(orchestraSource, 0f, orchestraVolume, applauseFadeIn + 1f));
        }

        StartCoroutine(TransitionLight(playerSpotlight,
            spotPeakColor, spotPeakColor,
            spotPeakIntensity, spotPeakIntensity * 1.3f, 1f));

        yield return new WaitForSeconds(applauseFadeIn + 0.5f);

        yield return StartCoroutine(PlayClip(clip_WellDone));

        if (applauseSource  && applauseSource.isPlaying)
            StartCoroutine(FadeAudio(applauseSource,  applauseSource.volume,  0f, applauseFadeOut));
        if (orchestraSource && orchestraSource.isPlaying)
            StartCoroutine(FadeAudio(orchestraSource, orchestraSource.volume, 0f, applauseFadeOut));

        StartCoroutine(TransitionLight(playerSpotlight,
            spotPeakColor, spotNeutralColor,
            spotPeakIntensity * 1.3f, 0f, applauseFadeOut));
        StartCoroutine(TransitionLight(sunLightGolden,
            sunPeakColor, sunNeutralColor,
            sunPeakIntensity, 0f, applauseFadeOut));

        yield return new WaitForSeconds(applauseFadeOut + 0.5f);

        yield return StartCoroutine(Phase_LoadNextScene());
    }

    // ─────────────────────────────────────────────────────────────────────
    // PHASE 6 — LOAD NEXT SCENE
    // ─────────────────────────────────────────────────────────────────────
    IEnumerator Phase_LoadNextScene()
    {
        Debug.Log("[M1] Loading next scene: " + nextSceneName);

        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogError("[M1] nextSceneName is empty — set it in the Inspector!");
            yield break;
        }

        bool sceneExists = false;
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(i);
            if (path.Contains(nextSceneName))
            {
                sceneExists = true;
                break;
            }
        }

        if (!sceneExists)
        {
            Debug.LogError($"[M1] Scene '{nextSceneName}' not found in Build Settings! " +
                           "Go to File → Build Settings and add it.");
            yield break;
        }

        SceneManager.LoadScene(nextSceneName);
    }

    // ─────────────────────────────────────────────────────────────────────
    // HELPERS
    // ─────────────────────────────────────────────────────────────────────
    IEnumerator PlayClip(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogWarning("[M1] Clip not assigned — skipping (2s pause).");
            yield return new WaitForSeconds(2f);
            yield break;
        }
        guideVoice.clip = clip;
        guideVoice.Play();
        yield return new WaitForSeconds(clip.length + 0.25f);
    }

    IEnumerator FadeAudio(AudioSource src, float from, float to, float duration)
    {
        if (src == null) yield break;
        src.volume = from;
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            src.volume = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        src.volume = to;
        if (to <= 0f && src.isPlaying) src.Stop();
    }

    IEnumerator TransitionLight(Light l, Color fromCol, Color toCol,
                                 float fromInt, float toInt, float dur)
    {
        if (l == null) yield break;
        for (float t = 0; t < dur; t += Time.deltaTime)
        {
            float p     = t / dur;
            l.color     = Color.Lerp(fromCol, toCol, p);
            l.intensity = Mathf.Lerp(fromInt, toInt, p);
            yield return null;
        }
        l.color     = toCol;
        l.intensity = toInt;
    }

    IEnumerator FadeLight(Light l, Color col, float fromInt, float toInt, float dur)
    {
        if (l == null) yield break;
        l.color = col;
        for (float t = 0; t < dur; t += Time.deltaTime)
        {
            l.intensity = Mathf.Lerp(fromInt, toInt, t / dur);
            yield return null;
        }
        l.intensity = toInt;
    }
}