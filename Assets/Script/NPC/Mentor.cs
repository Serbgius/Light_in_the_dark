using UnityEngine;
using TMPro;

public class Mentor : NPC
{
    [SerializeField] private GameObject dialoguePanelCanvasMentor; // Основной Canvas диалога
    [SerializeField] private GameObject dialoguePanelMentor; // Начальная панель
    [SerializeField] private GameObject dialoguePanel; // Панель диалога
    [SerializeField] private GameObject enemyPanel; // Панель бестиария
    [SerializeField] private TextMeshProUGUI dialogueText; // Текст на начальной панели
    [SerializeField] private TextMeshProUGUI dialogueText1; // Текст для дополнительной информации
    [SerializeField] private TextMeshProUGUI dialogueSubText; // Текст на панели диалога
    [SerializeField] private TextMeshProUGUI enemyText; // Текст на панели бестиария
    [SerializeField] private GameObject talkButton; // Кнопка "Поговорить" на начальной панели
    [SerializeField] private GameObject abilitiesButton; // Кнопка "Способности" на начальной панели
    [SerializeField] private GameObject closeButton; // Кнопка "Закрыть" на начальной панели
    [SerializeField] private GameObject abilitiesTab; // Панель способностей
    [SerializeField] private GameObject unlockButton; // Кнопка разблокировки новой способности
    [SerializeField] private GameObject healingButton; // Кнопка сброса способностей (переименована в ResetButton)
    [SerializeField] private GameObject areaAttackButton; // Кнопка разблокировки (переименована в UnlockButton)
    [SerializeField] private GameObject abilitiesDialogueButton; // Кнопка "Узнать о новых способностях" на панели диалога
    [SerializeField] private GameObject enemiesDialogueButton; // Кнопка "Узнать о врагах" на панели диалога
    [SerializeField] private GameObject finishDialogueButton; // Кнопка "Закончить" на панели диалога
    [SerializeField] private GameObject nextButton; // Кнопка "Следующее" на панели бестиария
    [SerializeField] private GameObject detailButton; // Кнопка "Подробнее" на панели бестиария
    [SerializeField] private GameObject backButton; // Кнопка "Назад" на панели бестиария
    [SerializeField] private int[] killThresholds = { 1, 3 }; // Пороги: Лечение (1), Удар по области (3)
    [SerializeField] private string[] abilityNames = { "Лечение", "Удар по области" }; // Две способности

    // Данные о врагах
    [System.Serializable]
    private class EnemyData
    {
        public string name;
        public string description;
        public int hp;
        public int damage;
        public string features;
    }
    [SerializeField]
    private EnemyData[] enemies = new EnemyData[]
    {
        new EnemyData { name = "Скелет", description = "Оживший воин прошлого.", hp = 10, damage = 1, features = "Кажется слабым врагом, но не стоит терять бдительности. Группа таких воинов может победить даже самого сильного война" },
        new EnemyData { name = "Ночной сталкер", description = "Быстрый убийца.", hp = 20, damage = 3, features = "Высокая скорость. После смерти взрывается, нанося 5 единиц урона. Даже один такой противник может стать серьёзной угрозой." },
        new EnemyData { name = "Некромансер", description = "Призыватель.", hp = 50, damage = 1, features = "Способен призывать скелетов и ночных сталкеров. Сам по себе он не представляет опасности, но дай ему время - и он призовёт целую армию." }
    };
    private int currentEnemyIndex = 0;

    private int currentAbilityIndex = 0;

    private void Start()
    {
        if (dialoguePanelCanvasMentor != null)
        {
            dialoguePanelCanvasMentor.SetActive(false);
            if (talkButton != null) talkButton.SetActive(false);
            if (abilitiesButton != null) abilitiesButton.SetActive(false);
            if (closeButton != null) closeButton.SetActive(false);
            if (abilitiesTab != null) abilitiesTab.SetActive(false);
            if (unlockButton != null) unlockButton.SetActive(false);
            if (healingButton != null) healingButton.SetActive(false);
            if (areaAttackButton != null) areaAttackButton.SetActive(false);
            if (dialoguePanel != null) dialoguePanel.SetActive(false);
            if (abilitiesDialogueButton != null) abilitiesDialogueButton.SetActive(false);
            if (enemiesDialogueButton != null) enemiesDialogueButton.SetActive(false);
            if (finishDialogueButton != null) finishDialogueButton.SetActive(false);
            if (enemyPanel != null) enemyPanel.SetActive(false);
            if (nextButton != null) nextButton.SetActive(false);
            if (detailButton != null) detailButton.SetActive(false);
            if (backButton != null) backButton.SetActive(false);
        }
    }

    protected override void OnInteract()
    {
        Debug.Log("Mentor OnInteract: Interaction triggered with E key");
        ShowDialogueUI();
        SwitchToTalkTab();
    }

