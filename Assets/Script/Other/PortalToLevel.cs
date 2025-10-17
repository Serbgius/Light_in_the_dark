using UnityEngine;
using TMPro; // Если используешь TextMeshPro, иначе используй UnityEngine.UI для Text

public class PortalToLevel : MonoBehaviour
{
    [SerializeField] private bool isHubPortal = true; // Укажи true для портала в хабе, false для порталов на уровнях
    private bool isActive = false; // Состояние портала
    [SerializeField] private TMP_Text notificationText; // Ссылка на текстовый UI-элемент для сообщений

    private void Start()
    {
        if (!isHubPortal)
        {
            DeactivatePortal(); // Портал на уровне изначально неактивен
        }
        else
        {
            ActivatePortal(); // Портал в хабе всегда активен
        }
        if (notificationText != null)
        {
            notificationText.gameObject.SetActive(false); // Скрываем текст по умолчанию
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && isActive)
        {
            ScreenFade.Instance.FadeOut(() =>
            {
                LevelManager.Instance.TeleportPlayer(collision, isHubPortal);
                ScreenFade.Instance.FadeIn();
            });
        }
        else if (collision.CompareTag("Player") && !isActive && !isHubPortal && LevelManager.Instance.currentSpawner != null)
        {
            // Проверяем, остались ли враги
            if (LevelManager.Instance.currentSpawner.EnemiesRemaining > 0)
            {
                ShowNotification("Печать вас не пускает - победите всех врагов");
            }
        }
    }

    public void ActivatePortal()
    {
        isActive = true;
        // Здесь можно добавить визуальный эффект активации
        if (notificationText != null && notificationText.gameObject.activeSelf)
        {
            notificationText.gameObject.SetActive(false); // Скрываем сообщение при активации
        }
    }

    public void DeactivatePortal()
    {
        isActive = false;
        // Здесь можно добавить визуальный эффект деактивации
        if (notificationText != null && LevelManager.Instance.currentSpawner != null && LevelManager.Instance.currentSpawner.EnemiesRemaining > 0)
        {
            ShowNotification("Печать вас не пускает - победите всех врагов");
        }
    }

    private void ShowNotification(string message)
    {
        if (notificationText != null)
        {
            notificationText.text = message;
            notificationText.gameObject.SetActive(true);
            // Можно добавить таймер для автоматического скрытия
            Invoke("HideNotification", 3f); // Скрываем через 3 секунды
        }
    }

    private void HideNotification()
    {
        if (notificationText != null && notificationText.gameObject.activeSelf)
        {
            notificationText.gameObject.SetActive(false);
        }
    }
}