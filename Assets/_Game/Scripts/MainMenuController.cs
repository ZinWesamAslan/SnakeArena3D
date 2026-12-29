using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
   [SerializeField] private string arenaSceneName = "Arena_Main";
    [SerializeField] private string settingsSceneName = "Settings";
    [SerializeField] private string scoresSceneName = "Scores";

    public void PlayGame()
    {
        if (!string.IsNullOrEmpty(arenaSceneName))
        {
            SceneManager.LoadScene(arenaSceneName);
        }
    }

    public void OpenSettings()
    {
        if (!string.IsNullOrEmpty(settingsSceneName))
        {
            SceneManager.LoadScene(settingsSceneName);
        }
    }

    public void OpenScores()
    {
        if (!string.IsNullOrEmpty(scoresSceneName))
        {
            SceneManager.LoadScene(scoresSceneName);
        }
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
