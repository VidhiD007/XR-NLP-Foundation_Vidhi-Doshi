using UnityEngine;

/// <summary>
/// PodiumTrigger.cs
///
/// Attach to an invisible Box Collider at the podium/stage area.
/// When the player walks into it, calls Module2Sequence.OnPodiumReached()
/// which gates Phase 2 from starting.
///
/// SETUP IN UNITY:
///   1. Create empty GameObject named "PodiumTrigger" positioned at the podium
///   2. Add Box Collider → tick Is Trigger = ON
///   3. Scale the collider to cover the standing area (approx X:1.5, Y:2.5, Z:1.5)
///   4. Add this script
///   5. Drag the Module2Sequence GameObject into the sequenceController field
///   6. Make sure XR Origin has Tag = "Player"
/// </summary>
public class PodiumTrigger : MonoBehaviour
{
    [Tooltip("Drag the GameObject that holds Module2Sequence here")]
    public Module2Sequence sequenceController;

    private bool _hasTriggered = false;

    void OnTriggerEnter(Collider other)
    {
        if (_hasTriggered) return;
        if (!other.CompareTag("Player")) return;

        _hasTriggered = true;
        Debug.Log("[PodiumTrigger] Player reached podium.");

        if (sequenceController != null)
            sequenceController.OnPodiumReached();
        else
            Debug.LogError("[PodiumTrigger] sequenceController is not assigned!");
    }
}