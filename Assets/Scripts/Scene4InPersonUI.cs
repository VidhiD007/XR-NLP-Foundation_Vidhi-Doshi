using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.XR;

public class Scene4InPersonUI : MonoBehaviour
{
    public float distanceFromCamera = 2.0f;
    public string mainMenuScene = "MainMenu";

    private InputDevice _rightCtrl;
    private bool _prevBtn = false;

    void Start()
    {
        StartCoroutine(Build());
        TryBindController();

        InputDevices.deviceConnected += d =>
        {
            if ((d.characteristics & InputDeviceCharacteristics.Right) != 0 &&
                (d.characteristics & InputDeviceCharacteristics.Controller) != 0)
                _rightCtrl = d;
        };
    }

    void TryBindController()
    {
        var list = new List<InputDevice>();
        InputDevices.GetDevicesWithCharacteristics(
            InputDeviceCharacteristics.Right | InputDeviceCharacteristics.Controller, list);
        if (list.Count > 0)
            _rightCtrl = list[0];
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            SceneManager.LoadScene(mainMenuScene);
            return;
        }

        if (_rightCtrl.isValid)
        {
            bool btn = false;
            _rightCtrl.TryGetFeatureValue(CommonUsages.primaryButton, out btn);
            if (btn && !_prevBtn)
                SceneManager.LoadScene(mainMenuScene);
            _prevBtn = btn;
        }
    }

    IEnumerator Build()
    {
        yield return null;
        yield return null;

        Camera cam = Camera.main ?? FindObjectOfType<Camera>();
        if (cam == null) { Debug.LogError("[Scene4UI] No camera found."); yield break; }

        // ── Canvas fixed in world space ───────────────────────────────────
        GameObject canvasGO = new GameObject("S4_Canvas");
        canvasGO.transform.SetParent(null, false);

        // Raised 0.6 m up, nudged 0.3 m to the right
        Vector3 spawnPos = cam.transform.position
                         + cam.transform.forward * distanceFromCamera
                         + Vector3.up * 0.6f
                         + cam.transform.right * 0.3f;
        canvasGO.transform.position = spawnPos;

        // Face panel toward camera, keep it perfectly upright
        Vector3 lookDir = spawnPos - cam.transform.position;
        lookDir.y = 0f;
        if (lookDir != Vector3.zero)
            canvasGO.transform.rotation = Quaternion.LookRotation(lookDir);

        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvasGO.AddComponent<GraphicRaycaster>();

        RectTransform cRT = canvasGO.GetComponent<RectTransform>();
        cRT.sizeDelta  = new Vector2(800f, 620f);
        cRT.localScale = Vector3.one * 0.002f;

        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // ── Background ───────────────────────────────────────────────────
        MakeImage(canvasGO.transform, "BG",
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
            new Color(0.05f, 0.07f, 0.14f, 0.97f));

        GameObject stripe = new GameObject("Stripe");
        stripe.transform.SetParent(canvasGO.transform, false);
        RectTransform sRT = stripe.AddComponent<RectTransform>();
        sRT.anchorMin = new Vector2(0, 1); sRT.anchorMax = new Vector2(1, 1);
        sRT.pivot = new Vector2(0.5f, 1f);
        sRT.sizeDelta = new Vector2(0, 5f);
        sRT.anchoredPosition = Vector2.zero;
        stripe.AddComponent<Image>().color = new Color(0.35f, 0.65f, 1f, 1f);

        // ── Content ──────────────────────────────────────────────────────
        GameObject content = new GameObject("Content");
        content.transform.SetParent(canvasGO.transform, false);
        RectTransform ctRT = content.AddComponent<RectTransform>();
        ctRT.anchorMin = Vector2.zero; ctRT.anchorMax = Vector2.one;
        ctRT.offsetMin = new Vector2(32f, 18f);
        ctRT.offsetMax = new Vector2(-32f, -18f);

        VerticalLayoutGroup vlg = content.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 8f;
        vlg.childAlignment = TextAnchor.UpperLeft;
        vlg.childControlWidth = true;
        vlg.childControlHeight = false;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;
        vlg.padding = new RectOffset(6, 6, 6, 6);

        // Badge
        Row(content.transform, font,
            "◉  MODULE 4   ·   IN-PERSON SESSION",
            16, new Color(0.45f, 0.72f, 1f), FontStyle.Bold, TextAnchor.MiddleLeft, 26f);

        // Headline
        Row(content.transform, font,
            "This part happens face to face",
            36, new Color(0.95f, 0.97f, 1f), FontStyle.Bold, TextAnchor.MiddleLeft, 50f);

        Divider(content.transform);

        Row(content.transform, font,
            "Module 4 is conducted entirely in person. It is designed to give you a " +
            "realistic, full-circle experience of a real job interview — so you can " +
            "apply what you've learned whenever you need it.",
            18, new Color(0.62f, 0.70f, 0.82f), FontStyle.Normal, TextAnchor.UpperLeft, 64f);

        Divider(content.transform);

        Row(content.transform, font,
            "What to expect during the session:",
            17, new Color(0.80f, 0.88f, 1f), FontStyle.Bold, TextAnchor.UpperLeft, 26f);

        Row(content.transform, font,
            "✓   You'll be asked about your work experience and portfolio — exactly as in a real interview.",
            17, new Color(0.88f, 0.93f, 1f), FontStyle.Normal, TextAnchor.UpperLeft, 32f);

        Row(content.transform, font,
            "✓   Apply the anchoring technique you practised here — use it live during the session.",
            17, new Color(0.88f, 0.93f, 1f), FontStyle.Normal, TextAnchor.UpperLeft, 32f);

        Row(content.transform, font,
            "✓   The goal is a holistic understanding: learn it here, use it anywhere in real life.",
            17, new Color(0.88f, 0.93f, 1f), FontStyle.Normal, TextAnchor.UpperLeft, 32f);

        Row(content.transform, font,
            "✓   A feedback form will be given at the end of the session.",
            17, new Color(0.88f, 0.93f, 1f), FontStyle.Normal, TextAnchor.UpperLeft, 26f);

        Divider(content.transform);

        Row(content.transform, font,
            "Need more practice?  Return to any earlier module to rehearse the anchoring " +
            "technique before attending Module 4.",
            16, new Color(0.52f, 0.62f, 0.80f), FontStyle.Normal, TextAnchor.UpperLeft, 42f);

        Divider(content.transform);

        // ── Final note — A button instruction ────────────────────────────
        Row(content.transform, font,
            "When you are ready, press the  [A]  button on your right controller to return to the Main Menu.",
            19, new Color(0.28f, 0.90f, 0.50f), FontStyle.Bold, TextAnchor.MiddleCenter, 40f);

        Row(content.transform, font,
            "Best of luck!",
            22, new Color(0.82f, 0.88f, 1f), FontStyle.Italic, TextAnchor.MiddleCenter, 32f);

        Debug.Log("[Scene4UI] Canvas built at world position: " + spawnPos);
    }

    static void Row(Transform parent, Font font, string text,
                    int size, Color color, FontStyle style,
                    TextAnchor anchor, float height)
    {
        GameObject go = new GameObject("Row");
        go.transform.SetParent(parent, false);
        go.AddComponent<RectTransform>().sizeDelta = new Vector2(0f, height);

        Text t = go.AddComponent<Text>();
        t.text = text; t.font = font; t.fontSize = size;
        t.fontStyle = style; t.color = color; t.alignment = anchor;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow   = VerticalWrapMode.Overflow;

        LayoutElement le = go.AddComponent<LayoutElement>();
        le.preferredHeight = height; le.flexibleWidth = 1f;
    }

    static void Divider(Transform parent)
    {
        GameObject go = new GameObject("Divider");
        go.transform.SetParent(parent, false);
        go.AddComponent<RectTransform>().sizeDelta = new Vector2(0f, 1f);
        go.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0.12f);
        LayoutElement le = go.AddComponent<LayoutElement>();
        le.preferredHeight = 1f; le.flexibleWidth = 1f;
    }

    static void MakeImage(Transform parent, string name,
                           Vector2 anchorMin, Vector2 anchorMax,
                           Vector2 offsetMin, Vector2 offsetMax, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
        rt.offsetMin = offsetMin; rt.offsetMax = offsetMax;
        go.AddComponent<Image>().color = color;
    }
}