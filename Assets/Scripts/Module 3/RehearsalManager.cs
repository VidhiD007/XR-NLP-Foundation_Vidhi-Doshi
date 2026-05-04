using UnityEngine;

public class RehearsalManager : MonoBehaviour
{
    [SerializeField] Transform xrRigTransform;
    [SerializeField] GameObject anchorGlowInScene; // the one spawned in Step 5
    [SerializeField] Light sceneLight;
    [SerializeField] AudioSource ambientSource;
    [SerializeField] AudioClip anchorActivatedSound;
    [SerializeField] GameObject promptUI; // WorldSpace canvas: "Walk to your anchor"

    bool anchorActivated = false;
    float warmLightTarget = 0f;
    Color baseLightColor;

    public void BeginRehearsal()
    {
        promptUI.SetActive(true);
        baseLightColor = sceneLight.color;
        warmLightTarget = sceneLight.intensity;
    }

    void Update()
    {
        if (!anchorActivated && anchorGlowInScene != null)
        {
            float dist = Vector3.Distance(
                xrRigTransform.position,
                AnchorPlacementManager.AnchorPosition);

            if (dist < 0.6f)
            {
                ActivateAnchor();
            }
        }
    }

    void ActivateAnchor()
    {
        anchorActivated = true;
        promptUI.SetActive(false);

        // Pulse the glow
        anchorGlowInScene.GetComponent<Animator>()?.SetTrigger("Pulse");

        // Subtle warm light shift — no text, no voice
        StartCoroutine(WarmLightShift());

        ambientSource.PlayOneShot(anchorActivatedSound);

        Invoke(nameof(EndModule), 8f);
    }

    System.Collections.IEnumerator WarmLightShift()
    {
        float t = 0f;
        Color warmColor = new Color(1f, 0.92f, 0.75f);
        while (t < 1f)
        {
            t += Time.deltaTime / 2f;
            sceneLight.color = Color.Lerp(baseLightColor, warmColor, t);
            yield return null;
        }
    }

    void EndModule()
    {
        Module3Manager.Instance.OnRehearsalComplete();
    }
}