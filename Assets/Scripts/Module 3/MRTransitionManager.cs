using System.Collections;
using UnityEngine;
//using Oculus.Platform;

public class MRTransitionManager : MonoBehaviour
{
    //[SerializeField] OVRPassthroughLayer passthroughLayer;
    [SerializeField] Light mainLight;
    [SerializeField] AudioSource narrationSource;
    [SerializeField] AudioClip transitionNarration;

    float vrLightStartIntensity;

    void Start()
    {
        //passthroughLayer.enabled = false;
        vrLightStartIntensity = mainLight.intensity;
    }

    public void StartMRTransition()
    {
        StartCoroutine(TransitionRoutine());
    }

    IEnumerator TransitionRoutine()
    {
        //passthroughLayer.enabled = true;
        narrationSource.PlayOneShot(transitionNarration);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 3f;
            // Fade down VR scene lighting so passthrough underneath shows
            mainLight.intensity = Mathf.Lerp(vrLightStartIntensity, 0f, t);
            RenderSettings.ambientIntensity = Mathf.Lerp(1f, 0f, t);
            yield return null;
        }

        // Signal next phase
        Module3Manager.Instance.OnTransitionComplete();
    }
}