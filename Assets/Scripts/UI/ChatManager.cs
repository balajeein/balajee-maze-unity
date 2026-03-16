// using UnityEngine.UI;
// using UnityEngine;
// using TMPro;
// using UnityEngine.Networking;
// using System.Collections;
// using System.Text;

// public class ChatManager : MonoBehaviour
// {   
//     [SerializeField] private string apiURL = "YOUR_API_ENDPOINT_HERE";
//     [Header("References")]
//     public TMP_InputField messageInput;
//     public Transform content;
//     public GameObject messagePrefab;
//     public ScrollRect scrollRect;
//     public GameObject chatWindow;

//     public void OpenChat()
//     {
//         chatWindow.SetActive(true);
//         Time.timeScale = 0f;
//     }

//     public void CloseChat()
//     {
//         chatWindow.SetActive(false);
//         Time.timeScale = 1f;
//     }

//     private void Update()
//     {
//         if (Input.GetKeyDown(KeyCode.Return))
//         {
//             if (messageInput.isFocused)
//             {
//                 SendMessage();
//             }
//         }
//     }
//     public void SendMessage()
//     {
//         if (string.IsNullOrEmpty(messageInput.text))
//             return;

//         string userMessage = messageInput.text;

//         // Show user message immediately
//         GameObject newMessage = Instantiate(messagePrefab, content);

//         // USER MESSAGE SETTINGS
//         Image profile = newMessage.GetComponentInChildren<Image>();
//         profile.gameObject.SetActive(false);
//         // Align to right
//         HorizontalLayoutGroup layout = newMessage.GetComponent<HorizontalLayoutGroup>();
//         layout.childAlignment = TextAnchor.MiddleRight;
//         newMessage.GetComponentInChildren<TMP_Text>().alignment = TextAlignmentOptions.MidlineRight;

//         TMP_Text text = newMessage.GetComponentInChildren<TMP_Text>();
//         text.text = userMessage;

//         messageInput.text = "";

//         Canvas.ForceUpdateCanvases();
//         scrollRect.verticalNormalizedPosition = 1f;

//         StartCoroutine(SendToAPI(userMessage));
//     }

//     IEnumerator SendToAPI(string userMessage)
// {
//     string json = "{ \"messages\": [ { \"role\": \"user\", \"content\": \"" 
//                   + userMessage + "\" } ] }";

//     UnityWebRequest request = new UnityWebRequest(apiURL, "POST");

//     byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

//     request.uploadHandler = new UploadHandlerRaw(bodyRaw);
//     request.downloadHandler = new DownloadHandlerBuffer();

//     request.SetRequestHeader("Content-Type", "application/json");

//     yield return request.SendWebRequest();

//     if (request.result == UnityWebRequest.Result.Success)
//     {
//         string raw = request.downloadHandler.text;
//         string finalText = "";
//         string[] lines = raw.Split('\n');
//         foreach (string line in lines)
//         {
//             if (line.StartsWith("data:"))
//             {
//                 string jsonPart = line.Substring(5).Trim();
//                 if (jsonPart == "[DONE]")
//                     continue;
//                 if (jsonPart.Contains("\"delta\""))
//                 {
//                     int start = jsonPart.IndexOf("\"delta\":\"") + 9;
//                     int end = jsonPart.IndexOf("\"", start);
//                     if (start > 8 && end > start)
//                     {
//                         string delta = jsonPart.Substring(start, end - start);
//                         finalText += delta;
//                     }
//                 }
//             }
//         }

//         GameObject botMessage = Instantiate(messagePrefab, content);

//         // BOT MESSAGE SETTINGS
//         Image profile = botMessage.GetComponentInChildren<Image>();
//         profile.gameObject.SetActive(true);

//         HorizontalLayoutGroup layout = botMessage.GetComponent<HorizontalLayoutGroup>();
//         layout.childAlignment = TextAnchor.MiddleLeft;

//         TMP_Text botText = botMessage.GetComponentInChildren<TMP_Text>();
//         botText.alignment = TextAlignmentOptions.MidlineLeft;
//         botText.text = finalText;

//         Canvas.ForceUpdateCanvases();
//         scrollRect.verticalNormalizedPosition = 0f;
//     }
//     else
//     {
//         Debug.LogError(request.error);
//     }
// }
// }


using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.Networking;
using System.Text;

public class ChatManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject userMessagePrefab;
    public GameObject botMessagePrefab;
    public Transform content;
    public ScrollRect scrollRect;
    public TMP_InputField inputField;

    [Header("API")]
    public string apiUrl;
    
    IEnumerator ScrollToBottom()
    {
        yield return null;
        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            SendMessage();
        }
    }
        // =========================
    // SEND MESSAGE
    // =========================
    public void SendMessage()
    {
        if (string.IsNullOrWhiteSpace(inputField.text))
            return;

        string userMessage = inputField.text;

        CreateUserMessage(userMessage);

        inputField.text = "";
        inputField.ActivateInputField();

        StartCoroutine(SendToAPI(userMessage));
        // Debug.Log("Button clicked");
    }

    // =========================
    // CREATE USER MESSAGE (RIGHT SIDE)
    // =========================
    void CreateUserMessage(string text)
    {
        GameObject msg = Instantiate(userMessagePrefab, content);
        TMP_Text tmp = msg.GetComponentInChildren<TMP_Text>();
        tmp.text = text;

        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
    }

    // =========================
    // CREATE BOT MESSAGE (LEFT SIDE)
    // =========================
    void CreateBotMessage(string text)
    {
        GameObject msg = Instantiate(botMessagePrefab, content);
        TMP_Text tmp = msg.GetComponentInChildren<TMP_Text>();
        tmp.text = text;

        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
    }

    // =========================
    // API CALL
    // =========================
    IEnumerator SendToAPI(string userMessage)
    {
        string jsonBody = "{ \"messages\": [ { \"role\": \"user\", \"content\": \"" 
                        + EscapeJson(userMessage) + "\" } ] }";

        UnityWebRequest request = new UnityWebRequest(apiUrl, "POST");

        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);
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

            CreateBotMessage(finalText);
        }
        else
        {
            Debug.LogError(request.error);
            CreateBotMessage("Server Error");
        }
    }

    // =========================
    // ESCAPE JSON SAFELY
    // =========================
    string EscapeJson(string s)
    {
        return s.Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\n", "\\n")
                .Replace("\r", "");
    }
}