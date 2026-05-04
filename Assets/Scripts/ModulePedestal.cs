using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRBaseInteractable))]
public class ModulePedestal : MonoBehaviour
{
    [Header("Module")]
    [Tooltip("1..4 - which module this pedestal launches")]
    public int moduleIndex = 1;
    [Tooltip("Exact scene name as listed in Build Settings")]
    public string sceneName = "Module 1";

    [Header("Visuals")]
    public Renderer displayRenderer;
    [ColorUsage(true, true)] public Color unlockedEmission = Color.white * 2f;
    [ColorUsage(true, true)] public Color lockedEmission = Color.black;
    [Range(0f, 1f)] public float lockedAlpha = 0.3f;
    [Range(0f, 1f)] public float unlockedAlpha = 1f;
    public GameObject lockGlyph;

    [Header("Idle motion (unlocked only)")]
    public Transform floatTarget;
    public float floatAmplitude = 0.05f;
    public float floatSpeed = 1f;
    public float rotateSpeed = 15f;

    [Header("Audio")]
    public AudioSource narratorSource;
    public AudioClip hoverClip;
    public AudioClip lockedClip;
    public AudioClip selectClip;

    XRBaseInteractable interactable;
    bool isUnlocked;
    bool hoverClipPlayed;
    Vector3 floatOrigin;
    MaterialPropertyBlock mpb;

    static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
    static readonly int BaseColorId     = Shader.PropertyToID("_BaseColor");
    static readonly int ColorId         = Shader.PropertyToID("_Color");

    void Awake()
    {
        interactable = GetComponent<XRBaseInteractable>();
        mpb = new MaterialPropertyBlock();
        if (floatTarget != null) floatOrigin = floatTarget.localPosition;
    }

    void OnEnable()
    {
        interactable.hoverEntered.AddListener(OnHoverEntered);
        interactable.selectEntered.AddListener(OnSelectEntered);
    }

    void OnDisable()
    {
        interactable.hoverEntered.RemoveListener(OnHoverEntered);
        interactable.selectEntered.RemoveListener(OnSelectEntered);
    }

    void ApplyVisualState()
    {
        if (displayRenderer != null)
        {
            displayRenderer.GetPropertyBlock(mpb);
            mpb.SetColor(EmissionColorId, isUnlocked ? unlockedEmission : lockedEmission);
            float a = isUnlocked ? unlockedAlpha : lockedAlpha;
            Color baseCol = new Color(1f, 1f, 1f, a);
            mpb.SetColor(BaseColorId, baseCol);
            mpb.SetColor(ColorId, baseCol);
            displayRenderer.SetPropertyBlock(mpb);
        }
        if (lockGlyph != null) lockGlyph.SetActive(!isUnlocked);
        interactable.enabled = true;
    }

    void Update()
    {
        if (!isUnlocked || floatTarget == null) return;
        float y = Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        floatTarget.localPosition = floatOrigin + new Vector3(0f, y, 0f);
        floatTarget.Rotate(0f, rotateSpeed * Time.deltaTime, 0f, Space.Self);
    }

    void OnHoverEntered(HoverEnterEventArgs _)
    {
        if (isUnlocked)
        {
            if (!hoverClipPlayed && narratorSource != null && hoverClip != null)
            {
                narratorSource.PlayOneShot(hoverClip);
                hoverClipPlayed = true;
            }
        }
    }

    void OnSelectEntered(SelectEnterEventArgs _)
    {
        if (!isUnlocked)
        {
            if (narratorSource != null && lockedClip != null)
                narratorSource.PlayOneShot(lockedClip);
            return;
        }

        if (narratorSource != null && selectClip != null)
            narratorSource.PlayOneShot(selectClip);

        SceneManager.LoadScene(sceneName);
    }
}