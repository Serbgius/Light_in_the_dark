using UnityEngine;

public class LightParticle : MonoBehaviour
{
    [SerializeField] public float moveSpeed = 2f; // Скорость движения к игроку
    [SerializeField] public float lifetime = 5f; // Время жизни частицы
    [SerializeField] public int value = 1; // Количество добавляемых душ
    [SerializeField] public float manaRestoreAmount = 10f; // Количество восстанавливаемой маны

    private void Start()
    {
        Destroy(gameObject, lifetime); // Уничтожение после заданного времени
    }

    private void Update()
    {
        if (Player.Instance != null) // Проверка наличия игрока
        {
            Transform player = Player.Instance.transform;
            transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (PlayerUpgrades.Instance != null)
            {
                PlayerUpgrades.Instance.AddLightParticle(value); // Добавляем души
            }
            if (Player.Instance != null)
            {
                Player.Instance.RestoreMana(manaRestoreAmount); // Восстанавливаем ману
            }
            Destroy(gameObject); // Уничтожаем частицу
        }
    }
}