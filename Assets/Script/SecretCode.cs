using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SecretCode : MonoBehaviour
{
    public GameObject CodeUI;
    private bool isCodeUIActive = false;

    private string secretCode = "JJCABBAJ";
    public TMP_InputField inputCode;
    public Button submitButton; 

    void Start()
    {
        
        if (submitButton != null)
        {
            submitButton.onClick.AddListener(CheckCode);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.O))
        {
            ToggleCode();
        }

         if (isCodeUIActive && Input.GetKeyDown(KeyCode.Return))
        {
            CheckCode();
        }
    }

    void ToggleCode()
    {
        isCodeUIActive = !isCodeUIActive;
        CodeUI.SetActive(isCodeUIActive);

        Cursor.lockState = isCodeUIActive ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isCodeUIActive;
    }

    void CheckCode()
    {
        if (inputCode.text == secretCode)
        {
            Debug.Log("Le code est correct !");
        }
        else
        {
            Debug.Log("Le code est incorrect !");
            inputCode.text = "";
        }
    }

    public bool IsCodeUIActive()
    {
        return isCodeUIActive;
    }
}
