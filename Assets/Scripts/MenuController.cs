using UnityEngine;
using UnityEngine.SceneManagement;

// Attach to MenuController.
// Wire each public method to its button's OnClick event in the Inspector.

public class MenuController : MonoBehaviour
{
    [Header("Scene name - must match Build Settings exactly")]
    public string module1Scene = "Module 1";

    [Header("Panels - drag each panel GameObject here")]
    public GameObject mainPanel;
    public GameObject aboutPanel;
    public GameObject creditsPanel;

    void Start()
    {
        // Make sure only main panel is visible at start
        if (mainPanel)    mainPanel.SetActive(true);
        if (aboutPanel)   aboutPanel.SetActive(false);
        if (creditsPanel) creditsPanel.SetActive(false);
    }

    // -- Wire these to button OnClick events in the Inspector --

    public void OnStartTraining()
    {
        SceneManager.LoadScene(module1Scene);
    }

    public void OnAbout()
    {
        mainPanel.SetActive(false);
        aboutPanel.SetActive(true);
    }

    public void OnCredits()
    {
        mainPanel.SetActive(false);
        creditsPanel.SetActive(true);
    }

    public void OnBack()
    {
        aboutPanel.SetActive(false);
        creditsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void OnExit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}