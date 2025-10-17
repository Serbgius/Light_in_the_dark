using UnityEngine;
using TMPro;
using System.Collections;

public class InteractionPrompt : MonoBehaviour
{
    [SerializeField] private GameObject interactionText; // Ссылка на UI-объект с текстом
    [SerializeField] private KeyCode interactionKey = KeyCode.E; // Клавиша для взаимодействия
    protected bool isPlayerInRange = false;

    private Mentor mentor; // Ссылка на компонент Mentor

    private void Start()
    {
        // Получаем компонент Mentor
        mentor = GetComponent<Mentor>();
        // Предзагрузка текста
        StartCoroutine(PreloadText());
    }

    private IEnumerator PreloadText()
    {
        if (interactionText != null)
        {
            // Временно активируем текст
            interactionText.SetActive(true);
            // Даём кадр на рендер
            yield return null;
            // Задаём тестовый текст для инициализации шрифта
            TextMeshProUGUI tmpText = interactionText.GetComponent<TextMeshProUGUI>();
            if (tmpText != null)
            {
                tmpText.text = " ";
                yield return null; // Ещё один кадр для полной загрузки
            }
            // Скрываем текст
            interactionText.SetActive(false);
        }
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) // Убедись, что у игрока есть тег "Player"
        {
            isPlayerInRange = true;
            if (interactionText != null)
            {
                interactionText.SetActive(true); // Показываем подсказку
                TextMeshProUGUI tmpText = interactionText.GetComponent<TextMeshProUGUI>();
                if (tmpText != null)
                {
                    tmpText.text = "Нажмите E для взаимодействия"; // Устанавливаем текст подсказки
                }
            }
        }
    }

    protected virtual void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            if (interactionText != null)
            {
                interactionText.SetActive(false); // Скрываем подсказку
            }
            // Передаем управление закрытием диалога Mentor
            if (mentor != null)
            {
                mentor.TriggerHideDialogueUI();
            }
        }
    }

    protected virtual void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(interactionKey))
        {
            Interact(); // Вызываем метод взаимодействия
        }
    }

    protected virtual void Interact()
    {
        // Вызываем метод взаимодействия Mentor, если он есть
        if (mentor != null)
        {
            mentor.TriggerShowDialogueUI();
        }
        Debug.Log("Игрок взаимодействует с " + gameObject.name);
    }
}