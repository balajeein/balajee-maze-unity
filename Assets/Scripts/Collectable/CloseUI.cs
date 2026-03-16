using UnityEngine;
using UnityEngine.EventSystems;

public class CloseUI : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        Close();
    }

    void Close()
    {
        gameObject.SetActive(false);

        Time.timeScale = 1f;   // ▶ Resume game
    }
}