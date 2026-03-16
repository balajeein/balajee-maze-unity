// using UnityEngine;
// using UnityEngine.SceneManagement;

// public class MainMenu : MonoBehaviour
// {
//     public void StartGame()
//     {
//         SceneManager.LoadScene("Level1");
//     }
// }
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        Time.timeScale = 1f;   // make sure game is not paused
        SceneManager.LoadScene("Level1");
    }
}
