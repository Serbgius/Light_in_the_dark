using UnityEngine;

public class DarkPuddle : MonoBehaviour
{
    [SerializeField] private float damagePerSecond = 1f; // Урон в секунду
    [SerializeField] private float lightDeactivationRange = 3f; // Радиус деактивации от света
    [SerializeField] private float slowFactor = 0.5f; // Коэффициент замедления (0.5 = 50% скорости)
    private bool isActive = true;
    private SpriteRenderer spriteRenderer;
    private bool playerInPuddle = false;
    private float accumulatedDamage = 0f; // Накопленный урон

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (!isActive) return;

        // Проверка на источник света
        if (IsNearLightSource())
        {
            Deactivate();
        }

        // Нанесение урона, если игрок в луже
        if (playerInPuddle)
        {
            Player player = Player.Instance;
            if (player != null && player.IsAlive() && player.IsCanTakeDamage())
            {
                accumulatedDamage += damagePerSecond * Time.deltaTime;
                int damageToApply = (int)accumulatedDamage;
                if (damageToApply >= 1)
                {
                    player.TakeDamage(transform, damageToApply, false); // Урон без нокбэка
                    accumulatedDamage -= damageToApply;
                    Debug.Log("Player in DarkPuddle, applied damage: " + damageToApply);
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isActive && collision.CompareTag("Player"))
        {
            Player player = Player.Instance;
            if (player != null)
            {
                playerInPuddle = true;
                player.SetSlowed(slowFactor); // Активируем замедление
                Debug.Log("Player entered DarkPuddle");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Player player = Player.Instance;
            if (player != null)
            {
                playerInPuddle = false;
                player.SetSlowed(1f); // Снимаем замедление
                accumulatedDamage = 0f; // Сбрасываем накопленный урон
                Debug.Log("Player exited DarkPuddle");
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
        spriteRenderer.enabled = false; // Отключаем визуал
        if (playerInPuddle)
        {
            Player player = Player.Instance;
            if (player != null)
            {
                playerInPuddle = false;
                player.SetSlowed(1f); // Снимаем замедление при деактивации
                accumulatedDamage = 0f; // Сбрасываем накопленный урон
            }
        }
        Debug.Log("DarkPuddle deactivated due to nearby light");
    }
}