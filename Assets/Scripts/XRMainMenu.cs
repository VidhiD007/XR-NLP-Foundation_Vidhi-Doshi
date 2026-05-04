using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class XRMainMenu : MonoBehaviour
{
    [Header("Scene name - must match Build Settings exactly")]
    public string module1Scene = "Module 1";

    [Header("Distance in front of player (metres)")]
    public float panelDistance = 2.5f;

    [Header("Move menu up or down from eye level")]
    public float verticalOffset = 0f;

    private GameObject _main;
    private GameObject _about;
    private GameObject _credits;
    private Font _font;

    static readonly Color BG    = new Color(0.06f, 0.07f, 0.10f, 0.97f);
    static readonly Color WHITE = new Color(0.93f, 0.95f, 1.00f);
    static readonly Color DIM   = new Color(0.45f, 0.55f, 0.72f);
    static readonly Color BLUE  = new Color(0.28f, 0.60f, 1.00f);
    static readonly Color GREEN = new Color(0.18f, 0.85f, 0.47f);
    static readonly Color RED   = new Color(1.00f, 0.35f, 0.35f);
    static readonly Color GOLD  = new Color(1.00f, 0.80f, 0.30f);

    void Start()
    {
        _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        EnsureEventSystem();
        StartCoroutine(Spawn());
    }

    IEnumerator Spawn()
    {
        yield return null;
        yield return null;

        Camera cam = Camera.main ?? FindFirstObjectByType<Camera>();
        if (cam == null) { Debug.LogError("[XRMainMenu] No camera found."); yield break; }

        Vector3 fwd = cam.transform.forward;
        fwd.y = 0f;
        if (fwd.sqrMagnitude < 0.01f) fwd = Vector3.forward;
        fwd.Normalize();

        Vector3 pos = cam.transform.position
                    + fwd * panelDistance
                    + Vector3.up * verticalOffset;

        GameObject canvasGO = new GameObject("XRMenu_Canvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvasGO.AddComponent<GraphicRaycaster>();

        RectTransform crt = canvasGO.GetComponent<RectTransform>();
        crt.sizeDelta  = new Vector2(900f, 560f);
        crt.localScale = Vector3.one * 0.002f;

        canvasGO.transform.position = pos;
        canvasGO.transform.rotation = Quaternion.LookRotation(fwd);

        _main    = BuildMain(canvasGO.transform);
        _about   = BuildAbout(canvasGO.transform);
        _credits = BuildCredits(canvasGO.transform);

        _about.SetActive(false);
        _credits.SetActive(false);
    }

    // -------------------------------------------------------------------------
    // MAIN PANEL
    // -------------------------------------------------------------------------
    GameObject BuildMain(Transform root)
    {
        GameObject p = MakePanel(root, BG);
        TopBar(p.transform, BLUE);

        // Left side - title and description
        GameObject left = MakeColumn(p.transform, new Vector2(50f, 40f), new Vector2(-380f, -40f));
        MakeLabel(left.transform, "XR NLP FOUNDATIONS  ·  PROTOTYPE 1", 11, BLUE, FontStyle.Bold, TextAnchor.MiddleLeft, 18f);
        MakeSpacer(left.transform, 6f);
        MakeLabel(left.transform, "Anchoring Technique\nTraining", 34, WHITE, FontStyle.Bold, TextAnchor.MiddleLeft, 90f);
        MakeSpacer(left.transform, 8f);
        MakeLabel(left.transform, "Directed Research  ·  Vidhi Doshi", 13, DIM, FontStyle.Italic, TextAnchor.MiddleLeft, 20f);
        MakeSpacer(left.transform, 14f);
        MakeDivider(left.transform);
        MakeSpacer(left.transform, 14f);
        MakeLabel(left.transform,
            "An immersive VR & Mixed Reality experience\n" +
            "teaching the anchoring technique from NLP\n" +
            "to build confidence before job interviews.",
            14, DIM, FontStyle.Normal, TextAnchor.UpperLeft, 68f);

        // Right side - buttons
        GameObject right = MakeColumn(p.transform, new Vector2(540f, 40f), new Vector2(-40f, -40f));
        MakeSpacer(right.transform, 16f);
        MakeButton(right.transform, "▶   Start Training", GREEN, DoStart);
        MakeSpacer(right.transform, 12f);
        MakeButton(right.transform, "ℹ   About",          BLUE,  DoAbout);
        MakeSpacer(right.transform, 12f);
        MakeButton(right.transform, "★   Credits",        GOLD,  DoCredits);
        MakeSpacer(right.transform, 12f);
        MakeButton(right.transform, "✕   Exit",           RED,   DoExit);
        MakeSpacer(right.transform, 18f);
        MakeDivider(right.transform);
        MakeSpacer(right.transform, 8f);
        MakeLabel(right.transform, "Point ray · Pull trigger to select", 12, DIM, FontStyle.Normal, TextAnchor.MiddleCenter, 18f);

        return p;
    }

    // -------------------------------------------------------------------------
    // ABOUT PANEL
    // -------------------------------------------------------------------------
    GameObject BuildAbout(Transform root)
    {
        GameObject p = MakePanel(root, BG);
        TopBar(p.transform, BLUE);

        GameObject col = MakeColumn(p.transform, new Vector2(60f, 30f), new Vector2(-60f, -30f));

        MakeSpacer(col.transform, 10f);
        MakeLabel(col.transform, "About This Experience", 26, WHITE, FontStyle.Bold, TextAnchor.MiddleLeft, 36f);
        MakeDivider(col.transform);
        MakeSpacer(col.transform, 10f);

        MakeLabel(col.transform,
            "XR NLP Foundations is an immersive training experience designed to teach " +
            "the Anchoring Technique from Neuro-Linguistic Programming. Anchoring allows " +
            "you to deliberately access peak emotional states — confidence, calm, and focus " +
            "— exactly when you need them most, such as walking into a high-pressure job interview.",
            15, DIM, FontStyle.Normal, TextAnchor.UpperLeft, 110f);

        MakeSpacer(col.transform, 8f);
        MakeDivider(col.transform);
        MakeSpacer(col.transform, 8f);

        MakeLabel(col.transform, "Inspired by", 12, BLUE, FontStyle.Bold, TextAnchor.MiddleLeft, 18f);
        MakeLabel(col.transform,
            "\"The Ultimate Introduction to NLP: How to Build a Successful Life\"",
            16, WHITE, FontStyle.Italic, TextAnchor.UpperLeft, 48f);
        MakeLabel(col.transform,
            "Richard Bandler  ·  Alessio Roberti  ·  Owen Fitzpatrick",
            13, DIM, FontStyle.Normal, TextAnchor.UpperLeft, 22f);

        MakeSpacer(col.transform, 8f);
        MakeDivider(col.transform);
        MakeSpacer(col.transform, 8f);

        MakeLabel(col.transform, "4 Modules", 12, BLUE, FontStyle.Bold, TextAnchor.MiddleLeft, 18f);
        MakeLabel(col.transform,
            "Modules 1 & 2  —  Guided anchoring (VR)\n" +
            "Module 3          —  Personal anchor creation (Mixed Reality)\n" +
            "Module 4          —  In-person interview session",
            14, DIM, FontStyle.Normal, TextAnchor.UpperLeft, 62f);

        MakeSpacer(col.transform, 14f);
        MakeButton(col.transform, "←   Back", BLUE, DoBack);

        return p;
    }

    // -------------------------------------------------------------------------
    // CREDITS PANEL
    // -------------------------------------------------------------------------
    GameObject BuildCredits(Transform root)
    {
        GameObject p = MakePanel(root, BG);
        TopBar(p.transform, GOLD);

        GameObject col = MakeColumn(p.transform, new Vector2(60f, 30f), new Vector2(-60f, -30f));

        MakeSpacer(col.transform, 30f);
        MakeLabel(col.transform, "Credits", 28, WHITE, FontStyle.Bold, TextAnchor.MiddleCenter, 40f);
        MakeDivider(col.transform);
        MakeSpacer(col.transform, 36f);

        MakeLabel(col.transform, "DESIGNER  ·  RESEARCHER  ·  DEVELOPER",
            11, GOLD, FontStyle.Bold, TextAnchor.MiddleCenter, 16f);
        MakeSpacer(col.transform, 8f);
        MakeLabel(col.transform, "Vidhi Doshi",
            32, WHITE, FontStyle.Bold, TextAnchor.MiddleCenter, 44f);

        MakeSpacer(col.transform, 36f);
        MakeDivider(col.transform);
        MakeSpacer(col.transform, 36f);

        MakeLabel(col.transform, "FACULTY GUIDE  ·  DIRECTED RESEARCH",
            11, BLUE, FontStyle.Bold, TextAnchor.MiddleCenter, 16f);
        MakeSpacer(col.transform, 8f);
        MakeLabel(col.transform, "Prof. John Bruneau",
            28, WHITE, FontStyle.Bold, TextAnchor.MiddleCenter, 40f);

        MakeSpacer(col.transform, 36f);
        MakeDivider(col.transform);
        MakeSpacer(col.transform, 12f);

        MakeLabel(col.transform, "XR NLP Foundations  ·  Prototype 1  ·  v0.1",
            12, DIM, FontStyle.Italic, TextAnchor.MiddleCenter, 20f);
        MakeSpacer(col.transform, 12f);
        MakeButton(col.transform, "←   Back", BLUE, DoBack);

        return p;
    }

    // -------------------------------------------------------------------------
    // ACTIONS
    // -------------------------------------------------------------------------
    void DoStart()   => SceneManager.LoadScene(module1Scene);
    void DoAbout()   { _main.SetActive(false); _about.SetActive(true); }
    void DoCredits() { _main.SetActive(false); _credits.SetActive(true); }
    void DoBack()    { _about.SetActive(false); _credits.SetActive(false); _main.SetActive(true); }
    void DoExit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // -------------------------------------------------------------------------
    // UI HELPERS
    // -------------------------------------------------------------------------
    static GameObject MakePanel(Transform parent, Color bg)
    {
        GameObject go = new GameObject("Panel");
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        go.AddComponent<Image>().color = bg;
        return go;
    }

    static void TopBar(Transform parent, Color color)
    {
        GameObject go = new GameObject("TopBar");
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(1, 1);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.sizeDelta = new Vector2(0, 4f);
        rt.anchoredPosition = Vector2.zero;
        go.AddComponent<Image>().color = color;
    }

    static GameObject MakeColumn(Transform parent, Vector2 offsetMin, Vector2 offsetMax)
    {
        GameObject go = new GameObject("Column");
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;
        VerticalLayoutGroup v = go.AddComponent<VerticalLayoutGroup>();
        v.spacing = 0;
        v.childAlignment = TextAnchor.UpperLeft;
        v.childControlWidth = true;
        v.childForceExpandWidth = true;
        v.childControlHeight = false;
        v.childForceExpandHeight = false;
        return go;
    }

    void MakeButton(Transform parent, string text, Color color,
                    UnityEngine.Events.UnityAction action)
    {
        GameObject go = new GameObject("Btn_" + text);
        go.transform.SetParent(parent, false);

        Color bg = Color.Lerp(color, Color.black, 0.82f);
        Image img = go.AddComponent<Image>();
        img.color = bg;

        Button btn = go.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor      = bg;
        cb.highlightedColor = Color.Lerp(bg, color, 0.35f);
        cb.pressedColor     = Color.Lerp(bg, color, 0.60f);
        cb.selectedColor    = bg;
        cb.fadeDuration     = 0.07f;
        btn.colors = cb;
        btn.onClick.AddListener(action);

        GameObject bar = new GameObject("Bar");
        bar.transform.SetParent(go.transform, false);
        RectTransform brt = bar.AddComponent<RectTransform>();
        brt.anchorMin = Vector2.zero;
        brt.anchorMax = new Vector2(0, 1);
        brt.pivot = new Vector2(0, 0.5f);
        brt.sizeDelta = new Vector2(4f, 0);
        brt.anchoredPosition = Vector2.zero;
        bar.AddComponent<Image>().color = color;

        GameObject tgo = new GameObject("Text");
        tgo.transform.SetParent(go.transform, false);
        RectTransform trt = tgo.AddComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = new Vector2(18f, 0);
        trt.offsetMax = new Vector2(-12f, 0);
        Text t = tgo.AddComponent<Text>();
        t.text = text;
        t.font = _font;
        t.fontSize = 20;
        t.fontStyle = FontStyle.Bold;
        t.color = color;
        t.alignment = TextAnchor.MiddleLeft;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;

        LayoutElement le = go.AddComponent<LayoutElement>();
        le.preferredHeight = 54f;
        le.flexibleWidth = 1f;
    }

    void MakeLabel(Transform parent, string text, int size, Color color,
                   FontStyle style, TextAnchor anchor, float height)
    {
        GameObject go = new GameObject("Label");
        go.transform.SetParent(parent, false);
        go.AddComponent<RectTransform>().sizeDelta = new Vector2(0, height);
        Text t = go.AddComponent<Text>();
        t.text = text;
        t.font = _font;
        t.fontSize = size;
        t.fontStyle = style;
        t.color = color;
        t.alignment = anchor;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        LayoutElement le = go.AddComponent<LayoutElement>();
        le.preferredHeight = height;
        le.flexibleWidth = 1f;
    }

    static void MakeDivider(Transform parent)
    {
        GameObject go = new GameObject("Divider");
        go.transform.SetParent(parent, false);
        go.AddComponent<RectTransform>().sizeDelta = new Vector2(0, 1f);
        go.AddComponent<Image>().color = new Color(1, 1, 1, 0.08f);
        LayoutElement le = go.AddComponent<LayoutElement>();
        le.preferredHeight = 1f;
        le.flexibleWidth = 1f;
    }

    static void MakeSpacer(Transform parent, float h)
    {
        GameObject go = new GameObject("Spacer");
        go.transform.SetParent(parent, false);
        go.AddComponent<RectTransform>().sizeDelta = new Vector2(0, h);
        LayoutElement le = go.AddComponent<LayoutElement>();
        le.preferredHeight = h;
        le.flexibleWidth = 1f;
    }

    static void EnsureEventSystem()
    {
        if (FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() != null) return;
        GameObject es = new GameObject("EventSystem");
        es.AddComponent<UnityEngine.EventSystems.EventSystem>();
        es.AddComponent<UnityEngine.XR.Interaction.Toolkit.UI.XRUIInputModule>();
    }
}