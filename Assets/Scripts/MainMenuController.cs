using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField] UnityEditor.SceneAsset gameplayScene;
#endif
    [SerializeField, HideInInspector] string gameplaySceneName;

    [SerializeField] GameObject mainPanel;
    [SerializeField] GameObject creditsPanel;

    void OnValidate()
    {
        #if UNITY_EDITOR
        if (gameplayScene != null) gameplaySceneName = gameplayScene.name;
        #endif
    }

    public void Play()
    {
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void OpenCredits()
    {
        if (mainPanel != null) mainPanel.SetActive(false);
        if (creditsPanel != null) creditsPanel.SetActive(true);
    }

    public void CloseCredits()
    {
        if (creditsPanel != null) creditsPanel.SetActive(false);
        if (mainPanel != null) mainPanel.SetActive(true);
    }

    public void Quit()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
#endif
    }
}