    private void UpdateDialogue()
    {
        int killCount = PlayerUpgrades.Instance.GetTotalEnemyKills();
        Debug.Log("Mentor UpdateDialogue: Displaying killCount: " + killCount);
        string message = $"Наставник: Привет, воин! Ты убил {killCount} врагов.\n";

        bool canUnlockNextAbility = currentAbilityIndex < killThresholds.Length && killCount >= killThresholds[currentAbilityIndex] && !Player.Instance.HasAbility(abilityNames[currentAbilityIndex]);

        if (abilitiesTab.activeSelf)
        {
            if (canUnlockNextAbility)
            {
                message += $"Ты можешь разблокировать: {abilityNames[currentAbilityIndex]}!\nНажми кнопку 'Разблокировать'.";
                areaAttackButton.SetActive(true); // Используем areaAttackButton как UnlockButton
            }
            else
            {
                areaAttackButton.SetActive(false);
            }

            if (!canUnlockNextAbility && currentAbilityIndex >= killThresholds.Length)
            {
                message += "Все способности разблокированы. Хочешь сбросить их?";
            }

            string infoText = "";
            if (currentAbilityIndex < killThresholds.Length)
            {
                int remainingKills = killThresholds[currentAbilityIndex] - killCount;
                infoText += $"Осталось убить: {Mathf.Max(0, remainingKills)} противников для следующей способности.\n";
            }
            infoText += $"Всего убито: {killCount} противников.\n";
            if (Player.Instance.HasAbility("Лечение"))
                infoText += "Разблокирована способность: Лечение\n";
            if (Player.Instance.HasAbility("Удар по области"))
                infoText += "Разблокирована способность: Удар по области\n";

            if (dialogueText1 != null)
            {
                dialogueText1.text = infoText.Trim();
            }
        }
        else if (talkButton.activeSelf)
        {
            message += "Выбери действие.";
        }

        if (dialogueText != null)
        {
            dialogueText.text = message;
        }
    }

    protected override void ShowDialogueUI()
    {
        base.ShowDialogueUI();
        if (dialoguePanelCanvasMentor != null)
        {
            dialoguePanelCanvasMentor.SetActive(true);
            if (talkButton != null) talkButton.SetActive(true);
            if (abilitiesButton != null) abilitiesButton.SetActive(true);
            if (closeButton != null) closeButton.SetActive(true);
            if (dialoguePanelMentor != null) dialoguePanelMentor.SetActive(true);
            SwitchToTalkTab();
            Debug.Log("Mentor ShowDialogueUI: Dialogue panel shown");
        }
    }

    protected override void HideDialogueUI()
    {
        base.HideDialogueUI();
        if (dialoguePanelCanvasMentor != null)
        {
            dialoguePanelCanvasMentor.SetActive(false);
            if (talkButton != null) talkButton.SetActive(false);
            if (abilitiesButton != null) abilitiesButton.SetActive(false);
            if (closeButton != null) closeButton.SetActive(false);
            if (abilitiesTab != null) abilitiesTab.SetActive(false);
            if (unlockButton != null) unlockButton.SetActive(false);
            if (healingButton != null) healingButton.SetActive(false);
            if (areaAttackButton != null) areaAttackButton.SetActive(false);
            if (dialoguePanel != null) dialoguePanel.SetActive(false);
            if (abilitiesDialogueButton != null) abilitiesDialogueButton.SetActive(false);
            if (enemiesDialogueButton != null) enemiesDialogueButton.SetActive(false);
            if (finishDialogueButton != null) finishDialogueButton.SetActive(false);
            if (enemyPanel != null) enemyPanel.SetActive(false);
            if (nextButton != null) nextButton.SetActive(false);
            if (detailButton != null) detailButton.SetActive(false);
            if (backButton != null) backButton.SetActive(false);
            Debug.Log("Mentor HideDialogueUI: Dialogue panel hidden");
        }
    }

    public void SwitchToTalkTab()
    {
        if (talkButton != null && abilitiesTab != null && dialoguePanelMentor != null)
        {
            talkButton.SetActive(true);
            abilitiesButton.SetActive(true);
            closeButton.SetActive(true);
            abilitiesTab.SetActive(false);
            if (dialogueText != null)
                dialogueText.text = "Здравствуй, Воин";
            Debug.Log("Mentor SwitchToTalkTab: Switched to talk tab");
        }
    }

    public void SwitchToAbilitiesTab()
    {
        if (talkButton != null && abilitiesTab != null && dialoguePanelMentor != null)
        {
            talkButton.SetActive(false);
            abilitiesButton.SetActive(false);
            closeButton.SetActive(false);
            abilitiesTab.SetActive(true);
            healingButton.SetActive(true); // Активируем ResetButton
            if (Player.Instance.HasAbility("Лечение") && Player.Instance.HasAbility("Удар по области"))
            {
                areaAttackButton.SetActive(false); // Скрываем UnlockButton, если все способности разблокированы
            }
            else
            {
                areaAttackButton.SetActive(true); // Показываем UnlockButton, если есть что разблокировать
            }
            UpdateDialogue();
            Debug.Log("Mentor SwitchToAbilitiesTab: Switched to abilities tab");
        }
    }

