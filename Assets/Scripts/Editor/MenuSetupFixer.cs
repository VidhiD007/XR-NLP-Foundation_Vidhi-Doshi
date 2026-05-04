using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Attach this to your Canvas GameObject.
/// It ensures the canvas is always visible in the headset and
/// stays in front of the player at runtime.
/// </summary>
[RequireComponent(typeof(Canvas))]
public class XRCanvasSetup : MonoBehaviour
{
    [Header("Positioning")]
    [Tooltip("Distance in front of the player (metres)")]
    public float distanceFromPlayer = 2f;

    [Tooltip("Height offset from eye level")]
    public float heightOffset = 0f;

    [Tooltip("Follow the player? Set false if canvas should stay fixed in world.")]
    public bool followPlayer = false;

    [Header("References (auto-found if blank)")]
    public Camera eventCamera;

    Canvas _canvas;
    bool _positioned = false;

    void Awake()
    {
        _canvas = GetComponent<Canvas>();

        // ── Ensure World Space ──────────────────────────────────────
        _canvas.renderMode = RenderMode.WorldSpace;

        // ── Find and assign CenterEyeAnchor as event camera ─────────
        if (eventCamera == null)
        {
            GameObject centerEye = GameObject.Find("CenterEyeAnchor");
            if (centerEye != null)
            {
                eventCamera = centerEye.GetComponent<Camera>();
            }
            // Fallback to main camera
            if (eventCamera == null)
                eventCamera = Camera.main;
        }

        if (eventCamera != null)
        {
            _canvas.worldCamera = eventCamera;
            Debug.Log("[XRCanvasSetup] Event camera set to: " + eventCamera.name);
        }
        else
        {
            Debug.LogWarning("[XRCanvasSetup] Could not find CenterEyeAnchor or Main Camera!");
        }

        // ── Ensure OVRRaycaster (not GraphicRaycaster) ───────────────
        GraphicRaycaster gr = GetComponent<GraphicRaycaster>();
        if (gr != null) Destroy(gr);

        //OVRRaycaster ovrRay = GetComponent<OVRRaycaster>();
        //if (ovrRay == null) gameObject.AddComponent<OVRRaycaster>();

        // ── Ensure all graphics have raycast target on ───────────────
        foreach (Graphic g in GetComponentsInChildren<Graphic>(true))
            g.raycastTarget = true;

        // ── Ensure all buttons are interactable ──────────────────────
        foreach (Button b in GetComponentsInChildren<Button>(true))
            b.interactable = true;
    }

    void Start()
    {
        PositionInFrontOfPlayer();
    }

    void PositionInFrontOfPlayer()
    {
        if (eventCamera == null) return;

        Vector3 forward = eventCamera.transform.forward;
        forward.y = 0;
        forward.Normalize();

        Vector3 targetPos = eventCamera.transform.position
            + forward * distanceFromPlayer
            + Vector3.up * heightOffset;

        transform.position = targetPos;
        transform.rotation = Quaternion.LookRotation(forward);
        transform.localScale = new Vector3(0.002f, 0.002f, 0.002f);

        _positioned = true;
        Debug.Log("[XRCanvasSetup] Canvas positioned at: " + targetPos);
    }

    void Update()
    {
        if (followPlayer && eventCamera != null)
        {
            PositionInFrontOfPlayer();
        }
    }
}