using UnityEngine;
using UnityEngine.Video;

public class CinematicTrigger : MonoBehaviour
{
    [SerializeField] private VideoPlayer cinematicPlayer; 
    [SerializeField] private FPSController fpsController; 
    [SerializeField] private TimerController timerController;
    [SerializeField] private AudioSource ambianceAudio;

    [SerializeField] private GameObject cinematicCanvas;
    [SerializeField] private float cinematicDuration = 5f; 
    private bool hasPlayed = false;

    [SerializeField] [TextArea] private string thoughtAfterCinematic;
    [SerializeField] private float thoughtDuration = 4f;
    [SerializeField] private AudioClip thoughtVoiceClip;
    [SerializeField] private AudioSource thoughtAudioSource;

    public float CinematicDuration => cinematicDuration;

    private void OnTriggerEnter(Collider other)
    {
        if (!hasPlayed && other.CompareTag("Player"))
        {
            PlayCinematic();
        }
    }

    public void PlayCinematic()
    {
        if (!hasPlayed)
        {
            hasPlayed = true;

            if (ambianceAudio != null)
                ambianceAudio.Pause();

            if (fpsController != null)
                fpsController.SetMovementEnabled(false);

            if (timerController != null)
                timerController.SetPaused(true);

            StartCoroutine(StartCinematicWithDelay());
        }
    }

    private System.Collections.IEnumerator StartCinematicWithDelay()
    {
        yield return new WaitForSeconds(0.5f); 

        if (cinematicPlayer != null)
        {
            cinematicPlayer.gameObject.SetActive(true);
            cinematicCanvas.gameObject.SetActive(true);
            cinematicPlayer.Play();
        }

        float wait = cinematicDuration > 0 ? cinematicDuration : (float)cinematicPlayer.length;
        StartCoroutine(EndCinematicAfter(wait));
    }

    private System.Collections.IEnumerator EndCinematicAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);

        if (cinematicPlayer != null)
        {
            cinematicPlayer.Stop();
            cinematicPlayer.gameObject.SetActive(false);
            cinematicCanvas.gameObject.SetActive(false);
        }

        if (ambianceAudio != null)
            ambianceAudio.UnPause();

        if (fpsController != null)
            fpsController.SetMovementEnabled(true);

        if (timerController != null)
            timerController.SetPaused(false);

        // Joue la voix si présente
        if (!string.IsNullOrEmpty(thoughtAfterCinematic))
        {
            if (thoughtVoiceClip != null && thoughtAudioSource != null)
                thoughtAudioSource.PlayOneShot(thoughtVoiceClip);

            ThoughtDisplay.Instance.ShowThought(thoughtAfterCinematic, thoughtDuration);
        }

        gameObject.SetActive(false);
    }
}
