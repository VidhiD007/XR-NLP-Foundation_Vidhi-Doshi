using System.Collections;
using UnityEngine;

public class AnchorPlacementManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Transform rightControllerTransform;
    [SerializeField] GameObject placementIndicatorPrefab; // flat ring mesh
    [SerializeField] GameObject anchorGlowPrefab;        // small persistent glow
    [SerializeField] EnergySphere energySphere;
    [SerializeField] LayerMask placementLayer;

    GameObject indicator;
    Vector3 anchorWorldPosition;
    bool placementActive = false;
    bool anchorPlaced = false;

    public static Vector3 AnchorPosition { get; private set; }

    public void BeginPlacement()
    {
        placementActive = true;
        indicator = Instantiate(placementIndicatorPrefab);
    }

    void Update()
    {
        if (!placementActive || anchorPlaced) return;

        Ray ray = new Ray(
            rightControllerTransform.position,
            rightControllerTransform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, 4f, placementLayer))
        {
            indicator.SetActive(true);
            indicator.transform.position = hit.point + Vector3.up * 0.01f;
            indicator.transform.rotation = Quaternion.FromToRotation(
                Vector3.up, hit.normal);

            // Primary index trigger to confirm placement
            //if (OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger))
            //{
            //    ConfirmPlacement(hit.point);
            //}
        }
        else
        {
            indicator.SetActive(false);
        }
    }

    void ConfirmPlacement(Vector3 position)
    {
        anchorPlaced = true;
        placementActive = false;
        anchorWorldPosition = position;
        AnchorPosition = position;

        Destroy(indicator);
        StartCoroutine(CollapseOrb(position));
    }

    IEnumerator CollapseOrb(Vector3 target)
    {
        Vector3 startPos = energySphere.transform.position;
        Vector3 startScale = energySphere.transform.localScale;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / 1.5f;
            float ease = 1f - Mathf.Pow(1f - t, 3f); // ease out cubic
            energySphere.transform.position = Vector3.Lerp(startPos, target, ease);
            energySphere.transform.localScale = Vector3.Lerp(
                startScale, Vector3.one * 0.03f, ease);
            yield return null;
        }

        energySphere.gameObject.SetActive(false);
        Instantiate(anchorGlowPrefab, target + Vector3.up * 0.02f, 
            Quaternion.identity);

        Module3Manager.Instance.OnAnchorPlaced();
    }
}