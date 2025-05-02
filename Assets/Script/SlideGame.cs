using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class SlideGame : MonoBehaviour
{
    [SerializeField] private RectTransform EmptySpace; 
    [SerializeField] private Canvas canvas; 
    private GraphicRaycaster raycaster;
    private EventSystem eventSystem;

    private float caseSize; 
    [SerializeField] private RectTransform referenceCase;

    [SerializeField] private List<RectTransform> cases; 

    void Start()
    {
       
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

       
        caseSize = referenceCase.sizeDelta.x * referenceCase.localScale.x;
        Debug.Log($"Taille réelle d'une case : {caseSize}");

       
        foreach (RectTransform rect in cases)
        {
            AlignToGrid(rect);
        }
        AlignToGrid(EmptySpace);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("Clic détecté !");
           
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

            foreach (RaycastResult result in results)
            {
                RectTransform clickedObject = result.gameObject.GetComponent<RectTransform>();
                if (clickedObject != null)
                {
                    Debug.Log($"Objet cliqué : {result.gameObject.name}");
                    if (IsAdjacent(clickedObject))
                    {
                      
                        Vector2 lastEmptySpacePosition = EmptySpace.anchoredPosition;
                        EmptySpace.anchoredPosition = clickedObject.anchoredPosition;
                        clickedObject.anchoredPosition = lastEmptySpacePosition;

                       
                        AlignToGrid(EmptySpace);
                        AlignToGrid(clickedObject);

                        Debug.Log($"Échange effectué avec : {result.gameObject.name}");
                    }
                    else
                    {
                        Debug.Log("La case cliquée n'est pas adjacente à l'EmptySpace.");
                    }
                    break;
                }
            }
        }
    }

    
    private bool IsAdjacent(RectTransform clickedObject)
    {
        Vector2 emptyPos = EmptySpace.anchoredPosition;
        Vector2 clickedPos = clickedObject.anchoredPosition;

        Debug.Log($"Position EmptySpace : {emptyPos}, Position Case Cliquée : {clickedPos}");

       
        float distanceX = Mathf.Abs(emptyPos.x - clickedPos.x);
        float distanceY = Mathf.Abs(emptyPos.y - clickedPos.y);

        Debug.Log($"DistanceX : {distanceX}, DistanceY : {distanceY}, CaseSize : {caseSize}");

       
        return (distanceX == caseSize && distanceY == 0) || (distanceX == 0 && distanceY == caseSize);
    }

    private void AlignToGrid(RectTransform rect)
    {
        Vector2 alignedPosition = new Vector2(
            Mathf.Round(rect.anchoredPosition.x / caseSize) * caseSize,
            Mathf.Round(rect.anchoredPosition.y / caseSize) * caseSize
        );
        rect.anchoredPosition = alignedPosition;
    }

    void AlignCasesToGrid()
    {
        foreach (RectTransform rect in cases)
        {
            Vector2 alignedPosition = new Vector2(
                Mathf.Round(rect.anchoredPosition.x / caseSize) * caseSize,
                Mathf.Round(rect.anchoredPosition.y / caseSize) * caseSize
            );
            rect.anchoredPosition = alignedPosition;
        }
    }
}
