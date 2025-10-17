using UnityEngine;

[CreateAssetMenu(fileName = "NecromancerSO", menuName = "ScriptableObjects/NecromancerSO", order = 1)]
public class NecromancerSO : ScriptableObject
{
    public int enemyHealth = 50; // Больше здоровья, так как это "босс"
    public int fireSkullDamage = 5; // Урон от огненного черепа
    public float fireSkullSpeed = 5f; // Скорость огненного черепа
    public float fireSkullCooldown = 3f; // Перезарядка огненного черепа
    public float summonNightStalkerCooldown = 10f; // Перезарядка вызова Night Stalker
    public float summonSkeletonsCooldown = 15f; // Перезарядка вызова скелетов
    public int maxSkeletonsToSummon = 3; // Максимум скелетов за вызов
}