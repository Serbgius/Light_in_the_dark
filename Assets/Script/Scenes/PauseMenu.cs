using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenuUI;
    [SerializeField] private GameObject settingsMenuUI;
    public bool isPaused = false; // Сделали публичной для доступа из других скриптов

    private void Awake()
    {
        // Убедимся, что меню изначально выключено
        if (pauseMenuUI != null && pauseMenuUI.activeSelf)
        {
            pauseMenuUI.SetActive(false);
            Debug.Log("Pause menu forcibly deactivated on Awake");
        }
        if (settingsMenuUI != null && settingsMenuUI.activeSelf)
        {
            settingsMenuUI.SetActive(false);
            Debug.Log("Settings menu forcibly deactivated on Awake");
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("Escape key pressed");
            TogglePause();
        }
    }

    private void TogglePause()
    {
        isPaused = !isPaused;
        Debug.Log("TogglePause called, isPaused: " + isPaused);
        if (isPaused)
        {
            ActivateMenu();
        }
        else
        {
            DeactivateMenu();
        }
    }

    private void ActivateMenu()
    {
        if (pauseMenuUI != null)
        {
            Time.timeScale = 0f;
            pauseMenuUI.SetActive(true);
            Debug.Log("Menu activated, Time.scale: " + Time.timeScale);
        }
    }

    private void DeactivateMenu()
    {
        if (pauseMenuUI != null)
        {
            Time.timeScale = 1f;
            pauseMenuUI.SetActive(false);
            if (settingsMenuUI != null)
            {
                settingsMenuUI.SetActive(false);
            }
            Debug.Log("Menu deactivated, Time.scale: " + Time.timeScale);
        }
    }

    public void OpenSettings()
    {
        if (pauseMenuUI != null && settingsMenuUI != null)
        {
            pauseMenuUI.SetActive(false);
            settingsMenuUI.SetActive(true);
            Debug.Log("Settings menu opened");
        }
    }

    public void BackToPause()
    {
        if (settingsMenuUI != null && pauseMenuUI != null)
        {
            settingsMenuUI.SetActive(false);
            pauseMenuUI.SetActive(true);
            Debug.Log("Back to pause menu");
        }
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        if (Player.Instance != null)
        {
            Destroy(Player.Instance.gameObject); // Уничтожаем персонажа перед возвращением
            Debug.Log("Player destroyed before returning to Main Menu");
        }
        SceneManager.LoadScene("Menu"); // Замени на имя твоей сцены главного меню
        Debug.Log("Returning to Main Menu");
    }

    private void OnDestroy()
    {
        // Ничего не делаем, так как InputActions больше не используется
    }
}