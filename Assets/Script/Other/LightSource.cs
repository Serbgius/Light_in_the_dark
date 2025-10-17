using UnityEngine;

public class LightSource : MonoBehaviour
{
    [SerializeField] private Sprite offSprite; // Спрайт выключенного источника света
    [SerializeField] private Sprite onSprite;  // Спрайт включённого источника света
    private SpriteRenderer spriteRenderer;
    private bool isLit = false;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = offSprite; // По умолчанию свет выключен
    }

    public void LightUp()
    {
        isLit = true;
        spriteRenderer.sprite = onSprite; // Переключаем на спрайт включённого света
        Debug.Log("LightSource activated at " + transform.position);
    }

    public bool IsLit()
    {
        return isLit; // Проверка, зажжён ли свет
    }
}