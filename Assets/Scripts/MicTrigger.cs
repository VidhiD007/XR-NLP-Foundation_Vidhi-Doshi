using UnityEngine;

/// <summary>
/// MicTrigger.cs
/// Attach to your existing mic/podium GameObject that already has a Box Collider.
/// Make sure "Is Trigger" is checked on that collider.
/// The player's XR Origin must be on the "Player" layer (or adjust the tag check below).
/// </summary>
public class MicTrigger : MonoBehaviour
{
    private Module1Sequence _sequence;

    void Start()
    {
        _sequence = FindObjectOfType<Module1Sequence>();
        if (_sequence == null)
            Debug.LogError("[MicTrigger] Module1Sequence not found in scene!");
    }

    void OnTriggerEnter(Collider other)
    {
        // Fires when any collider tagged "Player" enters
        if (other.CompareTag("Player"))
        {
            Debug.Log("[MicTrigger] Player entered mic trigger");
            _sequence?.OnMicTriggerEntered();
        }
    }
}