using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class OllamaClient : MonoBehaviour
{
    [Header("Ollama Settings")]
    [SerializeField] private string baseUrl = "http://localhost:11434";
    [SerializeField] private string modelName = "gemma3";
    [SerializeField, TextArea(3, 10)] private string systemPrompt =
        "You are a private local AI companion. Reply naturally and helpfully.";

    [Serializable]
    private class ChatMessage
    {
        public string role;
        public string content;
    }

    [Serializable]
    private class ChatRequest
    {
        public string model;
        public ChatMessage[] messages;
        public bool stream;
    }

    [Serializable]
    private class ChatResponse
    {
        public string model;
        public ChatMessage message;
        public bool done;
    }

    public IEnumerator SendMessage(
        string userMessage,
        Action<string> onSuccess,
        Action<string> onError)
    {
        if (string.IsNullOrWhiteSpace(userMessage))
        {
            onError?.Invoke("User message is empty.");
            yield break;
        }

        ChatRequest requestBody = new ChatRequest
        {
            model = modelName,
            stream = false,
            messages = new[]
            {
                new ChatMessage
                {
                    role = "system",
                    content = systemPrompt
                },
                new ChatMessage
                {
                    role = "user",
                    content = userMessage
                }
            }
        };

        string json = JsonUtility.ToJson(requestBody);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
        string endpoint = $"{baseUrl.TrimEnd('/')}/api/chat";

        using UnityWebRequest request = new UnityWebRequest(endpoint, UnityWebRequest.kHttpVerbPOST);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        request.timeout = 120;

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            string errorMessage =
                $"Ollama request failed.\n" +
                $"URL: {endpoint}\n" +
                $"HTTP: {request.responseCode}\n" +
                $"Error: {request.error}\n" +
                $"Body: {request.downloadHandler.text}";

            onError?.Invoke(errorMessage);
            yield break;
        }

        string responseJson = request.downloadHandler.text;
        ChatResponse response = JsonUtility.FromJson<ChatResponse>(responseJson);

        if (response == null || response.message == null)
        {
            onError?.Invoke($"Could not parse Ollama response:\n{responseJson}");
            yield break;
        }

        onSuccess?.Invoke(response.message.content);
    }
}
