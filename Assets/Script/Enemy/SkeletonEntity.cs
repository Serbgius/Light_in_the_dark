using UnityEngine;
using System.Collections;

[RequireComponent(typeof(PolygonCollider2D))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(EnemyAI))]
public class SkeletonEntity : EnemyEntity
{
    private PolygonCollider2D polygonCollider2D;
    private BoxCollider2D boxCollider2D;
    private EnemyAI enemyAI;

    [SerializeField] private float deathAnimationDuration = 1f; // Длительность анимации смерти (настрой под анимацию)

    protected override void Awake()
    {
        base.Awake();
        polygonCollider2D = GetComponent<PolygonCollider2D>();
        boxCollider2D = GetComponent<BoxCollider2D>();
        enemyAI = GetComponent<EnemyAI>();
        polygonCollider2D.enabled = false;
    }

    protected override void Start()
    {
        base.Start();
        if (enemySO == null)
        {
            Debug.LogError($"{gameObject.name}: EnemySO is not assigned in Inspector!");
        }
    }

    public void PolygonColliderTurnOff()
    {
        polygonCollider2D.enabled = false;
    }

    public void PolygonColliderTurnOn()
    {
        polygonCollider2D.enabled = true;
    }

    protected override void DetectDeath()
    {
        if (currentHealth <= 0)
        {
            Debug.Log($"{gameObject.name}: Death detected, starting death sequence.");
            base.DetectDeath(); // Уведомляем LevelManager о смерти
            HandleDeathState(); // Запускаем анимацию смерти
            StartCoroutine(DestroyAfterDeathAnimation()); // Уничтожаем после анимации
        }
    }

    protected override void HandleDeathState()
    {
        enemyAI.SetDeathState(); // Запускаем анимацию смерти через EnemyAI
        // Убрали вызов TriggerDeathAnimation(), так как его нет в SkeletonVisual
    }

    private IEnumerator DestroyAfterDeathAnimation()
    {
        yield return new WaitForSeconds(deathAnimationDuration); // Ждём завершения анимации
        Debug.Log($"{gameObject.name}: Destroying after death animation.");
        Destroy(gameObject); // Уничтожаем объект после анимации
    }
}