using UnityEngine;
using System.Collections.Generic;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [SerializeField] private Transform[] levelSpawnPoints; // Точки спавна для уровней
    [SerializeField] private GameObject[] levels; // Уровни для деактивации
    [SerializeField] private Transform hubSpawnPoint; // Точка спавна в хабе
    private bool isInHub = true;
    public bool IsInHub => isInHub; // Публичное свойство для доступа к isInHub
    private List<int> availableLevels;
    private int currentLevelIndex = -1;
    public EnemySpawner currentSpawner { get; private set; } // Сделаем currentSpawner публичным свойством
    private PortalToLevel currentPortal; // Текущий портал уровня
    private int enemiesKilledOnLevel = 0; // Счётчик убитых врагов на уровне
    public int EnemiesKilledOnLevel => enemiesKilledOnLevel; // Публичное свойство для доступа к счётчику

    // Добавляем поддержку фоновых звуков и барда
    [SerializeField] private AudioClip hubBackgroundMusic;
    [SerializeField] private AudioClip dungeonBackgroundMusic;
    [SerializeField] private AudioClip bardSong; // Песня барда
    private AudioSource backgroundAudioSource; // Для фоновой музыки
    private AudioSource bardAudioSource; // Для песни барда
    private float transitionDuration = 0.5f; // Длительность плавного переключения
    public bool isBardPlaying = false; // Флаг для отслеживания состояния барда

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
        }

        // Инициализация AudioSource для фоновой музыки
        backgroundAudioSource = gameObject.AddComponent<AudioSource>();
        backgroundAudioSource.loop = true;
        backgroundAudioSource.playOnAwake = false;

        // Инициализация AudioSource для барда
        bardAudioSource = gameObject.AddComponent<AudioSource>();
        bardAudioSource.loop = true;
        bardAudioSource.playOnAwake = false;
    }

    private void Start()
    {
        availableLevels = new List<int>();
        for (int i = 0; i < levelSpawnPoints.Length; i++)
        {
            availableLevels.Add(i);
        }
        foreach (var level in levels)
        {
            if (level != null)
            {
                level.SetActive(false);
            }
        }
        Debug.Log("LevelManager Start: Initialized with " + availableLevels.Count + " levels, list: " + string.Join(", ", availableLevels));

        // Запускаем звук для начальной сцены (хаб)
        UpdateBackgroundMusic();
    }

    public void TeleportPlayer(Collider2D playerCollider, bool isHubPortal)
    {
        Player player = playerCollider.GetComponent<Player>();
        if (player == null) return;

        Debug.Log("LevelManager Teleport - isHubPortal: " + isHubPortal + ", isInHub: " + isInHub + ", availableLevels.Count: " + availableLevels.Count + ", currentLevelIndex: " + currentLevelIndex);

        // Деактивируем текущий уровень, если он есть
        if (currentLevelIndex >= 0 && currentLevelIndex < levels.Length && levels[currentLevelIndex] != null)
        {
            levels[currentLevelIndex].SetActive(false);
            if (currentSpawner != null)
            {
                currentSpawner.ResetSpawner();
                currentSpawner = null;
            }
            if (currentPortal != null)
            {
                currentPortal.DeactivatePortal();
                currentPortal = null;
            }
            Debug.Log("LevelManager Deactivated level " + currentLevelIndex);
        }

        if (isHubPortal)
        {
            if (availableLevels.Count > 0)
            {
                currentLevelIndex = availableLevels[Random.Range(0, availableLevels.Count)];
                if (currentLevelIndex >= 0 && currentLevelIndex < levels.Length && levels[currentLevelIndex] != null)
                {
                    levels[currentLevelIndex].SetActive(true);
                    playerCollider.transform.position = levelSpawnPoints[currentLevelIndex].position;
                    isInHub = false;
                    enemiesKilledOnLevel = 0; // Сбрасываем счётчик при входе на новый уровень

                    // Находим спавнер и портал на уровне
                    currentSpawner = levels[currentLevelIndex].GetComponentInChildren<EnemySpawner>();
                    currentPortal = levels[currentLevelIndex].GetComponentInChildren<PortalToLevel>();
                    if (currentSpawner != null && currentPortal != null)
                    {
                        currentPortal.DeactivatePortal();
                        Debug.Log("LevelManager Teleported to level " + currentLevelIndex + ", spawner and portal found, portal deactivated.");
                    }
                    else
                    {
                        Debug.LogWarning("LevelManager: Spawner or Portal not found on level " + currentLevelIndex);
                    }

                    // Обновляем музыку для данжа
                    if (isBardPlaying)
                    {
                        StopBardSong();
                    }
                    StartCoroutine(FadeAndSwitchMusic(dungeonBackgroundMusic, backgroundAudioSource));
                }
            }
            else
            {
                playerCollider.transform.position = hubSpawnPoint.position;
                isInHub = true;
                currentLevelIndex = -1;
                enemiesKilledOnLevel = 0;
                availableLevels.Clear();
                for (int i = 0; i < levelSpawnPoints.Length; i++)
                {
                    availableLevels.Add(i);
                }
                Debug.Log("LevelManager No levels left, returned to hub and reset levels, new list: " + string.Join(", ", availableLevels));
                StartCoroutine(FadeAndSwitchMusic(hubBackgroundMusic, backgroundAudioSource));
            }
        }
        else
        {
            if (availableLevels.Contains(currentLevelIndex))
            {
                availableLevels.Remove(currentLevelIndex);
                Debug.Log("LevelManager Removed level " + currentLevelIndex + ", remaining levels: " + availableLevels.Count);
            }

            if (availableLevels.Count > 0)
            {
                currentLevelIndex = availableLevels[Random.Range(0, availableLevels.Count)];
                if (currentLevelIndex >= 0 && currentLevelIndex < levels.Length && levels[currentLevelIndex] != null)
                {
                    levels[currentLevelIndex].SetActive(true);
                    playerCollider.transform.position = levelSpawnPoints[currentLevelIndex].position;
                    enemiesKilledOnLevel = 0;

                    currentSpawner = levels[currentLevelIndex].GetComponentInChildren<EnemySpawner>();
                    currentPortal = levels[currentLevelIndex].GetComponentInChildren<PortalToLevel>();
                    if (currentSpawner != null && currentPortal != null)
                    {
                        currentPortal.DeactivatePortal();
                        Debug.Log("LevelManager Teleported to level " + currentLevelIndex + ", spawner and portal found, portal deactivated.");
                    }
                    else
                    {
                        Debug.LogWarning("LevelManager: Spawner or Portal not found on level " + currentLevelIndex);
                    }
                }
            }
            else
            {
                playerCollider.transform.position = hubSpawnPoint.position;
                currentLevelIndex = -1;
                isInHub = true;
                enemiesKilledOnLevel = 0;
                availableLevels.Clear();
                for (int i = 0; i < levelSpawnPoints.Length; i++)
                {
                    availableLevels.Add(i);
                }
                Debug.Log("LevelManager All levels completed, returned to hub and reset levels, new list: " + string.Join(", ", availableLevels));
                StartCoroutine(FadeAndSwitchMusic(hubBackgroundMusic, backgroundAudioSource));
            }
        }
    }

    public void OnEnemyDefeated(GameObject enemy)
    {
        Debug.Log("LevelManager: OnEnemyDefeated called for " + enemy.name);
        if (currentSpawner != null)
        {
            currentSpawner.EnemyDefeated(enemy);
            enemiesKilledOnLevel++;
            GameManager.Instance.AddKill();
            Debug.Log("LevelManager: Enemies killed on this level: " + enemiesKilledOnLevel);
            if (currentSpawner.EnemiesRemaining <= 0 && currentPortal != null)
            {
                currentPortal.ActivatePortal();
                Debug.Log("LevelManager: All enemies defeated, portal activated.");
            }
        }
        else
        {
            Debug.LogWarning("LevelManager: currentSpawner is null in OnEnemyDefeated");
        }
    }

    private void UpdateBackgroundMusic()
    {
        if (!isBardPlaying)
        {
            AudioClip targetClip = isInHub ? hubBackgroundMusic : dungeonBackgroundMusic;
            if (targetClip != null && backgroundAudioSource.clip != targetClip)
            {
                StartCoroutine(FadeAndSwitchMusic(targetClip, backgroundAudioSource));
            }
        }
    }

    public void PlayBardSong()
    {
        if (bardSong != null && !isBardPlaying)
        {
            isBardPlaying = true;
            StartCoroutine(FadeAndSwitchMusic(bardSong, bardAudioSource));
            if (backgroundAudioSource.isPlaying)
            {
                StartCoroutine(FadeOutBackgroundMusic());
            }
        }
    }

    public void StopBardSong()
    {
        if (isBardPlaying && bardAudioSource.isPlaying)
        {
            StartCoroutine(FadeOutAndResumeBackground());
        }
    }

    private System.Collections.IEnumerator FadeAndSwitchMusic(AudioClip newClip, AudioSource targetAudioSource)
    {
        float elapsedTime = 0f;
        float startVolume = targetAudioSource.volume;

        while (elapsedTime < transitionDuration)
        {
            elapsedTime += Time.deltaTime;
            targetAudioSource.volume = Mathf.Lerp(startVolume, 0f, elapsedTime / transitionDuration);
            yield return null;
        }

        targetAudioSource.clip = newClip;
        targetAudioSource.Play();
        targetAudioSource.volume = 0f;

        elapsedTime = 0f;
        while (elapsedTime < transitionDuration)
        {
            elapsedTime += Time.deltaTime;
            targetAudioSource.volume = Mathf.Lerp(0f, 0.2f, elapsedTime / transitionDuration);
            yield return null;
        }

        targetAudioSource.volume = 0.2f;
    }

    private System.Collections.IEnumerator FadeOutBackgroundMusic()
    {
        float elapsedTime = 0f;
        float startVolume = backgroundAudioSource.volume;

        while (elapsedTime < transitionDuration)
        {
            elapsedTime += Time.deltaTime;
            backgroundAudioSource.volume = Mathf.Lerp(startVolume, 0f, elapsedTime / transitionDuration);
            yield return null;
        }

        backgroundAudioSource.Stop();
        backgroundAudioSource.volume = startVolume;
    }

    private System.Collections.IEnumerator FadeOutAndResumeBackground()
    {
        float elapsedTime = 0f;
        float startVolume = bardAudioSource.volume;

        while (elapsedTime < transitionDuration)
        {
            elapsedTime += Time.deltaTime;
            bardAudioSource.volume = Mathf.Lerp(startVolume, 0f, elapsedTime / transitionDuration);
            yield return null;
        }

        bardAudioSource.Stop();
        bardAudioSource.volume = startVolume;

        float remainingTime = bardAudioSource.clip != null ? bardAudioSource.clip.length - bardAudioSource.time : 0f;
        if (remainingTime > 0)
        {
            yield return new WaitForSeconds(remainingTime);
        }

        isBardPlaying = false;
        UpdateBackgroundMusic();
    }

    public void SetVolume(float volume)
    {
        backgroundAudioSource.volume = Mathf.Clamp01(volume);
        bardAudioSource.volume = Mathf.Clamp01(volume);
    }
}