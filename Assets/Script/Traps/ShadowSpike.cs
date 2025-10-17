using UnityEngine;

public class ShadowSpike : MonoBehaviour
{
    [SerializeField] private int damage = 5;              // Урон от шипа
    [SerializeField] private float activationInterval = 5f;  // Интервал активации (в секундах)
    [SerializeField] private float activeDuration = 2f;      // Длительность активности
    [SerializeField] private float lightDeactivationRange = 3f; // Радиус деактивации от источника света
    private Animator animator;
    private bool isActive = true;
    private float timer = 0f;
    private bool isSpikesUp = false;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (!isActive) return;

        timer += Time.deltaTime;

        // Проверка на активацию
        if (!isSpikesUp && timer >= activationInterval)
        {
            animator.SetTrigger("Activate");
            isSpikesUp = true;
            timer = 0f;
        }

        // Деактивация после активного состояния
        if (isSpikesUp && timer >= activeDuration)
        {
            animator.SetTrigger("Deactivate");
            isSpikesUp = false;
            timer = 0f;
        }

        // Проверка на источник света
        if (IsNearLightSource())
        {
            Deactivate();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isActive && isSpikesUp && collision.CompareTag("Player"))
        {
            Player player = Player.Instance; // Получаем экземпляр игрока
            if (player != null && player.IsAlive() && player.IsCanTakeDamage()) // Проверяем состояние игрока
            {
                player.TakeDamage(transform, damage); // Применяем урон с нокбэком
                Debug.Log("Player hit by ShadowSpike, damage: " + damage);
            }
        }
    }

    private bool IsNearLightSource()
    {
        LightSource[] lightSources = FindObjectsByType<LightSource>(FindObjectsSortMode.None);
        foreach (var light in lightSources)
        {
            if (light.IsLit() && Vector2.Distance(transform.position, light.transform.position) <= lightDeactivationRange)
            {
                return true;
            }
        }
        return false;
    }

    public void Deactivate()
    {
        isActive = false;
        animator.SetTrigger("Deactivate");
        GetComponent<BoxCollider2D>().enabled = false;
        Debug.Log("ShadowSpike deactivated due to nearby light");
    }
}