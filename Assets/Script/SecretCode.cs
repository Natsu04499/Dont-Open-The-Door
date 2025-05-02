using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SecretCode : MonoBehaviour, Interactable
{
    [SerializeField] private GameObject CodeUI;
    private bool isCodeUIActive = false;

    [SerializeField] private string secretCode = "JJCABBAJ";
    [SerializeField] private TMP_InputField inputCode;
    [SerializeField] private Button submitButton;

    public string InteractMessage => "Appuyez sur E pour entrer le code secret";

    void Start()
    {
        if (submitButton != null)
        {
            submitButton.onClick.AddListener(CheckCode);
        }
    }

    void Update()
    {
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

    public void Interact()
    {
        ToggleCode();
    }

    public bool IsCodeUIActive()
    {
        return isCodeUIActive;
    }
}
