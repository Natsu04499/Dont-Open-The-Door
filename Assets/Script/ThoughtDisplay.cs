using UnityEngine;
using TMPro;
using System.Collections;

public class ThoughtDisplay : MonoBehaviour
{
    public static ThoughtDisplay Instance { get; private set; }
    [SerializeField] private TextMeshProUGUI thoughtTextUI;

    private Coroutine currentRoutine;
    private bool isDisplaying = false;

    private void Awake()
    {
        Instance = this;
        thoughtTextUI.text = "";
    }

    public void ShowThought(string text, float duration)
    {
        if (isDisplaying) return; // Ne rien faire si un texte est déjà affiché

        if (currentRoutine != null)
            StopCoroutine(currentRoutine);
        currentRoutine = StartCoroutine(TypewriterRoutine(text, duration));
    }

    private IEnumerator TypewriterRoutine(string text, float duration)
    {
        isDisplaying = true;
        thoughtTextUI.text = "";
        float delay = 0.03f;
        for (int i = 0; i < text.Length; i++)
        {
            thoughtTextUI.text += text[i];
            yield return new WaitForSeconds(delay);
        }
        yield return new WaitForSeconds(duration);
        thoughtTextUI.text = "";
        isDisplaying = false;
    }
}
