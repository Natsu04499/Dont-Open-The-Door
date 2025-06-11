using UnityEngine;

public class RecipePickup : MonoBehaviour
{
    [SerializeField] private GameObject recipeUIPanel;
    private static bool recipeCollected = false;

    public static bool HasRecipe => recipeCollected;

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && !recipeCollected)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                recipeCollected = true;

                if (recipeUIPanel != null)
                    recipeUIPanel.SetActive(true);

                Destroy(gameObject);
            }
        }
    }
}
