using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public event System.EventHandler<int> OnKillCountChanged;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        Debug.Log("GameManager Awake: Instance initialized");
    }

    public void AddKill()
    {
        if (PlayerUpgrades.Instance != null)
        {
            PlayerUpgrades.Instance.AddKill();
            int killCount = PlayerUpgrades.Instance.GetTotalEnemyKills();
            Debug.Log("GameManager AddKill: Delegated to PlayerUpgrades, totalEnemyKills: " + killCount);
            OnKillCountChanged?.Invoke(this, killCount);
        }
        else
        {
            Debug.LogError("GameManager AddKill: PlayerUpgrades.Instance is null!");
        }
    }

    public int GetKillCount()
    {
        if (PlayerUpgrades.Instance != null)
        {
            int killCount = PlayerUpgrades.Instance.GetTotalEnemyKills();
            Debug.Log("GameManager GetKillCount: Returning killCount from PlayerUpgrades: " + killCount);
            return killCount;
        }
        Debug.LogWarning("GameManager GetKillCount: PlayerUpgrades.Instance is null, returning 0");
        return 0;
    }
}