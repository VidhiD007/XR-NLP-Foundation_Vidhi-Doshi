using UnityEngine;
using System.Collections.Generic;

public class NarrationSequencer : MonoBehaviour
{
    [System.Serializable]
    public class NarrationEntry
    {
        public string key;
        public AudioClip clip;
    }

    [SerializeField] AudioSource source;
    [SerializeField] List<NarrationEntry> clips;

    Dictionary<string, AudioClip> clipMap;
    public float CurrentClipLength { get; private set; }

    void Awake()
    {
        clipMap = new Dictionary<string, AudioClip>();
        foreach (var entry in clips)
            clipMap[entry.key] = entry.clip;
    }

    public void PlayClip(string key)
    {
        if (!clipMap.ContainsKey(key)) return;
        source.PlayOneShot(clipMap[key]);
        CurrentClipLength = clipMap[key].length;
    }
}