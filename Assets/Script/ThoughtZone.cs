using UnityEngine;

public class ThoughtZone : MonoBehaviour
{
    [TextArea]
    public string thoughtText;
    public float displayDuration = 4f;
    public float appearanceDelay = 0f;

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
        ThoughtDisplay.Instance.ShowThought(thoughtText, displayDuration);
    }
}
