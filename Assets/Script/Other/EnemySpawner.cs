using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject nightStalkerPrefab; // Префаб Night Stalker
    [SerializeField] private GameObject skeletonPrefab; // Префаб скелета
    [SerializeField] private int maxEnemiesToSpawn = 10; // Максимальное количество спавнов
    [SerializeField] private float spawnRadius = 10f; // Радиус спавна
    [SerializeField] private float spawnIntervalMin = 2f; // Минимальный интервал спавна
    [SerializeField] private float spawnIntervalMax = 5f; // Максимальный интервал спавна

    private List<GameObject> activeEnemies = new List<GameObject>(); // Список активных врагов
    private float nextSpawnTime; // Время следующего спавна
    private bool canSpawn = true; // Флаг для разрешения спавна
    private int enemiesSpawned = 0; // Счётчик спавненных врагов
    private bool isSpawningLocked = false; // Флаг для блокировки спавна в текущем кадре

    public int EnemiesToDefeat => maxEnemiesToSpawn; // Количество врагов, которых нужно победить
    public int EnemiesRemaining => activeEnemies.Count; // Количество оставшихся врагов

    private void Start()
    {
        SetNextSpawnTime();
    }

    private void Update()
    {
        if (!canSpawn || enemiesSpawned >= maxEnemiesToSpawn || activeEnemies.Count >= maxEnemiesToSpawn || isSpawningLocked) return;

        if (Time.time >= nextSpawnTime)
        {
            SpawnEnemy();
            SetNextSpawnTime();
        }
    }

    private void SpawnEnemy()
    {
        if (enemiesSpawned >= maxEnemiesToSpawn)
        {
            Debug.LogWarning("EnemySpawner: Attempted to spawn beyond max limit, aborting.");
            return;
        }

        // Блокируем спавн в этом кадре, чтобы избежать гонок с убийствами
        isSpawningLocked = true;

        // Выбираем случайный тип врага
        GameObject enemyPrefab = Random.Range(0, 2) == 0 ? nightStalkerPrefab : skeletonPrefab;

        // Находим случайную точку на NavMesh
        Vector3 spawnPosition = transform.position;
        for (int i = 0; i < 10; i++) // Пробуем найти точку 10 раз
        {
            Vector2 randomPoint = Random.insideUnitCircle * spawnRadius;
            Vector3 potentialPosition = transform.position + new Vector3(randomPoint.x, randomPoint.y, 0f);
            NavMeshHit hit;
            if (NavMesh.SamplePosition(potentialPosition, out hit, spawnRadius, NavMesh.AllAreas))
            {
                spawnPosition = hit.position;
                break;
            }
        }

        // Спавним врага
        GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        activeEnemies.Add(enemy);
        enemiesSpawned++;
        Debug.Log($"EnemySpawner: Spawned {enemy.name} at {spawnPosition}, spawned: {enemiesSpawned}/{maxEnemiesToSpawn}, remaining: {activeEnemies.Count}, locked: {isSpawningLocked}");

        // Разблокируем спавн после завершения кадра
        isSpawningLocked = false;
    }

    public void EnemyDefeated(GameObject enemy)
    {
        if (activeEnemies.Remove(enemy)) // Удаляем, если объект ещё в списке
        {
            Debug.Log($"EnemySpawner: Enemy {enemy.name} defeated, remaining: {activeEnemies.Count}/{maxEnemiesToSpawn}, spawned: {enemiesSpawned}");

            // Блокируем спавн на текущий кадр, чтобы избежать немедленного спавна
            isSpawningLocked = true;

            // Если все враги побеждены и лимит достигнут, отключаем спавн
            if (activeEnemies.Count <= 0 && enemiesSpawned >= maxEnemiesToSpawn)
            {
                canSpawn = false;
                Debug.Log("EnemySpawner: All enemies defeated, spawning disabled.");
            }

            // Разблокируем спавн после обработки
            isSpawningLocked = false;
        }
        else
        {
            Debug.LogWarning($"EnemySpawner: Failed to remove {enemy.name} from activeEnemies, possibly already removed or destroyed.");
        }
    }

    public void ResetSpawner()
    {
        canSpawn = true;
        isSpawningLocked = false;
        activeEnemies.Clear();
        enemiesSpawned = 0;
        SetNextSpawnTime();
        Debug.Log("EnemySpawner: Spawner reset.");
    }

    private void SetNextSpawnTime()
    {
        nextSpawnTime = Time.time + Random.Range(spawnIntervalMin, spawnIntervalMax);
    }
}