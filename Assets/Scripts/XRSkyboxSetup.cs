using UnityEngine;

/// <summary>
/// Attach to any GameObject in MainMenu scene.
/// Creates a procedural deep-space / calm gradient skybox at runtime.
/// No extra assets needed.
///
/// HOW TO USE:
///   1. Attach this script to a GameObject (e.g. "Ambient").
///   2. In Window > Rendering > Lighting, set Environment > Skybox Material to None
///      so this script takes full control.
///   3. Press Play — a calming dark-blue gradient sky appears.
///
/// OPTIONAL BAKED OPTION:
///   If you prefer a baked material:
///   1. Create a new Material, set shader to "Skybox/Gradient" (or use the Skybox/6 Sided
///      shader with solid-colour textures).
///   2. Assign it in Lighting > Environment > Skybox Material.
///   3. Delete or disable this script.
/// </summary>
[ExecuteAlways]
public class XRSkyboxSetup : MonoBehaviour
{
    [Header("Sky Gradient")]
    [Tooltip("Top of the sky — deep space blue/indigo")]
    public Color skyTop    = new Color(0.02f, 0.04f, 0.12f);

    [Tooltip("Horizon — soft purple-blue")]
    public Color skyMiddle = new Color(0.06f, 0.10f, 0.28f);

    [Tooltip("Ground — very dark, so the floor fades out")]
    public Color skyBottom = new Color(0.01f, 0.02f, 0.06f);

    [Header("Ambient Light")]
    [Tooltip("Keeps the scene from going pitch black")]
    public Color ambientColor = new Color(0.08f, 0.12f, 0.22f);

    [Header("Fog (optional — hide scene edges)")]
    public bool  enableFog   = true;
    public Color fogColor    = new Color(0.04f, 0.07f, 0.18f);
    [Range(0f, 0.08f)]
    public float fogDensity  = 0.015f;

    private Material _skyMat;

    void OnEnable()  => Apply();
    void OnValidate() => Apply();        // live preview in Editor

    void Apply()
    {
        // ── Gradient skybox ─────────────────────────────────────────────────
        if (_skyMat == null)
        {
            // Unity built-in gradient skybox shader
            Shader sh = Shader.Find("Skybox/Procedural");

            // Fallback: plain colour
            if (sh == null) sh = Shader.Find("Skybox/Panoramic");
            if (sh == null) { Debug.LogWarning("[XRSkyboxSetup] No built-in skybox shader found."); return; }

            _skyMat = new Material(sh);
        }

        // Procedural shader exposes atmosphere knobs — set a calm dark look
        if (_skyMat.HasProperty("_AtmosphereThickness"))
            _skyMat.SetFloat("_AtmosphereThickness", 0.2f);          // thin atmosphere
        if (_skyMat.HasProperty("_SunSize"))
            _skyMat.SetFloat("_SunSize", 0f);                         // no visible sun disc
        if (_skyMat.HasProperty("_SunSizeConvergence"))
            _skyMat.SetFloat("_SunSizeConvergence", 5f);
        if (_skyMat.HasProperty("_Exposure"))
            _skyMat.SetFloat("_Exposure", 0.5f);                      // dim
        if (_skyMat.HasProperty("_GroundColor"))
            _skyMat.SetColor("_GroundColor", skyBottom);
        if (_skyMat.HasProperty("_SkyTint"))
            _skyMat.SetColor("_SkyTint", skyMiddle);

        RenderSettings.skybox = _skyMat;

        // ── Ambient ─────────────────────────────────────────────────────────
        RenderSettings.ambientMode  = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = ambientColor;

        // ── Fog ─────────────────────────────────────────────────────────────
        RenderSettings.fog          = enableFog;
        RenderSettings.fogMode      = FogMode.ExponentialSquared;
        RenderSettings.fogColor     = fogColor;
        RenderSettings.fogDensity   = fogDensity;

        DynamicGI.UpdateEnvironment();
    }

    void OnDisable()
    {
        // Restore Unity default when script is disabled
        RenderSettings.skybox = null;
    }
}