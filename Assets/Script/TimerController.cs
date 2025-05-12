using System;
using TMPro;
using UnityEngine;

public class TimerController : MonoBehaviour
{

[SerializeField] private float StartTime;
private float TimeLeft;

[SerializeField] private TMP_Text TimerText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TimeLeft = StartTime;
        TimerText.gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        if (TimeLeft > 0)
        {
            TimeLeft -= Time.deltaTime;
            if(TimeLeft > 60)
            {
                // Mins + Secs
                FormatToMinSec();
            }
            else 
            {
                TimerText.text = TimeLeft.ToString("0:00");
            }
        }
        else
        {
            
        }
    }

    void FormatToMinSec()
    {
        float mins = Mathf.Floor(TimeLeft / 60);
        float secs = Mathf.Floor(TimeLeft % 60);

        TimerText.text = string.Format("{0:00}:{1:00}", mins, secs);
    }
}
