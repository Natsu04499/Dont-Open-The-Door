using UnityEditor;
using UnityEngine;

public class SlideGame : MonoBehaviour
{

    public Transform EmptySpace = null;
    private Camera _camera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _camera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = _camera.ScreenPointToRay(Input.mousePosition);
           RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);
           if (hit)
           {
            if (Vector2.Distance(EmptySpace.position, hit.transform.position) < 4)
            {
                Vector2 lastEmptySpacePosition = EmptySpace.position;
                EmptySpace.position = hit.transform.position;
                hit.transform.position = lastEmptySpacePosition;
            }
            Debug.Log(hit.transform.name);
           }
        }
    }
}
