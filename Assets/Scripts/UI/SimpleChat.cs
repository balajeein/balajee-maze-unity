using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.Networking;

public class SimpleChat : MonoBehaviour
{
    public TMP_InputField inputField;
    public GameObject messagePrefab;
    public Transform content;
    public ScrollRect scrollRect;

    public string apiURL = "YOUR_API_URL";

    public void SendMessage()
    {
        string msg = inputField.text;

        if (string.IsNullOrEmpty(msg))
            return;

        AddMessage("player: " + msg);

        inputField.text = "";

        StartCoroutine(GetAIResponse(msg));
    }

    void AddMessage(string text)
    {
        GameObject msg = Instantiate(messagePrefab, content);

        TMP_Text tmp = msg.GetComponent<TMP_Text>();
        tmp.text = text;

        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
    }

    IEnumerator GetAIResponse(string userMessage)
    {
        string jsonBody = "{ \"messages\": [ { \"role\": \"user\", \"content\": \"" 
                        + EscapeJson(userMessage) + "\" } ] }";

        UnityWebRequest request = new UnityWebRequest(apiURL, "POST");

        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonBody);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();

        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string raw = request.downloadHandler.text;

            string finalText = "";

            string[] lines = raw.Split('\n');

            foreach (string line in lines)
            {
                if (line.StartsWith("data:"))
                {
                    string jsonPart = line.Substring(5).Trim();

                    if (jsonPart == "[DONE]")
                        continue;

                    if (jsonPart.Contains("\"delta\""))
                    {
                        int start = jsonPart.IndexOf("\"delta\":\"") + 9;
                        int end = jsonPart.IndexOf("\"", start);

                        if (start > 8 && end > start)
                        {
                            string delta = jsonPart.Substring(start, end - start);
                            finalText += delta;
                        }
                    }
                }
            }

            StartCoroutine(TypeText(finalText));
        }
        else
        {
            Debug.LogError(request.error);
            AddMessage("BalajeeAI: Server Error");
        }
    }

    IEnumerator TypeText(string fullText)
    {
        GameObject msg = Instantiate(messagePrefab, content);
        TMP_Text tmp = msg.GetComponent<TMP_Text>();

        tmp.text = "BalajeeAI: ";

        foreach (char c in fullText)
        {
            tmp.text += c;
            yield return new WaitForSeconds(0.015f);
        }

        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
    }//gpt


    string EscapeJson(string s)
    {
        return s.Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\n", "\\n")
                .Replace("\r", "");
    }
}