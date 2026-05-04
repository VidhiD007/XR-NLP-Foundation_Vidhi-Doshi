using UnityEngine;

public class Module3Manager : MonoBehaviour
{
    public static Module3Manager Instance;

    [SerializeField] MRTransitionManager mrTransition;
    [SerializeField] EnergySphere energySphere;
    [SerializeField] AnchorPlacementManager anchorPlacement;
    [SerializeField] RehearsalManager rehearsal;
    [SerializeField] NarrationSequencer narration;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        mrTransition.StartMRTransition();
    }

    public void OnTransitionComplete()
    {
        narration.PlayClip("think_of_memory"); 
        energySphere.gameObject.SetActive(true);
        // After narration finishes, call BeginPlacement
        Invoke(nameof(StartPlacementPhase), narration.CurrentClipLength + 2f);
    }

    void StartPlacementPhase()
    {
        narration.PlayClip("choose_your_spot");
        energySphere.AmplifyState();
        anchorPlacement.BeginPlacement();
    }

    public void OnAnchorPlaced()
    {
        narration.PlayClip("anchor_is_yours");
        Invoke(nameof(StartRehearsal), narration.CurrentClipLength + 1f);
    }

    void StartRehearsal()
    {
        rehearsal.BeginRehearsal();
    }

    public void OnRehearsalComplete()
    {
        // Load Module 4 or show completion screen
        Debug.Log("Module 3 complete");
    }
}