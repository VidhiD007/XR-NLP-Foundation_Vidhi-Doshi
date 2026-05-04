using UnityEngine;
using System.Collections;

public class SpotlightController : MonoBehaviour
{
    [Header("Player Spotlight")]
    public Light playerSpotlight;
    public float playerSpotIntensity = 15f;
    public Color playerSpotColor = new Color(1f, 0.85f, 0.5f);

    [Header("Stage Spotlight")]
    public Light stageSpotlight;
    public float stageSpotIntensity = 25f;
    public Color stageSpotColor = new Color(1f, 0.9f, 0.6f);

    [Header("Wall Lights To Dim")]
    public Light[] wallLights;
    public float dimmedIntensity = 0.2f;
    public float lightTransitionDuration = 2f;

    [Header("Sun Light")]
    public Light sunLight;
    public float sunDimmedIntensity = 0f;

    [Header("Player Tracking")]
    public Transform playerTransform;
    public float spotlightHeight = 8f;
    public float followSpeed = 5f;

    [Header("Stage Detection")]
    public GameObject stageObject;
    public float stageRadius = 3f;

    [Header("Spotlight Cone")]
    public GameObject playerSpotCone;
    public GameObject stageSpotCone;

    private float[] originalWallIntensities;
    private float originalSunIntensity;
    private bool isFollowingPlayer = false;
    private bool playerOnStage = false;

    void Start()
    {
        // Store original intensities
        if (wallLights != null)
        {
            originalWallIntensities = new float[wallLights.Length];
            for (int i = 0; i < wallLights.Length; i++)
            {
                if (wallLights[i] != null)
                    originalWallIntensities[i] = wallLights[i].intensity;
            }
        }

        if (sunLight != null)
            originalSunIntensity = sunLight.intensity;

        // Hide spotlights and cones at start
        if (playerSpotlight != null)
            playerSpotlight.gameObject.SetActive(false);

        if (stageSpotlight != null)
            stageSpotlight.gameObject.SetActive(false);

        if (playerSpotCone != null)
            playerSpotCone.SetActive(false);

        if (stageSpotCone != null)
            stageSpotCone.SetActive(false);
    }

    void Update()
    {
        if (isFollowingPlayer && !playerOnStage 
            && playerSpotlight != null 
            && playerTransform != null)
        {
            // Follow player
            Vector3 targetPos = new Vector3(
                playerTransform.position.x,
                playerTransform.position.y + spotlightHeight,
                playerTransform.position.z
            );

            playerSpotlight.transform.position = Vector3.Lerp(
                playerSpotlight.transform.position,
                targetPos,
                Time.deltaTime * followSpeed
            );

            playerSpotlight.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

            // Move cone with spotlight
            if (playerSpotCone != null)
            {
                playerSpotCone.transform.position = Vector3.Lerp(
                    playerSpotCone.transform.position,
                    new Vector3(targetPos.x, targetPos.y - 3f, targetPos.z),
                    Time.deltaTime * followSpeed
                );
            }

            // Check if player reached stage
            if (stageObject != null)
            {
                float distanceToStage = Vector3.Distance(
                    new Vector3(playerTransform.position.x, 0, playerTransform.position.z),
                    new Vector3(stageObject.transform.position.x, 0, stageObject.transform.position.z)
                );

                if (distanceToStage < stageRadius)
                    PlayerReachedStage();
            }
        }
    }

    public void ActivateSpotlights()
    {
        Debug.Log("ActivateSpotlights CALLED");
        StartCoroutine(SpotlightSequence());
    }

    private IEnumerator SpotlightSequence()
    {
        // Step 1: Dim everything
        StartCoroutine(DimWallLights());
        StartCoroutine(DimSunLight());

        yield return new WaitForSeconds(0.5f);

        // Step 2: Player spotlight
        if (playerSpotlight != null)
        {
            playerSpotlight.gameObject.SetActive(true);
            playerSpotlight.color = playerSpotColor;
            playerSpotlight.intensity = 0f;
            playerSpotlight.spotAngle = 45f;
            playerSpotlight.innerSpotAngle = 20f;
            playerSpotlight.type = LightType.Spot;
            playerSpotlight.shadows = LightShadows.Soft;

            if (playerTransform != null)
            {
                playerSpotlight.transform.position = new Vector3(
                    playerTransform.position.x,
                    playerTransform.position.y + spotlightHeight,
                    playerTransform.position.z
                );
                playerSpotlight.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            }

            // Show cone
            if (playerSpotCone != null)
            {
                playerSpotCone.SetActive(true);
                playerSpotCone.transform.position = new Vector3(
                    playerSpotlight.transform.position.x,
                    playerSpotlight.transform.position.y - 3f,
                    playerSpotlight.transform.position.z
                );
            }

            StartCoroutine(FadeLight(playerSpotlight, 0f, playerSpotIntensity, 1.5f));
            Debug.Log("Player spotlight ON");
        }

        // Step 3: Stage spotlight
        if (stageSpotlight != null)
        {
            stageSpotlight.gameObject.SetActive(true);
            stageSpotlight.color = stageSpotColor;
            stageSpotlight.intensity = 0f;
            stageSpotlight.spotAngle = 60f;
            stageSpotlight.innerSpotAngle = 30f;
            stageSpotlight.type = LightType.Spot;
            stageSpotlight.shadows = LightShadows.Soft;

            // Show stage cone
            if (stageSpotCone != null)
                stageSpotCone.SetActive(true);

            StartCoroutine(FadeLight(stageSpotlight, 0f, stageSpotIntensity, 1.5f));
            Debug.Log("Stage spotlight ON");
        }

        isFollowingPlayer = true;
    }

    private IEnumerator DimWallLights()
    {
        float elapsed = 0f;
        while (elapsed < lightTransitionDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / lightTransitionDuration;
            for (int i = 0; i < wallLights.Length; i++)
            {
                if (wallLights[i] != null)
                    wallLights[i].intensity = Mathf.Lerp(
                        originalWallIntensities[i], dimmedIntensity, t);
            }
            yield return null;
        }
        Debug.Log("Wall lights dimmed");
    }

    private IEnumerator DimSunLight()
    {
        if (sunLight == null) yield break;
        float elapsed = 0f;
        while (elapsed < lightTransitionDuration)
        {
            elapsed += Time.deltaTime;
            sunLight.intensity = Mathf.Lerp(
                originalSunIntensity, sunDimmedIntensity,
                elapsed / lightTransitionDuration);
            yield return null;
        }
        sunLight.intensity = sunDimmedIntensity;
        Debug.Log("Sun light dimmed");
    }

    private IEnumerator FadeLight(Light light, float from, float to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            light.intensity = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }
        light.intensity = to;
    }

    private void PlayerReachedStage()
    {
        if (playerOnStage) return;
        playerOnStage = true;
        isFollowingPlayer = false;
        Debug.Log("Player on stage — removing player spotlight");
        StartCoroutine(FadeOutAndDestroy());
    }

    private IEnumerator FadeOutAndDestroy()
    {
        // Hide cone immediately
        if (playerSpotCone != null)
            playerSpotCone.SetActive(false);

        yield return StartCoroutine(
            FadeLight(playerSpotlight, playerSpotlight.intensity, 0f, 1f));

        if (playerSpotlight != null)
        {
            Destroy(playerSpotlight.gameObject);
            Debug.Log("Player spotlight destroyed");
        }
    }
}