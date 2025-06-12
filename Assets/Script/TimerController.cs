using System;
using TMPro;
using UnityEngine;
using UnityEngine.Video;
using System.Collections;

public class TimerController : MonoBehaviour
{

[SerializeField] private float StartTime;
private float TimeLeft;

[SerializeField] private TMP_Text TimerText;

[SerializeField] private VideoPlayer screamerVideoPlayer;
[SerializeField] private GameObject gameOverImage; 
[SerializeField] private CanvasGroup gameOverCanvasGroup;
[SerializeField] private GameObject rawImageScreamer;
private bool hasTriggeredEnd = false;

private bool isPaused = false;

[SerializeField] private Canvas mainUICanvas;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TimeLeft = StartTime;
        TimerText.gameObject.SetActive(true);
    }

    public void SetPaused(bool paused)
    {
        isPaused = paused;
    }

    // Update is called once per frame
    void Update()
    {
        if (isPaused) return;

        if (TimeLeft > 0)
        {
            TimeLeft -= Time.deltaTime;
            if (TimeLeft > 60)
            {
                FormatToMinSec();
            }
            else
            {
                TimerText.text = TimeLeft.ToString("0:00");
            }
        }
        else if (!hasTriggeredEnd)
        {
            hasTriggeredEnd = true;
            TimerText.text = "00:00";
            BlockPlayerAndUI();
            StartCoroutine(PlayScreamerAndGameOver());
        }
    }

    void FormatToMinSec()
    {
        float mins = Mathf.Floor(TimeLeft / 60);
        float secs = Mathf.Floor(TimeLeft % 60);

        TimerText.text = string.Format("{0:00}:{1:00}", mins, secs);
    }

    private IEnumerator PlayScreamerAndGameOver()
    {
        Debug.Log("Début PlayScreamerAndGameOver");

        if (rawImageScreamer != null)
            rawImageScreamer.SetActive(true);

        if (screamerVideoPlayer != null)
        {
            Debug.Log("Lancement de la vidéo screamer");
            screamerVideoPlayer.gameObject.SetActive(true);
            screamerVideoPlayer.Play();
            Debug.Log($"Durée de la vidéo : {screamerVideoPlayer.clip?.length ?? 0} secondes");

            while (screamerVideoPlayer.isPlaying)
                yield return null;

            Debug.Log("Vidéo terminée");
            screamerVideoPlayer.gameObject.SetActive(false);
        }

        if (rawImageScreamer != null)
            rawImageScreamer.SetActive(false);

        if (gameOverImage != null && gameOverCanvasGroup != null)
        {
            Debug.Log("Affichage de l'image Game Over");
            gameOverImage.SetActive(true);
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime;
                gameOverCanvasGroup.alpha = t;
                yield return null;
            }
            gameOverCanvasGroup.alpha = 1f;
        }
        else
        {
            Debug.LogWarning("gameOverImage ou gameOverCanvasGroup non assigné !");
        }

        StartCoroutine(WaitForClickAndQuit());
    }

    private IEnumerator WaitForClickAndQuit()
    {
       
        while (!Input.GetMouseButtonDown(0))
            yield return null;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

private void BlockPlayerAndUI()
{
    var fps = FindObjectOfType<FPSController>();
    if (fps != null)
        fps.SetMovementEnabled(false);

    if (mainUICanvas != null)
        mainUICanvas.enabled = false;

    Cursor.lockState = CursorLockMode.None;
    Cursor.visible = true;
}

public void TriggerGameOver()
{
    if (!hasTriggeredEnd)
    {
        hasTriggeredEnd = true;
        if (TimerText != null)
            TimerText.text = "00:00";
        BlockPlayerAndUI();
        StartCoroutine(PlayScreamerAndGameOver());
    }
}
}
