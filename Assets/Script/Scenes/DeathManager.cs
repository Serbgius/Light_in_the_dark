using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DeathManager : MonoBehaviour
{
    [SerializeField] private GameObject deathScreen;
    [SerializeField] private Button respawnButton;

    void Start()
    {
        if (deathScreen == null || respawnButton == null)
        {
            Debug.LogError("DeathScreen or RespawnButton not assigned!");
            return;
        }
        deathScreen.SetActive(false);
        respawnButton.onClick.AddListener(ReloadScene);
    }

    public void ShowDeathScreen()
    {
        Time.timeScale = 0f; // Пауза игры
        deathScreen.SetActive(true);
    }

    private void ReloadScene()
    {
        Time.timeScale = 1f; // Снимаем паузу перед перезагрузкой
        // Уничтожаем текущий объект Player
        if (Player.Instance != null)
        {
            Destroy(Player.Instance.gameObject);
        }
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}