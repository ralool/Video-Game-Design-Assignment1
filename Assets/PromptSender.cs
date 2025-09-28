using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using System.Collections;
using System.Text;

public class PromptSender : MonoBehaviour
{
    [Header("UI References")]
    public InputField promptInputField;    // Legacy InputField for user prompt
    public Text responseText;              // Legacy Text for displaying response

    public ArabicFixer responseArabicFixer;

    [Header("API Settings")]
    public string apiUrl = "https://your-api-endpoint.com/your-post-route";

    // Called when user submits prompt
    public void SendPrompt()
    {
        string prompt = promptInputField.text;
        StartCoroutine(SendPromptCoroutine(prompt));
    }

    // Coroutine for sending POST request
    IEnumerator SendPromptCoroutine(string prompt)
    {
        string jsonBody = JsonUtility.ToJson(new PromptData { prompt = prompt });

        using (UnityWebRequest request = new UnityWebRequest(apiUrl, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
            if (request.result != UnityWebRequest.Result.Success)
#else
            if (request.isNetworkError || request.isHttpError)
#endif
            {
                Debug.LogError("API Error: " + request.error);
            }
            else
            {
                string apiResponse = request.downloadHandler.text;
                ResponseData parsed = JsonUtility.FromJson<ResponseData>(apiResponse);
                // Fix Arabic text (if needed)
                string arabicResponse = FixArabicText(parsed.response);

                // Set the text using ArabicFixer for proper display
                if (responseArabicFixer != null)
                {
                    responseArabicFixer.SetArabicText(arabicResponse);
                }
                else
                {
                    // Fallback to directly setting text
                    responseText.text = arabicResponse;
                }
            }
        }
    }

    // Payload sent to API
    [System.Serializable]
    public class PromptData
    {
        public string prompt;
    }

    // Response format expected from API
    [System.Serializable]
    public class ResponseData
    {
        public string response;
    }

    // Fixes Arabic text if you're using the ArabicSupport plugin
    private string FixArabicText(string input)
    {
        // If using ArabicSupport plugin, uncomment the following:
        // return ArabicSupport.ArabicFixer.Fix(input, showTashkeel: true, useHinduNumbers: true);

        return input;
    }
}
