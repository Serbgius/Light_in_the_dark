using UnityEngine;
using UnityEngine.UI;

public class ButtonTransparencyEffect : MonoBehaviour
{
    private Image buttonImage;
    private float baseAlpha = 0f;
    private float pressedAlpha = 0.2f;

    private void Start()
    {
        buttonImage = GetComponent<Image>();
        if (buttonImage != null)
        {
            // Устанавливаем начальную прозрачность
            Color color = buttonImage.color;
            color.a = baseAlpha;
            buttonImage.color = color;
        }
    }

    public void OnPointerDown()
    {
        if (buttonImage != null)
        {
            Color color = buttonImage.color;
            color.a = pressedAlpha;
            buttonImage.color = color;
        }
    }

    public void OnPointerUp()
    {
        if (buttonImage != null)
        {
            Color color = buttonImage.color;
            color.a = baseAlpha;
            buttonImage.color = color;
        }
    }
}