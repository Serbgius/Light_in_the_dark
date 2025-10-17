using UnityEngine;

public class LightOrb : MonoBehaviour
{
    [SerializeField] private float speed = 0.1f; // Коэффициент сглаживания (меньше = плавнее)
    [SerializeField] private float orbitRadius = 2f; // Расстояние от игрока (радиус)
    [SerializeField] private float orbitOffsetAngle = 45f; // Угол (справа сверху)

    private Transform player;
    private Vector2 targetPosition;
    private bool isPlayerMoving;

    private void Start()
    {
        player = Player.Instance.transform;
        UpdateTargetPosition(false); // Начальная позиция справа сверху
    }

    private void FixedUpdate()
    {
        if (player != null)
        {
            // Проверяем, двигается ли игрок
            Vector2 playerVelocity = Player.Instance.GetComponent<Rigidbody2D>().linearVelocity;
            isPlayerMoving = playerVelocity.magnitude > 0.1f;

            // Обновляем целевую позицию
            UpdateTargetPosition(isPlayerMoving);

            // Плавно двигаем огонёк к целевой позиции
            transform.position = Vector3.Lerp(transform.position, new Vector3(targetPosition.x, targetPosition.y, transform.position.z), speed);
        }
    }

    private void UpdateTargetPosition(bool playerMoving)
    {
        // Вычисляем позицию справа сверху от игрока
        float angleRad = orbitOffsetAngle * Mathf.Deg2Rad;
        Vector2 offset = new Vector2(
            orbitRadius * Mathf.Cos(angleRad),
            orbitRadius * Mathf.Sin(angleRad)
        );

        // Если игрок не двигается, огонёк фиксируется на позиции справа сверху
        targetPosition = (Vector2)player.position + offset;
    }
}