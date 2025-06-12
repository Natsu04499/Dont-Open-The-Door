using UnityEngine;

public class ThoughtZone : MonoBehaviour
{
    [TextArea]
    public string thoughtText;
    public float displayDuration = 4f;
    public float appearanceDelay = 0f;

    [SerializeField] private AudioClip voiceClip;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private bool triggersGameOver = false;

    private bool hasDisplayed = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!hasDisplayed && other.CompareTag("Player"))
        {
            hasDisplayed = true;
            StartCoroutine(ShowThoughtWithDelay());
        }
    }

    private System.Collections.IEnumerator ShowThoughtWithDelay()
    {
        yield return new WaitForSeconds(appearanceDelay);

        // Joue la voix si présente
        if (voiceClip != null && audioSource != null)
            audioSource.PlayOneShot(voiceClip);

        ThoughtDisplay.Instance.ShowThought(thoughtText, displayDuration);

        // Attend la fin de la voix (si présente)
        if (voiceClip != null && audioSource != null)
            yield return new WaitForSeconds(voiceClip.length);

        // Déclenche le Game Over seulement si triggersGameOver est vrai
        if (triggersGameOver)
        {
            var timer = FindObjectOfType<TimerController>();
            if (timer != null)
                timer.TriggerGameOver();
        }
    }
}
