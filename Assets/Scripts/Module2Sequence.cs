using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR;
using TMPro;

public class Module2Sequence : MonoBehaviour
{
    // ─── PLAYER ────────────────────────────────────────────────────────────
    [Header("─── PLAYER ───")]
    public XRPlayerMove playerMovement;
    public Transform playerCamera;

    // ─── GUIDE VOICE ───────────────────────────────────────────────────────
    [Header("─── GUIDE VOICE ───")]
    public AudioSource guideVoice;

    // ─── GUIDE AUDIO CLIPS ─────────────────────────────────────────────────
    [Header("─── GUIDE AUDIO CLIPS ───")]
    public AudioClip clip_PresentationBegins;
    public AudioClip clip_TakeABreath;
    public AudioClip clip_YouKnowThis;
    public AudioClip clip_WalkToPodium;         // ← NEW
    public AudioClip clip_RememberTheLever;
    public AudioClip clip_SayYourWord;
    public AudioClip clip_NoOneSees;
    public AudioClip clip_ThereItIs;
    public AudioClip clip_ThatShiftIsReal;
    public AudioClip clip_YouDidThat;
    public AudioClip clip_NotesInFront;
    public AudioClip clip_TakeItSlide;
    public AudioClip clip_ModuleComplete;

    // ─── HEARTBEAT ─────────────────────────────────────────────────────────
    [Header("─── HEARTBEAT ───")]
    public AudioSource heartbeatSource;

    // ─── AMBIENT CALM ──────────────────────────────────────────────────────
    [Header("─── AMBIENT CALM ───")]
    public AudioSource calmAmbientSource;

    // ─── LIGHTING ──────────────────────────────────────────────────────────
    [Header("─── LIGHTING ───")]
    public Light audienceLight;
    public Light presenterSpotlight;

    // ─── UI ────────────────────────────────────────────────────────────────
    [Header("─── UI ───")]
    public GameObject notificationUI;
    public TMP_Text   notificationText;
    public GameObject donePromptUI;
    public TMP_Text   donePromptText;
    public GameObject completionUI;
    public TMP_Text   completionText;

    // ─── SLIDE SCREEN ──────────────────────────────────────────────────────
    [Header("─── SLIDE SCREEN ───")]
    public GameObject slideScreen;
    public TMP_Text   slideTitleText;

    // ─── TIMING ────────────────────────────────────────────────────────────
    [Header("─── TIMING ───")]
    public float notesDelayAfterPodium = 5f;

    // ─── TRANSITION ────────────────────────────────────────────────────────
    [Header("─── TRANSITION ───")]
    public string nextSceneName = "Module 3";

    // ─── INTERNAL STATE ────────────────────────────────────────────────────
    private bool _podiumReached  = false;
    private bool _anchorFired    = false;
    private bool _notesVisible   = false;
    private bool _waitingForDone = false;
    private bool _phase4Done     = false;

    private float _triggerCooldown = 0f;
    private const float TRIGGER_COOLDOWN = 0.6f;

    // NotesBuilder found automatically at Start
    private NotesBuilder _notesBuilder;

    // ───────────────────────────────────────────────────────────────────────
    void Start()
    {
        _notesBuilder = GetComponent<NotesBuilder>();
        if (_notesBuilder == null)
            Debug.LogError("[M2] NotesBuilder component not found on this GameObject! Add it.");

        // Hide all UI on load
        SetActive(notificationUI, false);
        SetActive(donePromptUI,   false);
        SetActive(completionUI,   false);

        // Lighting initial state
        if (audienceLight)
        {
            audienceLight.color     = new Color(0.38f, 0.47f, 0.75f);
            audienceLight.intensity = 0.7f;
        }
        if (presenterSpotlight)
        {
            presenterSpotlight.color     = new Color(1f, 0.88f, 0.65f);
            presenterSpotlight.intensity = 0.2f;
        }

        // Audio initial volumes
        if (heartbeatSource)   { heartbeatSource.volume   = 0f; heartbeatSource.loop = true; }
        if (calmAmbientSource) { calmAmbientSource.volume = 0f; calmAmbientSource.loop = true; }

        // Pre-fill UI text
        SetText(notificationText, "⏱  Your presentation begins in 2 minutes.");
        SetText(donePromptText,   "Press trigger when finished  ▶");
        SetText(completionText,
            "Module 2 Complete\n\n" +
            "You have internalized the anchor.\n" +
            "The lever was never the source.\n" +
            "You are.");

        if (playerMovement != null)
            playerMovement.canMove = false;

        StartCoroutine(Phase1_StressActivation());
    }

