using UnityEngine;
using TMPro;

public class Bard : NPC
{
    [SerializeField] private GameObject dialoguePanel; // Основная панель с кнопками
    [SerializeField] private GameObject dialogueSubPanel; // Новая панель для диалога
    [SerializeField] private TextMeshProUGUI dialogueText; // Текст на основной панели
    [SerializeField] private TextMeshProUGUI dialogueSubText; // Текст на подпанели
    [SerializeField] private GameObject talkButton; // Кнопка "Поговорить"
    [SerializeField] private GameObject songButton; // Кнопка "Послушать песню"
    [SerializeField] private GameObject closeButton; // Кнопка "Закрыть" на основной панели
    [SerializeField] private GameObject locationButton; // Кнопка "где я нахожусь"
    [SerializeField] private GameObject strengthButton; // Кнопка "Как я могу стать сильнее?"
    [SerializeField] private GameObject subCloseButton; // Кнопка "Закрыть" на подпанели

    protected override void OnInteract()
    {
        ShowDialogueUI();
        UpdateDialogueText("Здравствуй, путник!"); // Изначальный текст при открытии
    }

    private void UpdateDialogueText(string text)
    {
        if (dialogueText != null)
        {
            dialogueText.text = text;
        }
    }

    private void UpdateSubDialogueText(string text)
    {
        if (dialogueSubText != null)
        {
            dialogueSubText.text = text;
        }
    }

    public void StartTalk()
    {
        dialoguePanel.SetActive(false); 
        dialogueSubPanel.SetActive(true); 
        UpdateSubDialogueText("Бард: Отлично, о чём ты хочешь узнать?");
        if (locationButton != null) locationButton.SetActive(true); 
        if (strengthButton != null) strengthButton.SetActive(true); 
        if (subCloseButton != null) subCloseButton.SetActive(true); 
    }

    public void PlaySong()
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.PlayBardSong();
            UpdateDialogueText("Бард начал петь!");
        }
    }

    public void CloseDialogue()
    {
        HideDialogueUI();
    }

    public void ShowLocationInfo()
    {
        UpdateSubDialogueText("Это наш замок, наш последний рубеж защиты от тьмы. За его пределами тебя ждёт множество опасностей. Но глядя на тебя, я чувствую, что тебе это под силу."); // Замени на свой текст
    }

    public void ShowStrengthInfo()
    {
        UpdateSubDialogueText("Чтобы стать сильнее, найди алтарь в западной комнате. Улучшений требуют душ, которые ты можешь получить с побеждённых противников. Также обратись к наставнику в южной части замка.");
    }

    public void CloseSubDialogue()
    {
        dialogueSubPanel.SetActive(false); // Скрываем подпанель
        dialoguePanel.SetActive(true); // Возвращаемся к основной панели
    }

    protected override void ShowDialogueUI()
    {
        base.ShowDialogueUI();
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(true);
            if (talkButton != null) talkButton.SetActive(true);
            if (songButton != null) songButton.SetActive(true);
            if (closeButton != null) closeButton.SetActive(true);
            // Устанавливаем текст кнопок
            talkButton.GetComponentInChildren<TextMeshProUGUI>().text = "Поговорить";
            songButton.GetComponentInChildren<TextMeshProUGUI>().text = "Послушать песню";
            closeButton.GetComponentInChildren<TextMeshProUGUI>().text = "Закрыть";
        }
    }

    protected override void HideDialogueUI()
    {
        base.HideDialogueUI();
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
            if (talkButton != null) talkButton.SetActive(false);
            if (songButton != null) songButton.SetActive(false);
            if (closeButton != null) closeButton.SetActive(false);
        }
        if (dialogueSubPanel != null)
        {
            dialogueSubPanel.SetActive(false);
            if (locationButton != null) locationButton.SetActive(false);
            if (strengthButton != null) strengthButton.SetActive(false);
            if (subCloseButton != null) subCloseButton.SetActive(false);
        }
    }
}