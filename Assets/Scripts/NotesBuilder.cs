using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// NotesBuilder.cs
/// Attach to Module2Sequence GameObject.
/// Call ShowNotes() from Module2Sequence when needed.
/// Builds the entire floating notes UI from scratch in code.
/// No manual Canvas setup required.
/// </summary>
public class NotesBuilder : MonoBehaviour
{
    [Header("Assign This")]
    public Camera playerCamera;

    [Header("Position Above Podium")]
    public Vector3 notesWorldPosition = new Vector3(0f, 1.8f, 7.5f);
    public Vector3 notesRotation      = new Vector3(0f, 180f, 0f);

    [Header("Appearance")]
    public float panelWidth  = 1.2f;
    public float panelHeight = 0.7f;
    public int   fontSize    = 18;

    // Built at runtime
    private GameObject _canvasGO;
    private TMP_Text   _tmp;
    private bool       _built = false;

    private string _notesText =
        "So I want to start with something that might sound a little counterintuitive.\n\n" +
        "Design thinking isn't about having the right answer. It's about being comfortable " +
        "sitting with the wrong one long enough to learn something from it.\n\n" +
        "When we started this project, we thought we knew what the problem was. " +
        "We were wrong. And that's not a failure — that's literally step one.\n\n" +
        "The first round of user interviews completely changed our direction. " +
        "People weren't struggling with what we assumed they were struggling with. " +
        "They had a different problem. A quieter one. One they hadn't even named yet.\n\n" +
        "And that's the thing about empathy in design — you don't go in to confirm what you think. " +
        "You go in to be surprised. If you're not surprised, you weren't really listening.\n\n" +
        "So we went back. Reframed the brief. Started over with a question that actually " +
        "fit the people we were designing for. And what you're seeing today came from that moment — " +
        "not from our first idea, but from our willingness to let go of it.";

    void Start()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;

        BuildNotesUI();
        _canvasGO.SetActive(false); // hidden until ShowNotes() is called
    }

    void BuildNotesUI()
    {
        // ── 1. Canvas ──────────────────────────────────────────
        _canvasGO = new GameObject("NotesCanvas_Built");
        Canvas canvas = _canvasGO.AddComponent<Canvas>();
        canvas.renderMode    = RenderMode.WorldSpace;
        canvas.worldCamera   = playerCamera;

        _canvasGO.AddComponent<GraphicRaycaster>();

        // Position and rotation
        _canvasGO.transform.position = notesWorldPosition;
        _canvasGO.transform.rotation = Quaternion.Euler(notesRotation);
        _canvasGO.transform.localScale = new Vector3(0.001f, 0.001f, 0.001f);

        // Canvas size in pixels (scaled down by 0.001 = metres)
        RectTransform canvasRT = _canvasGO.GetComponent<RectTransform>();
        canvasRT.sizeDelta = new Vector2(
            panelWidth  / 0.001f,   // 1200 pixels = 1.2m at scale 0.001
            panelHeight / 0.001f    // 700 pixels  = 0.7m
        );

        // ── 2. Background Panel ────────────────────────────────
        GameObject panelGO = new GameObject("Panel");
        panelGO.transform.SetParent(_canvasGO.transform, false);

        Image bg = panelGO.AddComponent<Image>();
        bg.color = new Color(0.05f, 0.05f, 0.05f, 0.92f); // dark background

        RectTransform panelRT = panelGO.GetComponent<RectTransform>();
        panelRT.anchorMin  = Vector2.zero;
        panelRT.anchorMax  = Vector2.one;
        panelRT.offsetMin  = Vector2.zero;
        panelRT.offsetMax  = Vector2.zero;

        // ── 3. TMP Text ────────────────────────────────────────
        GameObject textGO = new GameObject("NotesText");
        textGO.transform.SetParent(panelGO.transform, false);

        _tmp = textGO.AddComponent<TextMeshProUGUI>();
        _tmp.text      = _notesText;
        _tmp.fontSize  = fontSize;
        _tmp.color     = Color.white;
        _tmp.alignment = TextAlignmentOptions.TopLeft;
        _tmp.enableWordWrapping = true;
        _tmp.overflowMode = TextOverflowModes.Overflow;

        RectTransform textRT = textGO.GetComponent<RectTransform>();
        textRT.anchorMin  = Vector2.zero;
        textRT.anchorMax  = Vector2.one;
        textRT.offsetMin  = new Vector2(40f, 40f);   // padding
        textRT.offsetMax  = new Vector2(-40f, -40f);

        _built = true;
        Debug.Log("[NotesBuilder] UI built successfully at " + notesWorldPosition);
    }

    // ── PUBLIC API ─────────────────────────────────────────────

    public void ShowNotes()
    {
        if (!_built) BuildNotesUI();
        _canvasGO.SetActive(true);
        Debug.Log("[NotesBuilder] Notes shown");
    }

    public void HideNotes()
    {
        if (_canvasGO != null)
            _canvasGO.SetActive(false);
        Debug.Log("[NotesBuilder] Notes hidden");
    }

    // TEMP DEBUG — remove before build
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("[NotesBuilder] Space pressed — forcing notes visible");
            ShowNotes();
        }
    }
}
