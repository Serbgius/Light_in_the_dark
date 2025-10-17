using UnityEngine;

public class PlayerUpgrades : MonoBehaviour
{
    public static PlayerUpgrades Instance { get; private set; }

    private int totalLightParticles = 0; // Общее количество собранных частичек
    public int healthUpgradeCost = 5; // Стоимость улучшения здоровья
    public int damageUpgradeCost = 3; // Стоимость улучшения урона
    private int totalEnemyKills = 0; // Общее количество убитых врагов

    public Sword playerSword; // Ссылка на меч игрока
    private const string SOULS_KEY = "PlayerSouls_1";
    private const string HEALTH_UPGRADE_COST_KEY = "HealthUpgradeCost_1";
    private const string DAMAGE_UPGRADE_COST_KEY = "DamageUpgradeCost_1";
    private const string MAX_HEALTH_KEY = "MaxHealth_1";
    private const string DAMAGE_AMOUNT_KEY = "DamageAmount_1";
    private const string TOTAL_KILLS_KEY = "TotalEnemyKills_1";
    private const int MIN_HEALTH = 10;

    public int tempTotalLightParticles;
    public int tempHealthUpgradeCost;
    public int tempDamageUpgradeCost;
    public int tempMaxHealth;
    public int tempDamageAmount;
    public int tempTotalEnemyKills;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("PlayerUpgrades Awake: Instance created");
        }
    }

    private void Start()
    {
        playerSword = Player.Instance.GetComponentInChildren<Sword>();
        if (playerSword == null)
        {
            Debug.LogError("PlayerUpgrades Start: Sword component not found!");
        }
        LoadProgress();
        ResetTempValues();
        Debug.Log("PlayerUpgrades Start: Initial totalEnemyKills: " + totalEnemyKills);
    }

    public void AddLightParticle(int value)
    {
        totalLightParticles += value;
        tempTotalLightParticles = totalLightParticles;
        Debug.Log($"PlayerUpgrades AddLightParticle: Added {value}, Total: {totalLightParticles}");
        SaveProgress();
    }

    public void AddKill(int value = 1)
    {
        totalEnemyKills += value;
        tempTotalEnemyKills = totalEnemyKills;
        Debug.Log($"PlayerUpgrades AddKill: Added {value}, Total kills: {totalEnemyKills}");
        SaveProgress();
    }

    public bool UpgradeHealth()
    {
        if (tempTotalLightParticles >= tempHealthUpgradeCost)
        {
            tempTotalLightParticles -= tempHealthUpgradeCost;
            tempMaxHealth += 10;
            tempHealthUpgradeCost += 2;
            Debug.Log($"PlayerUpgrades UpgradeHealth: New max health: {tempMaxHealth}, Remaining particles: {tempTotalLightParticles}");
            return true;
        }
        Debug.LogWarning($"PlayerUpgrades UpgradeHealth: Not enough particles. Needed: {tempHealthUpgradeCost}, Have: {tempTotalLightParticles}");
        return false;
    }

    public bool UpgradeDamage()
    {
        if (tempTotalLightParticles >= tempDamageUpgradeCost)
        {
            if (playerSword == null)
            {
                Debug.LogWarning("PlayerUpgrades UpgradeDamage: Sword not found!");
                return false;
            }
            tempTotalLightParticles -= tempDamageUpgradeCost;
            tempDamageAmount += 1;
            tempDamageUpgradeCost += 1;
            Debug.Log($"PlayerUpgrades UpgradeDamage: New damage: {tempDamageAmount}, Remaining particles: {tempTotalLightParticles}");
            return true;
        }
        Debug.LogWarning($"PlayerUpgrades UpgradeDamage: Not enough particles. Needed: {tempDamageUpgradeCost}, Have: {tempTotalLightParticles}");
        return false;
    }

    public void ApplyUpgrades()
    {
        totalLightParticles = tempTotalLightParticles;
        healthUpgradeCost = tempHealthUpgradeCost;
        damageUpgradeCost = tempDamageUpgradeCost;
        totalEnemyKills = tempTotalEnemyKills;
        Player.Instance.MaxHealth = tempMaxHealth;
        Player.Instance._currentHealth = Player.Instance.MaxHealth;
        if (playerSword != null)
        {
            playerSword._damageAmount = tempDamageAmount;
        }
        SaveProgress();
        Debug.Log("PlayerUpgrades ApplyUpgrades: Upgrades applied, totalEnemyKills: " + totalEnemyKills);
    }

    public void ResetTempValues()
    {
        tempTotalLightParticles = totalLightParticles;
        tempHealthUpgradeCost = healthUpgradeCost;
        tempDamageUpgradeCost = damageUpgradeCost;
        tempTotalEnemyKills = totalEnemyKills;
        tempMaxHealth = Player.Instance.MaxHealth;
        tempDamageAmount = playerSword != null ? playerSword._damageAmount : 1;
        Debug.Log("PlayerUpgrades ResetTempValues: totalEnemyKills reset to " + totalEnemyKills);
    }

    public int GetTotalLightParticles()
    {
        return totalLightParticles;
    }

    public int GetTempTotalLightParticles()
    {
        return tempTotalLightParticles;
    }

    public int GetTempHealthUpgradeCost()
    {
        return tempHealthUpgradeCost;
    }

    public int GetTempDamageUpgradeCost()
    {
        return tempDamageUpgradeCost;
    }

    public int GetTotalEnemyKills()
    {
        return totalEnemyKills;
    }

    public int GetTempTotalEnemyKills()
    {
        return tempTotalEnemyKills;
    }

    public void SaveProgress()
    {
        PlayerPrefs.SetInt(SOULS_KEY, totalLightParticles);
        PlayerPrefs.SetInt(HEALTH_UPGRADE_COST_KEY, healthUpgradeCost);
        PlayerPrefs.SetInt(DAMAGE_UPGRADE_COST_KEY, damageUpgradeCost);
        PlayerPrefs.SetInt(TOTAL_KILLS_KEY, totalEnemyKills);
        Debug.Log("PlayerUpgrades SaveProgress: Saving totalEnemyKills: " + totalEnemyKills);
        if (Player.Instance != null)
        {
            PlayerPrefs.SetInt(MAX_HEALTH_KEY, Player.Instance.MaxHealth);
            Debug.Log($"PlayerUpgrades SaveProgress: Saving MaxHealth: {Player.Instance.MaxHealth}");
        }
        if (playerSword != null)
        {
            PlayerPrefs.SetInt(DAMAGE_AMOUNT_KEY, playerSword._damageAmount);
        }
        PlayerPrefs.Save();
        Debug.Log($"PlayerUpgrades SaveProgress: Saved to PlayerPrefs, TotalKills={PlayerPrefs.GetInt(TOTAL_KILLS_KEY)}");
    }

    private void LoadProgress()
    {
        if (Player.Instance == null)
        {
            Debug.LogError("PlayerUpgrades LoadProgress: Player.Instance is null!");
            return;
        }
        if (PlayerPrefs.HasKey(SOULS_KEY))
        {
            totalLightParticles = PlayerPrefs.GetInt(SOULS_KEY);
            healthUpgradeCost = PlayerPrefs.GetInt(HEALTH_UPGRADE_COST_KEY);
            damageUpgradeCost = PlayerPrefs.GetInt(DAMAGE_UPGRADE_COST_KEY);
            totalEnemyKills = PlayerPrefs.GetInt(TOTAL_KILLS_KEY);
            int loadedMaxHealth = PlayerPrefs.GetInt(MAX_HEALTH_KEY);
            Player.Instance.MaxHealth = Mathf.Max(MIN_HEALTH, loadedMaxHealth);
            Player.Instance._currentHealth = Player.Instance.MaxHealth;
            if (playerSword != null && PlayerPrefs.HasKey(DAMAGE_AMOUNT_KEY))
            {
                playerSword._damageAmount = PlayerPrefs.GetInt(DAMAGE_AMOUNT_KEY);
            }
            Debug.Log($"PlayerUpgrades LoadProgress: Loaded totalEnemyKills: {totalEnemyKills} from PlayerPrefs");
        }
        else
        {
            totalLightParticles = 0;
            healthUpgradeCost = 5;
            damageUpgradeCost = 3;
            totalEnemyKills = 0;
            Player.Instance.MaxHealth = MIN_HEALTH;
            Player.Instance._currentHealth = Player.Instance.MaxHealth;
            if (playerSword != null)
            {
                playerSword._damageAmount = 1;
            }
            Debug.Log("PlayerUpgrades LoadProgress: No save data, starting with defaults, totalEnemyKills: 0");
        }
    }

    private void OnApplicationQuit()
    {
        SaveProgress();
        Debug.Log("PlayerUpgrades OnApplicationQuit: Progress saved on exit");
    }
}