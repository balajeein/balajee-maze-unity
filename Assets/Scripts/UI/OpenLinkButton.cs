using UnityEngine;

public class OpenLinkButton : MonoBehaviour
{
    public string url;

    public void Open()
    {
        Application.OpenURL(url);
    }
}