    public void StartDialogue()
    {
        if (dialoguePanel != null && dialoguePanelMentor != null)
        {
            dialoguePanelMentor.SetActive(false);
            dialoguePanel.SetActive(true);
            if (dialogueSubText != null)
                dialogueSubText.text = "Наставник: Выбери, что тебя интересует.";
            if (abilitiesDialogueButton != null) abilitiesDialogueButton.SetActive(true);
            if (enemiesDialogueButton != null) enemiesDialogueButton.SetActive(true);
            if (finishDialogueButton != null) finishDialogueButton.SetActive(true);
            Debug.Log("Mentor StartDialogue: Switched to dialogue panel");
        }
    }

    public void SwitchToAbilitiesFromDialogue()
    {
        if (dialogueSubText != null)
        {
            dialogueSubText.text = "Лечение восстанавливает 2 здоровья, Удар по области наносит 5 единиц урона по врагам вокруг.";
            Debug.Log("Mentor SwitchToAbilitiesFromDialogue: Updated dialogue text with abilities info");
        }
    }

    public void SwitchToEnemiesTab()
    {
        if (dialoguePanel != null && enemyPanel != null)
        {
            dialoguePanel.SetActive(false);
            enemyPanel.SetActive(true);
            UpdateEnemyText();
            if (nextButton != null) nextButton.SetActive(true);
            if (detailButton != null) detailButton.SetActive(true);
            if (backButton != null) backButton.SetActive(true);
            Debug.Log("Mentor SwitchToEnemiesTab: Switched to enemies panel");
        }
    }

    public void FinishDialogue()
    {
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
            SwitchToTalkTab();
        }
        Debug.Log("Mentor FinishDialogue: Dialogue closed");
    }

    public void CloseDialogue()
    {
        HideDialogueUI();
        Debug.Log("Mentor CloseDialogue: Dialogue closed");
    }

    public void UnlockAbility()
    {
        int killCount = PlayerUpgrades.Instance.GetTotalEnemyKills();
        Debug.Log("Mentor UnlockAbility: Checking unlock with killCount: " + killCount);
        if (currentAbilityIndex < killThresholds.Length && killCount >= killThresholds[currentAbilityIndex])
        {
            string abilityToUnlock = abilityNames[currentAbilityIndex];
            if (!Player.Instance.HasAbility(abilityToUnlock))
            {
                Player.Instance.UnlockAbility(abilityToUnlock);
                currentAbilityIndex++;
                UpdateDialogue();
                Debug.Log("Mentor UnlockAbility: Ability " + abilityToUnlock + " unlocked, new index: " + currentAbilityIndex);
            }
            else
            {
                Debug.LogWarning("Mentor UnlockAbility: Ability " + abilityToUnlock + " is already unlocked!");
            }
        }
        else
        {
            Debug.LogWarning("Mentor UnlockAbility: Not enough kills or no more abilities to unlock!");
        }
    }

    public void ResetAbilities()
    {
        Player.Instance.ResetAbilities(); // Вызываем метод сброса в Player
        currentAbilityIndex = 0; // Сбрасываем индекс текущей способности
        UpdateDialogue(); // Обновляем интерфейс
        Debug.Log("Mentor ResetAbilities: All abilities reset");
    }

    private void UpdateEnemyText()
    {
        if (currentEnemyIndex >= 0 && currentEnemyIndex < enemies.Length && enemyText != null)
        {
            EnemyData enemy = enemies[currentEnemyIndex];
            enemyText.text = $"{enemy.name}: {enemy.description}";
        }
    }

    public void NextEnemy()
    {
        currentEnemyIndex = (currentEnemyIndex + 1) % enemies.Length;
        UpdateEnemyText();
        Debug.Log("Mentor NextEnemy: Switched to enemy index " + currentEnemyIndex);
    }

    public void ShowEnemyDetails()
    {
        if (currentEnemyIndex >= 0 && currentEnemyIndex < enemies.Length && enemyText != null)
        {
            EnemyData enemy = enemies[currentEnemyIndex];
            enemyText.text = $"{enemy.name}: HP = {enemy.hp}, Урон = {enemy.damage}, Особенности = {enemy.features}";
        }
        Debug.Log("Mentor ShowEnemyDetails: Displayed details for enemy index " + currentEnemyIndex);
    }

    public void BackToDialogue()
    {
        if (enemyPanel != null && dialoguePanel != null)
        {
            enemyPanel.SetActive(false);
            dialoguePanel.SetActive(true);
            if (dialogueSubText != null)
                dialogueSubText.text = "Наставник: Выбери, что тебя интересует.";
            Debug.Log("Mentor BackToDialogue: Returned to dialogue panel");
        }
    }

    public void TriggerShowDialogueUI()
    {
        ShowDialogueUI();
    }

    public void TriggerHideDialogueUI()
    {
        HideDialogueUI();
    }
}