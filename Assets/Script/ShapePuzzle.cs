using UnityEngine;
using UnityEngine.UI;

public class ShapePuzzle : MonoBehaviour
{
    [SerializeField] private GameObject puzzleUI;
    [SerializeField] private Image[] shapeDisplays; 
    [SerializeField] private Button[] upButtons;   
    [SerializeField] private Button[] downButtons;  
    [SerializeField] private Sprite[] shapeSprites; 
    [SerializeField] private int[] correctOrder = { 0, 1, 2, 3 }; 
    [SerializeField] private Animator coffreAnimator;
    [SerializeField] private string openTrigger = "Open";
    [SerializeField] private GameObject clef;
    [SerializeField] private InteractableShapePuzzle interactableShapePuzzle;

    private int[] currentIndexes = new int[4];

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < 4; i++)
        {
            int idx = i;
            upButtons[idx].onClick.AddListener(() => ChangeShape(idx, 1));
            downButtons[idx].onClick.AddListener(() => ChangeShape(idx, -1));
            currentIndexes[idx] = 0;
            UpdateShapeDisplay(idx);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void ChangeShape(int pos, int direction)
    {
        int count = shapeSprites.Length;
        currentIndexes[pos] = (currentIndexes[pos] + direction + count) % count;
        UpdateShapeDisplay(pos);
    }

    private void UpdateShapeDisplay(int pos)
    {
        if (shapeDisplays[pos] != null && shapeSprites.Length > 0)
            shapeDisplays[pos].sprite = shapeSprites[currentIndexes[pos]];
    }

    public void ValidateShapes()
    {
        // Affiche le code entré et le code attendu
        string entered = "";
        string attendu = "";
        for (int i = 0; i < 4; i++)
        {
            entered += currentIndexes[i] + " ";
            attendu += correctOrder[i] + " ";
        }
        Debug.Log($"Ordre entré : {entered}| Ordre attendu : {attendu}");

        for (int i = 0; i < 4; i++)
        {
            if (currentIndexes[i] != correctOrder[i])
            {
                Debug.Log("Mauvais ordre !");
                return;
            }
        }

        Debug.Log("Bonne combinaison !");
        if (coffreAnimator != null)
            coffreAnimator.SetTrigger(openTrigger);
        if (clef != null)
            clef.SetActive(true);
        if (interactableShapePuzzle != null)
        {
            interactableShapePuzzle.OnPuzzleSolved(); // Lance la cinématique et la pensée
            interactableShapePuzzle.ForceCloseUI();
        }
        else if (puzzleUI != null)
        {
            puzzleUI.SetActive(false);
        }

        var fpsController = FindObjectOfType<FPSController>();
        if (fpsController != null)
            fpsController.SetMovementEnabled(true);
    }
}
