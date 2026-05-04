using System.Collections;
using UnityEngine;
using TMPro;

/// <summary>
/// FloatingNotes.cs
/// ─────────────────────────────────────────────────────────────
/// Attach this to any GameObject in Module 2's scene (e.g. a
/// child of Module2Sequence, or directly on PresenterNotesCanvas).
///
/// What it does:
///   1. Listens for Module2Sequence to reach the "NotesInFront"
///      step (via TriggerNotes() — call this from Module2Sequence
///      when clip_NotesInFront finishes playing or starts playing).
///   2. Plays clip_NotesInFront on GuideVoice.
///   3. Simultaneously fades in the PresenterNotesCanvas.
///   4. Simultaneously plays/fades in the heartbeat audio.
///   5. Positions the canvas ~1.2 m in front of the player camera
///      and locks it there (world-space, lazy-follows gaze).
///   6. Exposes TriggerNotes() so Module2Sequence (or any other
///      script) can fire it at exactly the right moment.
/// ─────────────────────────────────────────────────────────────
/// </summary>
public class FloatingNotes : MonoBehaviour
{
    // ── INSPECTOR REFERENCES ──────────────────────────────────

    [Header("Player")]
    [Tooltip("Assign XR Origin's Main Camera here.")]
    public Camera playerCamera;

    [Header("Audio Sources")]
    [Tooltip("The GuideVoice AudioSource already in your scene.")]
    public AudioSource guideVoice;

    [Tooltip("The HeartbeatSource AudioSource already in your scene.")]
    public AudioSource heartbeatSource;

    [Header("Audio Clips")]
    [Tooltip("clip_NotesInFront — assign from your Audio folder.")]
    public AudioClip clipNotesInFront;

    [Tooltip("Your heartbeat clip (same one used elsewhere in Module 2).")]
    public AudioClip clipHeartbeat;

    [Header("UI")]
    [Tooltip("The PresenterNotesCanvas GameObject in your scene.")]
    public GameObject presenterNotesCanvas;

    [Tooltip("The TextMeshPro (TMP) component that holds the notes text.")]
    public TextMeshProUGUI presenterNotesText;

    [Header("Notes Content")]
    [Tooltip("The text that will appear as presenter notes.")]
    [TextArea(4, 12)]
    public string notesContent =
        "• Take a breath — you know this material.\n" +
        "• Open with your key point, not an apology.\n" +
        "• Make eye contact with the left side first.\n" +
        "• Your anchor word: say it now if you need it.\n" +
        "• Speak slower than feels natural.";

    [Header("Positioning")]
    [Tooltip("Distance in metres the canvas floats in front of the camera.")]
    public float distanceFromCamera = 1.2f;

    [Tooltip("Vertical offset so the panel sits just below eye line.")]
    public float verticalOffset = -0.15f;

    [Header("Fade Settings")]
    [Tooltip("Seconds for the canvas to fade in.")]
    public float fadeInDuration = 0.8f;

    [Tooltip("Seconds for the heartbeat to fade in.")]
    public float heartbeatFadeInDuration = 1.5f;

    [Tooltip("Target volume for the heartbeat while notes are visible.")]
    [Range(0f, 1f)]
    public float heartbeatTargetVolume = 0.35f;

    [Tooltip("How smoothly the canvas follows gaze (lower = lazier).")]
    [Range(0f, 10f)]
    public float followSpeed = 2f;

    // ── PRIVATE STATE ─────────────────────────────────────────

    private CanvasGroup _canvasGroup;
    private bool _notesVisible = false;
    private bool _triggered = false;

    // ── UNITY LIFECYCLE ───────────────────────────────────────

    void Awake()
    {
        // Grab or add a CanvasGroup so we can fade the canvas.
        if (presenterNotesCanvas != null)
        {
            _canvasGroup = presenterNotesCanvas.GetComponent<CanvasGroup>();
            if (_canvasGroup == null)
                _canvasGroup = presenterNotesCanvas.AddComponent<CanvasGroup>();

            // Start invisible and disabled.
            _canvasGroup.alpha = 0f;
            presenterNotesCanvas.SetActive(false);
        }

        // Pre-load text so it's ready when panel appears.
        if (presenterNotesText != null)
            presenterNotesText.text = notesContent;
    }

    void Start()
    {
        // Auto-find Main Camera if not assigned.
        if (playerCamera == null)
            playerCamera = Camera.main;

        // Make sure heartbeat starts silent (it may already be playing
        // from earlier in Module 2 — we just control volume here).
        if (heartbeatSource != null && clipHeartbeat != null)
        {
            if (!heartbeatSource.isPlaying)
            {
                heartbeatSource.clip = clipHeartbeat;
                heartbeatSource.loop = true;
                heartbeatSource.volume = 0f;
                heartbeatSource.Play();
            }
            else
            {
                // Already playing (from Module2Sequence) — just make
                // sure volume is zeroed so our fade works correctly.
                heartbeatSource.volume = 0f;
            }
        }
    }

