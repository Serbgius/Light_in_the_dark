using System;
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(PolygonCollider2D))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(CircleCollider2D))]
[RequireComponent(typeof(NightStalkerAI))]
public class NightStalkerEntity : EnemyEntity
{
    [SerializeField] private NightStalkerSO _nightStalkerSO;
    [SerializeField] private float explosionDamage = 5f; // Урон от взрыва
    [SerializeField] private float explosionDuration = 0.5f; // Длительность действия взрыва
    [SerializeField] private float deathAnimationDuration = 2f; // Длительность анимации смерти

    private PolygonCollider2D _polygonCollider2D; // Для атаки
    private CircleCollider2D _explosionCollider; // Для взрыва
    private BoxCollider2D _boxCollider2D;
    private NightStalkerAI _nightStalkerAI;

    protected override void Awake()
    {
        base.Awake();
        _polygonCollider2D = GetComponent<PolygonCollider2D>();
        _explosionCollider = GetComponent<CircleCollider2D>();
        _boxCollider2D = GetComponent<BoxCollider2D>();
        _nightStalkerAI = GetComponent<NightStalkerAI>();
        enemySO = _nightStalkerSO; // Присваиваем здесь, до вызова Start()
    }

    protected override void Start()
    {
        base.Start();
        if (enemySO == null)
        {
            Debug.LogError($"{gameObject.name}: NightStalkerSO is not assigned in Inspector!");
            return;
        }
        _polygonCollider2D.enabled = false; // Коллайдер атаки выключен по умолчанию
        _explosionCollider.enabled = false; // Коллайдер взрыва выключен по умолчанию
    }

    protected override void OnTriggerStay2D(Collider2D collision)
    {
        base.OnTriggerStay2D(collision); // Базовая логика урона
        if (collision.transform.TryGetComponent(out Player player))
        {
            if (_polygonCollider2D.enabled) // Урон от атаки
            {
                player.TakeDamage(transform, enemySO.enemyDamageAmount);
            }
            if (_explosionCollider.enabled) // Урон от взрыва
            {
                player.TakeDamage(transform, (int)explosionDamage);
            }
        }
    }

    public void PolygonColliderTurnOff()
    {
        _polygonCollider2D.enabled = false;
    }

    public void PolygonColliderTurnOn()
    {
        _polygonCollider2D.enabled = true;
    }

    public void ExplosionColliderTurnOn()
    {
        _explosionCollider.enabled = true;
        StartCoroutine(DisableExplosionColliderAfterDuration());
    }

    private IEnumerator DisableExplosionColliderAfterDuration()
    {
        yield return new WaitForSeconds(explosionDuration);
        _explosionCollider.enabled = false;
    }

    protected override void DetectDeath()
    {
        if (currentHealth <= 0)
        {
            _boxCollider2D.enabled = false;
            _polygonCollider2D.enabled = false;
            _explosionCollider.enabled = false;

            _nightStalkerAI.SetDeathState(); // Запускаем анимацию смерти
            ExplosionColliderTurnOn(); // Активируем взрыв при смерти
            base.DetectDeath(); // Вызываем базовый DetectDeath
            StartCoroutine(DestroyAfterDeathAnimation()); // Уничтожаем после анимации
        }
    }

    protected override void HandleDeathState()
    {
        _nightStalkerAI.SetDeathState();
    }

    private IEnumerator DestroyAfterDeathAnimation()
    {
        yield return new WaitForSeconds(deathAnimationDuration);
        Destroy(gameObject); // Уничтожаем объект после анимации
    }
}