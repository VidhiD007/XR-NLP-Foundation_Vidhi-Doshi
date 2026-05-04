using UnityEngine;

/// <summary>
/// LeverBuilder.cs
/// Builds a gold glowing lever in code. No XR hands needed.
/// Player interacts by pressing the XR trigger button when close enough.
/// While trigger is held, lever rotates upward. Release = stops rotating.
/// Lever complete when shaft reaches target angle.
/// </summary>
public class LeverBuilder : MonoBehaviour
{
    [Header("─── SPAWN ───")]
    public Transform spawnPoint;

    [Header("─── APPEARANCE ───")]
    public Color baseColor   = new Color(0.4f,  0.3f,  0.05f);
    public Color shaftColor  = new Color(0.9f,  0.7f,  0.1f);
    public Color handleColor = new Color(1f,    0.88f, 0.2f);
    public Color glowColor   = new Color(1f,    0.92f, 0.3f);

    [Header("─── ROTATION ───")]
    public float startAngleX   =  50f;
    public float targetAngleX  = -50f;
    public float rotateSpeed   =  70f;
    public float snapThreshold =   5f;

    [Header("─── INTERACTION ───")]
    public float interactRadius = 1.8f;
    public Transform playerTransform;

    private GameObject _leverRoot;
    private GameObject _pivot;
    private Light      _handleLight;
    private bool       _complete  = false;
    private bool       _built     = false;
    private bool       _visible   = false;

    private bool _triggerHeld = false;
    private readonly System.Collections.Generic.List<UnityEngine.XR.InputDevice> _devices
        = new System.Collections.Generic.List<UnityEngine.XR.InputDevice>();

    public bool LeverComplete => _complete;

    void Update()
    {
        if (!_built || !_visible || _complete) return;

        if (playerTransform != null && _leverRoot != null)
        {
            float dist = Vector3.Distance(playerTransform.position, _leverRoot.transform.position);
            if (dist > interactRadius) return;
        }

        _triggerHeld = false;
        UnityEngine.XR.InputDevices.GetDevicesWithCharacteristics(
            UnityEngine.XR.InputDeviceCharacteristics.Controller |
            UnityEngine.XR.InputDeviceCharacteristics.HeldInHand,
            _devices);
        foreach (var d in _devices)
            if (d.TryGetFeatureValue(UnityEngine.XR.CommonUsages.triggerButton, out bool pressed) && pressed)
            { _triggerHeld = true; break; }

        if (!_triggerHeld) return;

        Vector3 cur  = _pivot.transform.localEulerAngles;
        float   curX = NormalizeAngle(cur.x);
        float   newX = Mathf.MoveTowards(curX, targetAngleX, rotateSpeed * Time.deltaTime);
        _pivot.transform.localEulerAngles = new Vector3(newX, 0f, 0f);

        if (_handleLight != null)
            _handleLight.intensity = 2f + Mathf.Sin(Time.time * 6f) * 0.5f;

        if (Mathf.Abs(newX - targetAngleX) <= snapThreshold)
        {
            _pivot.transform.localEulerAngles = new Vector3(targetAngleX, 0f, 0f);
            _complete = true;
            if (_handleLight != null)
            {
                _handleLight.color     = Color.white;
                _handleLight.intensity = 4f;
            }
            Debug.Log("[LeverBuilder] Lever complete!");
        }
    }

    public void ShowLever()
    {
        if (!_built) BuildLever();
        _leverRoot.SetActive(true);
        _visible = true;
        Debug.Log("[LeverBuilder] Lever shown");
    }

    public void HideLever()
    {
        if (_leverRoot != null) _leverRoot.SetActive(false);
        _visible = false;
    }

    void BuildLever()
    {
        Vector3 origin = spawnPoint != null ? spawnPoint.position : transform.position;

        _leverRoot = new GameObject("Lever_Root");
        _leverRoot.transform.position = origin;
        _leverRoot.SetActive(false);

        GameObject baseGO = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        baseGO.name = "Lever_Base";
        baseGO.transform.SetParent(_leverRoot.transform, false);
        baseGO.transform.localPosition = Vector3.zero;
        baseGO.transform.localScale    = new Vector3(0.18f, 0.025f, 0.18f);
        ApplyColor(baseGO, baseColor, emissive: false);
        Destroy(baseGO.GetComponent<CapsuleCollider>());

        GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        ring.name = "Lever_Ring";
        ring.transform.SetParent(_leverRoot.transform, false);
        ring.transform.localPosition = new Vector3(0f, 0.025f, 0f);
        ring.transform.localScale    = new Vector3(0.1f, 0.01f, 0.1f);
        ApplyColor(ring, glowColor, emissive: true);
        Destroy(ring.GetComponent<CapsuleCollider>());

        _pivot = new GameObject("Lever_Pivot");
        _pivot.transform.SetParent(_leverRoot.transform, false);
        _pivot.transform.localPosition    = new Vector3(0f, 0.035f, 0f);
        _pivot.transform.localEulerAngles = new Vector3(startAngleX, 0f, 0f);

        GameObject shaft = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        shaft.name = "Lever_Shaft";
        shaft.transform.SetParent(_pivot.transform, false);
        shaft.transform.localPosition = new Vector3(0f, 0.22f, 0f);
        shaft.transform.localScale    = new Vector3(0.04f, 0.22f, 0.04f);
        ApplyColor(shaft, shaftColor, emissive: false);
        Destroy(shaft.GetComponent<CapsuleCollider>());

        GameObject handle = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        handle.name = "Lever_Handle";
        handle.transform.SetParent(shaft.transform, false);
        handle.transform.localPosition = new Vector3(0f, 1.1f, 0f);
        handle.transform.localScale    = new Vector3(0.5f, 0.5f, 0.5f);
        ApplyColor(handle, handleColor, emissive: true);
        Destroy(handle.GetComponent<SphereCollider>());

        GameObject lightGO = new GameObject("Handle_Light");
        lightGO.transform.SetParent(handle.transform, false);
        lightGO.transform.localPosition = Vector3.zero;
        _handleLight             = lightGO.AddComponent<Light>();
        _handleLight.type        = LightType.Point;
        _handleLight.color       = glowColor;
        _handleLight.intensity   = 2f;
        _handleLight.range       = 1.2f;

        GameObject hintGO = new GameObject("Lever_Hint");
        hintGO.transform.SetParent(_leverRoot.transform, false);
        hintGO.transform.localPosition = new Vector3(0f, 0.9f, 0f);

        _built = true;
        Debug.Log("[LeverBuilder] Lever built at " + origin);
    }

    void ApplyColor(GameObject go, Color col, bool emissive)
    {
        var rend = go.GetComponent<Renderer>();
        if (rend == null) return;

        // Try URP Lit first, fall back to Built-in Standard, then Diffuse
        Shader shader = Shader.Find("Universal Render Pipeline/Lit")
                     ?? Shader.Find("Standard")
                     ?? Shader.Find("Diffuse");

        if (shader == null)
        {
            Debug.LogError("[LeverBuilder] No valid shader found! Check your render pipeline.");
            return;
        }

        Material mat = new Material(shader);

        // _BaseColor = URP, .color / _Color = Built-in; set both so it works either way
        mat.SetColor("_BaseColor", col);
        mat.color = col;

        if (emissive)
        {
            // Built-in emission
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", col * 2f);

            // URP emission
            mat.EnableKeyword("_EMISSIVE_COLOR_MAP");
            mat.SetColor("_EmissiveColor", col * 2f);
        }

        rend.material = mat;
    }

    float NormalizeAngle(float a)
    {
        if (a > 180f) a -= 360f;
        return a;
    }
}