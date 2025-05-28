using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class SliderCode : MonoBehaviour
{
    [SerializeField] private GameObject codeUI;
    [SerializeField] private Image[] letterDisplays; 
    [SerializeField] private Button[] upButtons;
    [SerializeField] private Button[] downButtons;
    [SerializeField] private Sprite[] letterSprites; 
    [SerializeField] private string correctCode = "CJBBAAJ"; 
    [SerializeField] private Animator coffreAnimator;
    [SerializeField] private string openTrigger = "Open";

     [SerializeField] private GameObject clef; 
    [SerializeField] private InteractableCode interactableCode;

    private int[] currentIndexes = new int[7];
    private char[] alphabet = "ABCDEFGHIJ".ToCharArray();

    void Start()
    {
        for (int i = 0; i < 7; i++) 
        {
            int capturedIndex = i;
            upButtons[capturedIndex].onClick.AddListener(() => ChangeLetter(capturedIndex, 1));
            downButtons[capturedIndex].onClick.AddListener(() => ChangeLetter(capturedIndex, -1));
            currentIndexes[capturedIndex] = 0;
            UpdateLetterDisplay(capturedIndex);
        }
    }

    private void ChangeLetter(int pos, int direction)
    {
        Debug.Log($"ChangeLetter appelé pour pos={pos}, direction={direction}");
        int count = letterSprites.Length;
        currentIndexes[pos] = (currentIndexes[pos] + direction + count) % count;
        UpdateLetterDisplay(pos);
    }

    private void UpdateLetterDisplay(int pos)
    {
        if (letterDisplays[pos] != null && letterSprites.Length > 0)
            letterDisplays[pos].sprite = letterSprites[currentIndexes[pos]];
    }

    public void ValidateCode()
    {
        string entered = "";
        for (int i = 0; i < 7; i++)
            entered += alphabet[currentIndexes[i]];

        Debug.Log($"Code entré : {entered} | Code attendu : {correctCode}");

        if (entered == correctCode)
        {
            Debug.Log("Code correct !");
            if (coffreAnimator != null)
                coffreAnimator.SetTrigger(openTrigger);
            clef.SetActive(true);
            if (interactableCode != null)
                interactableCode.ForceCloseUI();
            else if (codeUI != null)
                codeUI.SetActive(false);
                
            var fpsController = FindObjectOfType<FPSController>();
            if (fpsController != null)
            fpsController.SetMovementEnabled(true);
        }
        else
        {
            Debug.Log("Code incorrect !");
        }
    }
}
