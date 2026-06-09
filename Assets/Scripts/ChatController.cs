using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChatController : MonoBehaviour
{
    [SerializeField] Transform contentParent;
    [SerializeField] GameObject messagePrefab;
    [SerializeField] ScrollRect scrollRect;
    [SerializeField] CanvasGroup panelGroup;

    [SerializeField] float holdSeconds = 5f;
    [SerializeField] float fadeSeconds = 1f;

    [SerializeField] float panelIdleSeconds = 5f;
    [SerializeField] float panelFadeSeconds = 1f;

    Coroutine panelFadeRoutine;

    void Start()
    {
        EvntManager.StartListening<string>("OnChatMessageReceived", OnChatMessageReceived);
    }

    void OnDestroy()
    {
        EvntManager.StopListening<string>("OnChatMessageReceived", OnChatMessageReceived);
    }

    void OnChatMessageReceived(string message)
    {
        GameObject item = Instantiate(messagePrefab, contentParent);

        TMP_Text text = item.GetComponentInChildren<TMP_Text>();
        if (text != null) text.text = message;

        if (!item.TryGetComponent(out CanvasGroup group))
            group = item.AddComponent<CanvasGroup>();
        group.alpha = 1f;

        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;

        StartCoroutine(FadeAndDestroy(item, group));

        if (panelGroup != null)
        {
            panelGroup.alpha = 1f;
            if (panelFadeRoutine != null) StopCoroutine(panelFadeRoutine);
            panelFadeRoutine = StartCoroutine(FadePanel());
        }
    }

    IEnumerator FadeAndDestroy(GameObject item, CanvasGroup group)
    {
        yield return new WaitForSeconds(holdSeconds);

        float t = 0f;
        while (t < fadeSeconds)
        {
            t += Time.deltaTime;
            group.alpha = Mathf.Lerp(1f, 0f, t / fadeSeconds);
            yield return null;
        }

        Destroy(item);
    }

    IEnumerator FadePanel()
    {
        yield return new WaitForSeconds(panelIdleSeconds);

        float t = 0f;
        while (t < panelFadeSeconds)
        {
            t += Time.deltaTime;
            panelGroup.alpha = Mathf.Lerp(1f, 0f, t / panelFadeSeconds);
            yield return null;
        }

        panelFadeRoutine = null;
    }
}
