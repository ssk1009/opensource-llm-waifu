using System.Collections;
using UnityEngine;

[RequireComponent(typeof(OllamaClient))]
public class OllamaConnectionTest : MonoBehaviour
{
    [Header("Connection Test")]
    [SerializeField, TextArea(2, 5)] private string testMessage =
        "안녕. Unity와 Ollama 연결 테스트 중이야. 한 문장으로 답해줘.";

    private OllamaClient ollamaClient;

    private void Awake()
    {
        ollamaClient = GetComponent<OllamaClient>();
    }

    private IEnumerator Start()
    {
        Debug.Log("[Ollama Test] Sending request...");

        yield return ollamaClient.SendMessage(
            testMessage,
            response =>
            {
                Debug.Log($"[Ollama Test] Response:\n{response}");
            },
            error =>
            {
                Debug.LogError($"[Ollama Test] Failed:\n{error}");
            }
        );
    }
}
