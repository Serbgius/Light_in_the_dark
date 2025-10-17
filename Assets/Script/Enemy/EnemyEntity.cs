using UnityEngine;

public abstract class EnemyEntity : MonoBehaviour
{
    [SerializeField] protected EnemySO enemySO;

    public event System.EventHandler OnTakeHit;
    public event System.EventHandler OnDeath;

    protected int maxHealth;
    protected int currentHealth;

    protected virtual void Awake()
    {
        // Базовая инициализация, если нужна
    }

    protected virtual void Start()
    {
        if (enemySO != null)
        {
            maxHealth = enemySO.enemyHealth;
            currentHealth = maxHealth;
        }
        else
        {
            Debug.LogWarning($"{gameObject.name}: EnemySO is not assigned in Inspector.");
        }
    }

    protected virtual void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Player player))
        {
            player.TakeDamage(transform, enemySO.enemyDamageAmount);
        }
    }

    public virtual void TakeDamage(int damage)
    {
        currentHealth -= damage;
        OnTakeHit?.Invoke(this, System.EventArgs.Empty);
        DetectDeath();
    }

    protected virtual void DetectDeath()
    {
        if (currentHealth <= 0)
        {
            Debug.Log($"{gameObject.name}: Death detected, notifying LevelManager and GameManager.");
            OnDeath?.Invoke(this, System.EventArgs.Empty);
            LevelManager.Instance.OnEnemyDefeated(gameObject);
            GameManager.Instance.AddKill(); // Оставляем вызов, он теперь делегирует
            DisableColliders();
            HandleDeathState();
            SpawnLightParticles();
        }
    }

    protected virtual void DisableColliders()
    {
        Collider2D[] colliders = GetComponents<Collider2D>();
        foreach (var collider in colliders)
        {
            collider.enabled = false;
        }
    }

    protected virtual void HandleDeathState()
    {
        // Этот метод будет переопределяться в производных классах
    }

    protected virtual void SpawnLightParticles()
    {
        if (enemySO == null) return;

        float dropChance = enemySO.dropChance;
        if (UnityEngine.Random.value <= dropChance)
        {
            int particleCount = UnityEngine.Random.Range(1, enemySO.maxDropAmount + 1);
            GameObject particlePrefab = enemySO.lightParticlePrefab;
            if (particlePrefab != null)
            {
                for (int i = 0; i < particleCount; i++)
                {
                    Vector2 offset = UnityEngine.Random.insideUnitCircle * 0.5f;
                    Instantiate(particlePrefab, (Vector2)transform.position + offset, Quaternion.identity);
                }
                Debug.Log($"{gameObject.name}: Dropped {particleCount} light particles.");
            }
        }
    }
}