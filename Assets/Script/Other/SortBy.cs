using UnityEngine;
using UnityEngine.Rendering;

public class SortByY : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private SortingGroup sortingGroup;
    [SerializeField] private float sortingPriority = 0f; // Приоритет сортировки (чем выше, тем выше объект)
    [SerializeField] private float yOffset = 0.5f; // Смещение Y для визуальной высоты

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        sortingGroup = GetComponent<SortingGroup>();
    }

    void Update()
    {
        // Сортировка по Y-позиции с учётом приоритета
        float adjustedY = transform.position.y + yOffset;
        int sortingOrder = Mathf.RoundToInt(-adjustedY * 100 + sortingPriority * 1000);

        if (sortingGroup != null)
        {
            sortingGroup.sortingOrder = sortingOrder;
        }
        else if (spriteRenderer != null)
        {
            spriteRenderer.sortingOrder = sortingOrder;
        }
    }
}