using UnityEngine;

public class TowerBuilder : MonoBehaviour
{
    [Header("Настройки")]
    public GameObject towerPrefab;      // Префаб самой башни
    public GameObject previewPrefab;    // Полупрозрачный префаб для предпросмотра
    public LayerMask groundLayer;       // Слой земли, куда можно ставить башню

    private GameObject currentPreview;
    private bool isPlacing = false;

    void Update()
    {
        // Нажатие клавиши 1 — включить или отменить режим строительства
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            TogglePlacingMode();
        }

        if (isPlacing)
        {
            MovePreviewToMouse();

            // Нажатие ЛКМ — поставить башню
            if (Input.GetMouseButtonDown(0))
            {
                PlaceTower();
            }
        }
    }

    void TogglePlacingMode()
    {
        isPlacing = !isPlacing;

        if (isPlacing)
        {
            currentPreview = Instantiate(previewPrefab);
        }
        else if (currentPreview != null)
        {
            Destroy(currentPreview);
        }
    }

    void MovePreviewToMouse()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, groundLayer))
        {
            currentPreview.transform.position = hit.point;
        }
    }

    void PlaceTower()
    {
        if (currentPreview != null)
        {
            Instantiate(towerPrefab, currentPreview.transform.position, Quaternion.identity);
            Destroy(currentPreview);
            isPlacing = false;
        }
    }
}
