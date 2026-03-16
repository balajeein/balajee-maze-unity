

using UnityEngine;
public class ChatResume : MonoBehaviour
{
    public void ResumeGame()
    {
        gameObject.SetActive(false);   // Close UI
        Time.timeScale = 1f;           // Resume game
    }
}