    void Update()
    {
        // Lazy-follow: keep the canvas in front of the player while visible.
        if (_notesVisible && presenterNotesCanvas != null && playerCamera != null)
        {
            Vector3 targetPosition = playerCamera.transform.position
                + playerCamera.transform.forward * distanceFromCamera
                + Vector3.up * verticalOffset;

            presenterNotesCanvas.transform.position = Vector3.Lerp(
                presenterNotesCanvas.transform.position,
                targetPosition,
                Time.deltaTime * followSpeed
            );

            // Always face the player.
            presenterNotesCanvas.transform.LookAt(
                presenterNotesCanvas.transform.position +
                (presenterNotesCanvas.transform.position - playerCamera.transform.position)
            );
        }
    }

    // ── PUBLIC API ────────────────────────────────────────────

    /// <summary>
    /// Call this from Module2Sequence (or an animation event / timeline)
    /// when the guide audio reaches the "Notes In Front" beat.
    /// Everything fires simultaneously: audio + heartbeat + UI fade-in.
    /// </summary>
    public void TriggerNotes()
    {
        if (_triggered) return;   // Prevent double-triggering.
        _triggered = true;

        // Set canvas position immediately before fading in,
        // so it doesn't pop in from the origin.
        PlaceCanvasInFrontOfPlayer();

        StartCoroutine(PlayNotesRoutine());
    }

    /// <summary>
    /// Hides the presenter notes and fades out the heartbeat.
    /// Call this when the module step ends or the player is done reading.
    /// </summary>
    public void HideNotes()
    {
        if (!_notesVisible) return;
        StartCoroutine(HideNotesRoutine());
    }

    // ── PRIVATE HELPERS ───────────────────────────────────────

    void PlaceCanvasInFrontOfPlayer()
    {
        if (presenterNotesCanvas == null || playerCamera == null) return;

        Vector3 spawnPos = playerCamera.transform.position
            + playerCamera.transform.forward * distanceFromCamera
            + Vector3.up * verticalOffset;

        presenterNotesCanvas.transform.position = spawnPos;

        // Face the player.
        presenterNotesCanvas.transform.LookAt(
            spawnPos + (spawnPos - playerCamera.transform.position)
        );
    }

    IEnumerator PlayNotesRoutine()
    {
        // 1. Play the "Notes In Front" guide audio clip.
        if (guideVoice != null && clipNotesInFront != null)
        {
            guideVoice.Stop();
            guideVoice.PlayOneShot(clipNotesInFront);
        }

        // 2. Activate canvas (invisible for now — CanvasGroup alpha = 0).
        presenterNotesCanvas.SetActive(true);
        _notesVisible = true;

        // 3. Fade in the canvas AND heartbeat simultaneously.
        float elapsed = 0f;
        float heartbeatElapsed = 0f;

        while (elapsed < fadeInDuration || heartbeatElapsed < heartbeatFadeInDuration)
        {
            elapsed += Time.deltaTime;
            heartbeatElapsed += Time.deltaTime;

            // Canvas fade.
            if (_canvasGroup != null)
                _canvasGroup.alpha = Mathf.Clamp01(elapsed / fadeInDuration);

            // Heartbeat volume fade.
            if (heartbeatSource != null)
                heartbeatSource.volume = Mathf.Lerp(
                    0f,
                    heartbeatTargetVolume,
                    Mathf.Clamp01(heartbeatElapsed / heartbeatFadeInDuration)
                );

            yield return null;
        }

        // Guarantee final values.
        if (_canvasGroup != null) _canvasGroup.alpha = 1f;
        if (heartbeatSource != null) heartbeatSource.volume = heartbeatTargetVolume;
    }

    IEnumerator HideNotesRoutine()
    {
        float elapsed = 0f;
        float startAlpha = _canvasGroup != null ? _canvasGroup.alpha : 1f;
        float startVol = heartbeatSource != null ? heartbeatSource.volume : 0f;

        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeInDuration);

            if (_canvasGroup != null)
                _canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, t);

            if (heartbeatSource != null)
                heartbeatSource.volume = Mathf.Lerp(startVol, 0f, t);

            yield return null;
        }

        presenterNotesCanvas.SetActive(false);
        _notesVisible = false;

        if (heartbeatSource != null) heartbeatSource.Stop();
    }
}