using System.Collections;
using UnityEngine;

public class EnergySphere : MonoBehaviour
{
    [SerializeField] MicrophoneInput micInput;
    [SerializeField] Transform cameraTransform;

    Material sphereMat;
    Color baseEmission = new Color(0.4f, 0.7f, 1f);

    void Start()
    {
        sphereMat = GetComponent<Renderer>().material;
        // Position in front of user on spawn
        transform.position = cameraTransform.position 
            + cameraTransform.forward * 0.6f
            + Vector3.up * -0.1f;
    }

    void Update()
    {
        float amp = micInput.Amplitude;

        // Scale: resting 0.2, max voice 0.5
        float targetScale = Mathf.Lerp(0.2f, 0.5f, Mathf.Clamp01(amp * 15f));
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            Vector3.one * targetScale,
            Time.deltaTime * 6f);

        // Emission intensity
        float emission = Mathf.Lerp(1f, 4f, Mathf.Clamp01(amp * 15f));
        sphereMat.SetColor("_EmissionColor", baseEmission * emission);
    }

    // Called externally to run the sub-modality prompts
    public void AmplifyState()
    {
        StartCoroutine(AmplifyRoutine());
    }

    IEnumerator AmplifyRoutine()
    {
        // System-driven intensification when user says "make it brighter"
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 2f;
            float emission = Mathf.Lerp(2f, 6f, t);
            sphereMat.SetColor("_EmissionColor", baseEmission * emission);
            transform.localScale = Vector3.Lerp(
                Vector3.one * 0.3f, Vector3.one * 0.6f, t);
            yield return null;
        }
    }
}