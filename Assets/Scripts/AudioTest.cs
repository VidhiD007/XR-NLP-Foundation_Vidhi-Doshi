using UnityEngine;

public class AudioTest : MonoBehaviour
{
    public AudioClip testClip;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // Press Space bar to test audio
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (testClip != null)
            {
                audioSource.PlayOneShot(testClip);
                Debug.Log("Playing test clip!");
            }
            else
            {
                Debug.LogError("No clip assigned!");
            }
        }
    }
}