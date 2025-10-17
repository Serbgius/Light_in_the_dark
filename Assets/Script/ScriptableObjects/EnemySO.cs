using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemy", menuName = "ScriptableObjects/EnemySO")]
public class EnemySO : ScriptableObject
{
    public string enemyName;
    public int enemyHealth;
    public int enemyDamageAmount;

    [Range(0f, 1f)]
    public float dropChance = 0.3f; // Вероятность дропа (0-1)
    public int maxDropAmount = 3; // Максимальное количество частичек
    public GameObject lightParticlePrefab; // Префаб частички света
}