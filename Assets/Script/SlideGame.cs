using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class SlideGame : MonoBehaviour
{
    public RectTransform EmptySpace; // Référence à l'espace vide (UI)
    public Canvas canvas; // Référence au Canvas contenant les éléments UI
    private GraphicRaycaster raycaster;
    private EventSystem eventSystem;

    void Start()
    {
        // Récupérer le GraphicRaycaster et l'EventSystem
        raycaster = canvas.GetComponent<GraphicRaycaster>();
        eventSystem = EventSystem.current;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // Créer une liste pour stocker les résultats du raycast
            PointerEventData pointerEventData = new PointerEventData(eventSystem)
            {
                position = Input.mousePosition
            };
            List<RaycastResult> results = new List<RaycastResult>();

            // Effectuer un raycast UI
            raycaster.Raycast(pointerEventData, results);

            // Vérifier si un élément UI a été cliqué
            foreach (RaycastResult result in results)
            {
                RectTransform clickedObject = result.gameObject.GetComponent<RectTransform>();
                if (clickedObject != null && Vector2.Distance(EmptySpace.anchoredPosition, clickedObject.anchoredPosition) < 100)
                {
                    // Échanger les positions
                    Vector2 lastEmptySpacePosition = EmptySpace.anchoredPosition;
                    EmptySpace.anchoredPosition = clickedObject.anchoredPosition;
                    clickedObject.anchoredPosition = lastEmptySpacePosition;

                    Debug.Log($"Objet cliqué : {result.gameObject.name}");
                    break;
                }
            }
        }
    }
}
