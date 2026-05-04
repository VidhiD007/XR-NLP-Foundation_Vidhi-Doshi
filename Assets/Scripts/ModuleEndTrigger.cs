using UnityEngine;
using UnityEngine.SceneManagement;

public class ModuleEndTrigger : MonoBehaviour
{
    public int moduleIndex = 1;
    public float delay = 2f;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.GetComponentInParent<Camera>() != null)
            Invoke(nameof(Finish), delay);
    }

    void Finish()
    {
        ModuleCompletion.MarkComplete(moduleIndex);
        SceneManager.LoadScene("MainMenu");
    }
}

