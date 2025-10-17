using UnityEngine;

public class FireSkull : MonoBehaviour
{
    [SerializeField] private int damage = 5;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float lifetime = 5f;

    private Rigidbody2D _rb;
    private Transform _player;
    private Vector2 _targetDirection;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _player = Player.Instance.transform;
        Destroy(gameObject, lifetime);
        _rb.freezeRotation = true; // Блокируем вращение Rigidbody
    }

    private void Start()
    {
        UpdateTargetDirection();
    }

    private void Update()
    {
        UpdateTargetDirection();
        MoveTowardsPlayer();
    }

    private void UpdateTargetDirection()
    {
        if (_player == null) return;

        // Просто направляемся к игроку без проверки препятствий
        _targetDirection = (_player.position - transform.position).normalized;
    }

    private void MoveTowardsPlayer()
    {
        if (_rb != null && _targetDirection != Vector2.zero)
        {
            _rb.linearVelocity = _targetDirection * speed; // Используем linearVelocity для движения
            // Убираем поворот, фиксируем вращение на (0, 0, 0)
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Player player))
        {
            player.TakeDamage(transform, damage);
            Destroy(gameObject);
        }
    }
}