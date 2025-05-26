using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class SliderCode : MonoBehaviour
{

    private bool CadreCode = false;
    private bool LetterCode = false;
    private GraphicRaycaster raycaster;
     private EventSystem eventSystem;
     [SerializeField] private Canvas canvas;
    [SerializeField] private Animator coffreAnimator;
    [SerializeField] private List<RectTransform> caseL;
    [SerializeField] private string openTrigger = "Open";
    public string InteractMessage => "Appuyez sur E pour entrer le code secret";


    void Start()
    {
        // Initialisation du raycaster et de l'EventSystem
        raycaster = canvas.GetComponent<GraphicRaycaster>();
        if (raycaster == null)
        {
            Debug.LogError("GraphicRaycaster non trouvé sur le Canvas !");
            return;
        }

        eventSystem = EventSystem.current;
        if (eventSystem == null)
        {
            Debug.LogError("EventSystem non trouvé dans la scène !");
            return;
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("Clic Détecté");
            PointerEventData pointerEventData = new PointerEventData(eventSystem)
            {
                position = Input.mousePosition
            };
             List<RaycastResult> results = new List<RaycastResult>();

            raycaster.Raycast(pointerEventData, results);

            if (results.Count == 0)
            {
                Debug.Log("Aucun élément UI cliqué.");
                return;
            }
        }
    }

    public void CheckCode()
    {
        string[] ordrecode = new string[]
        {
            "letter1", "letter2", "letter3", "letter4", "letter5", "letter6", "letter7", "letter8"
        };

        List<RectTransform> caseletter = new List<RectTransform>(caseL);
        caseletter.Sort((a, b) =>
        {
            if (Mathf.Abs(a.anchoredPosition.y - b.anchoredPosition.y) > 0.01f)
                return b.anchoredPosition.y.CompareTo(a.anchoredPosition.y);
            return a.anchoredPosition.x.CompareTo(b.anchoredPosition.x);
        });

        for (int i = 0; i < ordrecode.Length; i++)
        {
            if (caseletter[i].name != ordrecode[i])
            {
                Debug.Log("Le code n'est pas le bon");
                return;
            }
        }

        Debug.Log("Bravo le code est le bon !");
    }
}