    // ───────────────────────────────────────────────────────────────────────
    void Update()
    {
        _triggerCooldown -= Time.deltaTime;
        bool triggerPressed = _triggerCooldown <= 0f && XRTriggerPressed();

        if (_podiumReached && !_anchorFired && triggerPressed)
        {
            _anchorFired = true;
            _triggerCooldown = TRIGGER_COOLDOWN;
        }

        if (_waitingForDone && !_phase4Done && triggerPressed)
        {
            _phase4Done = true;
            _triggerCooldown = TRIGGER_COOLDOWN;
        }

        // TEMP DEBUG — remove before build
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("[DEBUG] Space pressed — forcing notes visible");
            if (_notesBuilder != null)
                _notesBuilder.ShowNotes();
            else
                Debug.LogError("[DEBUG] NotesBuilder is null — add NotesBuilder.cs to this GameObject");
        }
    }

    // ─────────────────────────────────────────────────────────────────────
    // PHASE 1 — STRESS ACTIVATION
    // ─────────────────────────────────────────────────────────────────────
    IEnumerator Phase1_StressActivation()
    {
        Debug.Log("[M2] Phase 1 started — movement LOCKED");

        yield return new WaitForSeconds(1.5f);

        SetActive(slideScreen,    true);
        SetText(slideTitleText,   "Introduction to Design Thinking");
        SetActive(notificationUI, true);

        yield return StartCoroutine(PlayClip(clip_PresentationBegins));
        yield return new WaitForSeconds(0.5f);

        if (heartbeatSource) heartbeatSource.Play();
        StartCoroutine(FadeAudio(heartbeatSource, 0f, 0.3f, 3f));

        yield return StartCoroutine(PlayClip(clip_TakeABreath));
        yield return new WaitForSeconds(0.5f);
        yield return StartCoroutine(PlayClip(clip_YouKnowThis));

        yield return new WaitForSeconds(6f);

        yield return StartCoroutine(FadeAudio(heartbeatSource, 0.3f, 0f, 2f));

        SetActive(notificationUI, false);

        if (playerMovement != null)
            playerMovement.canMove = true;

        yield return StartCoroutine(PlayClip(clip_WalkToPodium));  // ← NEW

        Debug.Log("[M2] Phase 1 done — movement UNLOCKED — waiting for podium trigger...");

        yield return new WaitUntil(() => _podiumReached);

        yield return StartCoroutine(Phase2_NoLever());
    }

    // ─────────────────────────────────────────────────────────────────────
    // Called by PodiumTrigger.cs
    // ─────────────────────────────────────────────────────────────────────
    public void OnPodiumReached()
    {
        if (_podiumReached) return;
        Debug.Log("[M2] Podium reached — Phase 2 unlocked");
        _podiumReached = true;
    }

    // ─────────────────────────────────────────────────────────────────────
    // PHASE 2 — NO LEVER
    // ─────────────────────────────────────────────────────────────────────
    IEnumerator Phase2_NoLever()
    {
        Debug.Log("[M2] Phase 2 — No Lever");

        yield return new WaitForSeconds(1f);

        yield return StartCoroutine(PlayClip(clip_RememberTheLever));
        yield return new WaitForSeconds(0.8f);
        yield return StartCoroutine(PlayClip(clip_SayYourWord));
        yield return new WaitForSeconds(0.8f);
        yield return StartCoroutine(PlayClip(clip_NoOneSees));

        _triggerCooldown = 1.5f;

        // Notes countdown runs in parallel
        StartCoroutine(NotesCountdown());

        float elapsed = 0f;
        while (!_anchorFired && elapsed < 30f)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        yield return StartCoroutine(Phase3_StateShift());
    }

    // ─────────────────────────────────────────────────────────────────────
    // Runs in parallel — waits then shows notes
    // ─────────────────────────────────────────────────────────────────────
    IEnumerator NotesCountdown()
    {
        Debug.Log($"[M2] Notes will appear in {notesDelayAfterPodium}s");
        yield return new WaitForSeconds(notesDelayAfterPodium);
        yield return StartCoroutine(Phase4_PresenterNotes());
    }

    // ─────────────────────────────────────────────────────────────────────
    // PHASE 3 — STATE SHIFT
    // ─────────────────────────────────────────────────────────────────────
    IEnumerator Phase3_StateShift()
    {
        Debug.Log("[M2] Phase 3 — State Shift");

        StartCoroutine(PulseLight(presenterSpotlight, 0.9f, 0.6f));

        StartCoroutine(TransitionLight(audienceLight,
            new Color(0.38f, 0.47f, 0.75f), new Color(0.05f, 0.05f, 0.1f),
            0.7f, 0.08f, 3.5f));

        StartCoroutine(TransitionLight(presenterSpotlight,
            new Color(1f, 0.88f, 0.65f), new Color(1f, 0.82f, 0.45f),
            0.2f, 1.8f, 3.5f));

        if (calmAmbientSource) calmAmbientSource.Play();
        StartCoroutine(FadeAudio(calmAmbientSource, 0f, 0.25f, 3f));

        yield return new WaitForSeconds(2f);
        yield return StartCoroutine(PlayClip(clip_ThereItIs));
        yield return new WaitForSeconds(1f);
        yield return StartCoroutine(PlayClip(clip_ThatShiftIsReal));
        yield return new WaitForSeconds(0.8f);
        yield return StartCoroutine(PlayClip(clip_YouDidThat));
        yield return new WaitForSeconds(4f);

        yield return new WaitUntil(() => _notesVisible || _phase4Done);
    }

    // ─────────────────────────────────────────────────────────────────────
    // PHASE 4 — PRESENTER NOTES
    // ─────────────────────────────────────────────────────────────────────
    IEnumerator Phase4_PresenterNotes()
    {
        Debug.Log("[M2] Phase 4 — Presenter Notes");

        if (_notesBuilder != null)
            _notesBuilder.ShowNotes();
        else
            Debug.LogError("[M2] NotesBuilder missing — cannot show notes");

        _notesVisible = true;

        yield return new WaitForSeconds(0.5f);
        yield return StartCoroutine(PlayClip(clip_NotesInFront));

        SetActive(donePromptUI, true);
        _waitingForDone  = true;
        _triggerCooldown = 1.5f;

        float elapsed = 0f;
        while (!_phase4Done && elapsed < 90f)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        _waitingForDone = false;
        SetActive(donePromptUI, false);

        yield return StartCoroutine(PlayClip(clip_TakeItSlide));
        yield return new WaitForSeconds(1f);

        if (_notesBuilder != null)
            _notesBuilder.HideNotes();

        _notesVisible = false;

        yield return StartCoroutine(Phase5_Complete());
    }

    // ─────────────────────────────────────────────────────────────────────
    // PHASE 5 — MODULE COMPLETE
    // ─────────────────────────────────────────────────────────────────────
    IEnumerator Phase5_Complete()
    {
        Debug.Log("[M2] Phase 5 — Module Complete");

        yield return new WaitForSeconds(1f);
        yield return StartCoroutine(PlayClip(clip_ModuleComplete));

        SetActive(completionUI, true);
        yield return new WaitForSeconds(4f);

        if (!string.IsNullOrEmpty(nextSceneName))
            SceneManager.LoadScene(nextSceneName);
    }

    // ─────────────────────────────────────────────────────────────────────
    // HELPERS
    // ─────────────────────────────────────────────────────────────────────
    bool XRTriggerPressed()
    {
        var devices = new List<InputDevice>();
        InputDevices.GetDevicesWithCharacteristics(
            InputDeviceCharacteristics.Controller |
            InputDeviceCharacteristics.HeldInHand,
            devices);
        foreach (var device in devices)
            if (device.TryGetFeatureValue(CommonUsages.triggerButton, out bool pressed) && pressed)
                return true;
        return false;
    }

    IEnumerator PlayClip(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogWarning("[M2] Clip not assigned — skipping (2s pause).");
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
        { src.volume = Mathf.Lerp(from, to, t / duration); yield return null; }
        src.volume = to;
        if (to <= 0f) src.Stop();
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
        l.color = toCol; l.intensity = toInt;
    }

    IEnumerator PulseLight(Light l, float peak, float dur)
    {
        if (l == null) yield break;
        float start = l.intensity, half = dur * 0.5f;
        for (float t = 0; t < half; t += Time.deltaTime)
        { l.intensity = Mathf.Lerp(start, peak, t / half); yield return null; }
        for (float t = 0; t < half; t += Time.deltaTime)
        { l.intensity = Mathf.Lerp(peak, start, t / half); yield return null; }
        l.intensity = start;
    }

    void SetActive(GameObject go, bool state) { if (go != null) go.SetActive(state); }
    void SetText(TMP_Text t, string s)        { if (t  != null) t.text = s; }
}