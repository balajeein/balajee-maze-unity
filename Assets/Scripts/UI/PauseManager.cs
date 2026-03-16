using UnityEngine;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseUI;

    public void PauseGame()
    {
        pauseUI.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        pauseUI.SetActive(false);
        Time.timeScale = 1f;
    }
}