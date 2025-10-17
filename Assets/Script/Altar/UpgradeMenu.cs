using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeMenu : MonoBehaviour
{
    [SerializeField] private TMP_Text soulsText;
    [SerializeField] private TMP_Text healthLevelText; // Текст для уровня здоровья
    [SerializeField] private TMP_Text damageLevelText; // Текст для уровня урона
    [SerializeField] private Button healthPlusButton;
    [SerializeField] private Button healthMinusButton;
    [SerializeField] private Button damagePlusButton;
    [SerializeField] private Button damageMinusButton;
    [SerializeField] private Button saveButton;
    [SerializeField] private Button exitButton;

    private int tempHealthUpgradeCount = 0;
    private int tempDamageUpgradeCount = 0;
    private const int MIN_HEALTH = 10; // Минимальное значение здоровья

    private void Start()
    {
        UpdateSoulsText();

        healthPlusButton.onClick.AddListener(() => AttemptUpgradeHealth());
        healthMinusButton.onClick.AddListener(() => UndoHealthUpgrade());
        damagePlusButton.onClick.AddListener(() => AttemptUpgradeDamage());
        damageMinusButton.onClick.AddListener(() => UndoDamageUpgrade());
        saveButton.onClick.AddListener(SaveUpgrades);
        exitButton.onClick.AddListener(ExitMenu);

        gameObject.SetActive(false); // Убедимся, что меню неактивно по умолчанию
    }

    private void OnEnable()
    {
        // Обновляем текст при открытии меню
        UpdateSoulsText();
        UpdateLevelTexts();
        if (PlayerUpgrades.Instance != null)
        {
            PlayerUpgrades.Instance.ResetTempValues(); // Сбрасываем временные значения при открытии
            // Синхронизируем tempHealthUpgradeCount и tempDamageUpgradeCount с текущими значениями
            tempHealthUpgradeCount = (PlayerUpgrades.Instance.tempMaxHealth - MIN_HEALTH) / 10;
            tempDamageUpgradeCount = PlayerUpgrades.Instance.tempDamageAmount;
        }
        else
        {
            Debug.LogWarning("PlayerUpgrades.Instance is null in OnEnable!");
        }
    }

    private void UpdateSoulsText()
    {
        if (soulsText != null)
        {
            if (PlayerUpgrades.Instance != null)
            {
                soulsText.text = $"души: {PlayerUpgrades.Instance.GetTempTotalLightParticles()}";
            }
            else
            {
                soulsText.text = "души: N/A"; // Временный текст, пока PlayerUpgrades не инициализирован
                Debug.LogWarning("PlayerUpgrades.Instance is null in UpdateSoulsText!");
            }
        }
    }

    private void UpdateLevelTexts()
    {
        if (healthLevelText != null && PlayerUpgrades.Instance != null)
        {
            int healthLevel = (PlayerUpgrades.Instance.tempMaxHealth - MIN_HEALTH) / 10; // Текущий уровень здоровья
            int healthCost = PlayerUpgrades.Instance.tempHealthUpgradeCost; // Актуальная стоимость
            healthLevelText.text = $"Ур.: {healthLevel} ({healthCost})";
        }

        if (damageLevelText != null && PlayerUpgrades.Instance != null)
        {
            int damageLevel = PlayerUpgrades.Instance.tempDamageAmount; // Текущий уровень урона
            int damageCost = PlayerUpgrades.Instance.tempDamageUpgradeCost; // Актуальная стоимость
            damageLevelText.text = $"Ур.: {damageLevel} ({damageCost})";
        }
    }

    private void AttemptUpgradeHealth()
    {
        if (PlayerUpgrades.Instance != null && PlayerUpgrades.Instance.UpgradeHealth())
        {
            tempHealthUpgradeCount++;
            UpdateSoulsText();
            UpdateLevelTexts();
        }
    }

    private void UndoHealthUpgrade()
    {
        if (tempHealthUpgradeCount > 0)
        {
            // Откат улучшения
            int newMaxHealth = PlayerUpgrades.Instance.tempMaxHealth - 10;
            if (newMaxHealth >= MIN_HEALTH)
            {
                PlayerUpgrades.Instance.tempMaxHealth = newMaxHealth;
                PlayerUpgrades.Instance.tempTotalLightParticles += PlayerUpgrades.Instance.tempHealthUpgradeCost - 2; // Возвращаем души
                PlayerUpgrades.Instance.tempHealthUpgradeCost -= 2; // Откатываем стоимость
                tempHealthUpgradeCount--;
                UpdateSoulsText();
                UpdateLevelTexts();
            }
            else
            {
                Debug.LogWarning("Cannot undo health upgrade: MaxHealth would fall below minimum value (10)");
            }
        }
    }

    private void AttemptUpgradeDamage()
    {
        if (PlayerUpgrades.Instance != null && PlayerUpgrades.Instance.UpgradeDamage())
        {
            tempDamageUpgradeCount++;
            UpdateSoulsText();
            UpdateLevelTexts();
        }
    }

    private void UndoDamageUpgrade()
    {
        if (tempDamageUpgradeCount > 0 && PlayerUpgrades.Instance != null && PlayerUpgrades.Instance.playerSword != null)
        {
            // Откат улучшения
            PlayerUpgrades.Instance.tempDamageAmount -= 1;
            PlayerUpgrades.Instance.tempTotalLightParticles += PlayerUpgrades.Instance.tempDamageUpgradeCost - 1; // Возвращаем души
            PlayerUpgrades.Instance.tempDamageUpgradeCost -= 1; // Откатываем стоимость
            tempDamageUpgradeCount--;
            UpdateSoulsText();
            UpdateLevelTexts();
        }
    }

    private void SaveUpgrades()
    {
        // Применяем изменения и сохраняем прогресс
        if (PlayerUpgrades.Instance != null)
        {
            PlayerUpgrades.Instance.ApplyUpgrades();
            // После сохранения синхронизируем счётчики
            tempHealthUpgradeCount = (PlayerUpgrades.Instance.tempMaxHealth - MIN_HEALTH) / 10;
            tempDamageUpgradeCount = PlayerUpgrades.Instance.tempDamageAmount;
        }
        UpdateLevelTexts();
        Debug.Log("Upgrades saved!");
    }

    private void ExitMenu()
    {
        // Откатываем все изменения
        if (PlayerUpgrades.Instance != null)
        {
            PlayerUpgrades.Instance.ResetTempValues();
            // После отката синхронизируем счётчики
            tempHealthUpgradeCount = (PlayerUpgrades.Instance.tempMaxHealth - MIN_HEALTH) / 10;
            tempDamageUpgradeCount = PlayerUpgrades.Instance.tempDamageAmount;
        }
        UpdateLevelTexts();
        gameObject.SetActive(false);
    }
}