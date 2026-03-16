using UnityEngine;

public class AutoCollect : MonoBehaviour
{
    public GameObject uiPanel;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            CollectItem();
        }
    }

    void CollectItem()
    {
        uiPanel.SetActive(true);

        Time.timeScale = 0f;   // ⛔ Pause game

        // gameObject.SetActive(false);
    }
}