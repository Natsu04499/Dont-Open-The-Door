using UnityEngine;
using UnityEngine.Video;

public class CinematicTrigger : MonoBehaviour
{
    [SerializeField] private VideoPlayer cinematicPlayer; 
    [SerializeField] private FPSController fpsController; 

    [SerializeField] private GameObject cinematicCanvas;
    [SerializeField] private float cinematicDuration = 5f; 
    private bool hasPlayed = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!hasPlayed && other.CompareTag("Player"))
        {
            hasPlayed = true;

            if (fpsController != null)
                fpsController.SetMovementEnabled(false);

           
            StartCoroutine(StartCinematicWithDelay());
        }
    }

    private System.Collections.IEnumerator StartCinematicWithDelay()
    {
        yield return new WaitForSeconds(2f); 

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

        
        if (fpsController != null)
            fpsController.SetMovementEnabled(true);

        
        gameObject.SetActive(false);
    }
}
