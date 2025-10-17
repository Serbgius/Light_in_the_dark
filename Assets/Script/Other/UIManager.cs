using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI soulsText; // Текст для количества душ
    [SerializeField] private TextMeshProUGUI enemiesText; // Текст для количества врагов
    [SerializeField] private TextMeshProUGUI enemiesKilledText; // Текст для убитых врагов
    [SerializeField] private TextMeshProUGUI healthText; // Текст для здоровья
    [SerializeField] private Image healthIcon; // Спрайт сердечка
    [SerializeField] private Image soulsIcon; // Спрайт для душ
    [SerializeField] private Image enemiesIcon; // Спрайт для врагов
    [SerializeField] private Image manaBar; // Полоса маны (Image вместо Slider)
    [SerializeField] private TextMeshProUGUI manaText; // Текст маны

    private Canvas uiCanvas; // Ссылка на канвас

    private void Awake()
    {
        uiCanvas = GetComponent<Canvas>();
        if (uiCanvas == null)
        {
            Debug.LogError("UIManager: Canvas component not found on this GameObject!");
        }
    }

    private void Start()
    {
        if (soulsText == null || enemiesText == null || healthText == null || enemiesKilledText == null || manaText == null)
        {
            Debug.LogError("UIManager: One or more UI Text elements (soulsText, enemiesText, healthText, enemiesKilledText, manaText) are not assigned in Inspector!");
        }
        if (healthIcon == null || soulsIcon == null || enemiesIcon == null || manaBar == null)
        {
            Debug.LogError("UIManager: One or more UI Icons or elements (healthIcon, soulsIcon, enemiesIcon, manaBar) are not assigned in Inspector!");
        }

        // Подписываемся на события
        if (Player.Instance != null)
        {
            Player.Instance.OnMaxHealthChanged += Player_OnMaxHealthChanged;
            Player.Instance.OnPlayerTakeHit += Player_OnPlayerTakeHit;
        }
        else
        {
            Debug.LogError("UIManager: Player.Instance is null in Start!");
        }

        UpdateUIElements();
        UpdateCanvasVisibility();
    }

    private void OnDestroy()
    {
        // Отписываемся от событий, чтобы избежать утечек
        if (Player.Instance != null)
        {
            Player.Instance.OnMaxHealthChanged -= Player_OnMaxHealthChanged;
            Player.Instance.OnPlayerTakeHit -= Player_OnPlayerTakeHit;
        }
    }

    private void Update()
    {
        UpdateUIElements();
        UpdateCanvasVisibility();
    }

    private void UpdateUIElements()
    {
        // Обновляем души
        if (PlayerUpgrades.Instance != null)
        {
            soulsText.text = $" {PlayerUpgrades.Instance.GetTempTotalLightParticles()}";
        }
        else
        {
            soulsText.text = " 0";
            Debug.LogWarning("UIManager: PlayerUpgrades.Instance is null!");
        }

        // Обновляем убитых врагов
        if (LevelManager.Instance != null)
        {
            enemiesKilledText.text = $" {LevelManager.Instance.EnemiesKilledOnLevel}/10";
        }
        else
        {
            enemiesKilledText.text = " 0";
            Debug.LogWarning("UIManager: LevelManager.Instance is null!");
        }

        // Обновляем здоровье
        if (Player.Instance != null)
        {
            healthText.text = $" {Player.Instance.CurrentHealth}/{Player.Instance.MaxHealth}"; // Отображаем текущий и максимальный HP
            Debug.Log($"UIManager: Updating health - CurrentHealth={Player.Instance.CurrentHealth}, MaxHealth={Player.Instance.MaxHealth}");
        }
        else
        {
            healthText.text = " 0/0";
            Debug.LogWarning("UIManager: Player.Instance is null!");
        }

        // Обновляем ману
        if (Player.Instance != null)
        {
            manaText.text = $" {(int)Player.Instance.CurrentMana}/{Player.Instance.MaxMana}"; // Отображение текущей и максимальной маны
            manaBar.fillAmount = Player.Instance.CurrentMana / Player.Instance.MaxMana; // Обновление заполнения изображения маны
        }
        else
        {
            manaText.text = " 0/0";
            manaBar.fillAmount = 0f;
            Debug.LogWarning("UIManager: Player.Instance is null!");
        }
    }

    private void UpdateCanvasVisibility()
    {
        if (LevelManager.Instance != null)
        {
            uiCanvas.enabled = !LevelManager.Instance.IsInHub; // Отключаем канвас в хабе
        }
        else
        {
            uiCanvas.enabled = false;
            Debug.LogWarning("UIManager: LevelManager.Instance is null!");
        }
    }

    private void Player_OnMaxHealthChanged(object sender, int newMaxHealth)
    {
        Debug.Log($"UIManager: MaxHealth changed to {newMaxHealth}");
        UpdateUIElements(); // Обновляем UI при изменении максимального здоровья
    }

    private void Player_OnPlayerTakeHit(object sender, System.EventArgs e)
    {
        UpdateUIElements(); // Обновляем UI при получении урона
    }
}