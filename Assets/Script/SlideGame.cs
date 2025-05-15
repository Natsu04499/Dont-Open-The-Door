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
    [SerializeField] private GameObject puzzleUI;
    [SerializeField] private Animator coffreAnimator;
    [SerializeField] private string openTrigger = "Open";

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

        // Calcul de la taille réelle d'une case
        caseSize = referenceCase.sizeDelta.x * referenceCase.localScale.x;
        Debug.Log($"Taille réelle d'une case : {caseSize}");

        // Aligner toutes les cases et l'EmptySpace sur la grille
        foreach (RectTransform rect in cases)
        {
            AlignToGrid(rect);
        }
        AlignToGrid(EmptySpace);

        // Mélanger les cases
        ShuffleCases();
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
                        // Échanger les positions
                        Vector2 lastEmptySpacePosition = EmptySpace.anchoredPosition;
                        EmptySpace.anchoredPosition = clickedObject.anchoredPosition;
                        clickedObject.anchoredPosition = lastEmptySpacePosition;

                        AlignToGrid(EmptySpace);
                        AlignToGrid(clickedObject);

                        Debug.Log($"Échange effectué avec : {result.gameObject.name}");

                        // Vérifier si les cases sont dans le bon ordre
                        if (CheckWinCondition())
                        {
                            Debug.Log("Félicitations ! Vous avez gagné !");
                            if (puzzleUI != null)
                                puzzleUI.SetActive(false); // Cache l'UI du puzzle

                            if (coffreAnimator != null)
                                coffreAnimator.SetTrigger(openTrigger); // Joue l'animation d'ouverture du coffre

                            // Réactive le mouvement et cache la souris
                            var fpsController = FindObjectOfType<FPSController>();
                            if (fpsController != null)
                                fpsController.SetMovementEnabled(true);

                            Cursor.lockState = CursorLockMode.Locked;
                            Cursor.visible = false;
                        }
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

    private void ShuffleCases()
    {
        // Mélanger les cases
        for (int i = 0; i < cases.Count; i++)
        {
            int randomIndex = Random.Range(0, cases.Count);
            Vector2 tempPosition = cases[i].anchoredPosition;
            cases[i].anchoredPosition = cases[randomIndex].anchoredPosition;
            cases[randomIndex].anchoredPosition = tempPosition;
        }

        // S'assurer que l'EmptySpace reste à une position valide
        AlignToGrid(EmptySpace);

        // Afficher les positions des cases après le mélange
        for (int i = 0; i < cases.Count; i++)
        {
            Debug.Log($"Case {cases[i].name} position après mélange : {cases[i].anchoredPosition}");
        }
        Debug.Log($"EmptySpace position après mélange : {EmptySpace.anchoredPosition}");
    }

    private bool CheckWinCondition()
    {
        // On suppose que la grille commence en haut à gauche et se lit de gauche à droite, ligne par ligne
        for (int i = 0; i < cases.Count; i++)
        {
            // Position attendue pour chaque case
            float expectedX = (i % 3) * caseSize;
            float expectedY = -(i / 3) * caseSize; // Y négatif car l'UI va du haut vers le bas

            Vector2 expectedPos = new Vector2(expectedX, expectedY);

            // Tolérance pour éviter les erreurs de flottants
            if (Vector2.Distance(cases[i].anchoredPosition, expectedPos) > 0.01f)
                return false;
        }

        // Vérifie que l'EmptySpace est à la dernière position
        float emptyExpectedX = (cases.Count % 3) * caseSize;
        float emptyExpectedY = -(cases.Count / 3) * caseSize;
        Vector2 emptyExpectedPos = new Vector2(emptyExpectedX, emptyExpectedY);

        if (Vector2.Distance(EmptySpace.anchoredPosition, emptyExpectedPos) > 0.01f)
            return false;

        return true;
    }

    private void SortCasesList()
    {
        cases.Sort((a, b) =>
        {
            // Compare d'abord la position Y (lignes), puis X (colonnes)
            if (Mathf.Abs(a.anchoredPosition.y - b.anchoredPosition.y) > 0.01f)
                return b.anchoredPosition.y.CompareTo(a.anchoredPosition.y); // Attention : Y inversé en UI
            return a.anchoredPosition.x.CompareTo(b.anchoredPosition.x);
        });
    }
}
