using System;
using UnityEngine;

[RequireComponent(typeof(PolygonCollider2D))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(AnimalAI))]
public class AnimalEntity : MonoBehaviour
{
    [SerializeField] private AnimalSO _animalSO; // ScriptableObject с данными животного

    public event EventHandler OnTakeHit;
    public event EventHandler OnDeath;

    [SerializeField] private int _maxHealth;
    private int _currentHealth;

    private PolygonCollider2D _polygonCollider2D;
    private BoxCollider2D _boxCollider2D;
    private AnimalAI _animalAI;

    private void Awake()
    {
        _polygonCollider2D = GetComponent<PolygonCollider2D>();
        _boxCollider2D = GetComponent<BoxCollider2D>();
        _animalAI = GetComponent<AnimalAI>();
    }

    private void Start()
    {
        _currentHealth = _animalSO.animalHealth; // Инициализация здоровья из ScriptableObject
        Debug.Log(_currentHealth);
        _polygonCollider2D.enabled = false;     // По умолчанию выключаем PolygonCollider
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out Player player))
        {
            player.TakeDamage(transform, _animalSO.animalDamageAmount); // Наносим урон игроку
        }
    }

    public void TakeDamage(int damage)
    {
        Debug.Log($"Animal took {damage} damage. Current health: {_currentHealth}");
        _currentHealth -= damage;
        OnTakeHit?.Invoke(this, EventArgs.Empty);
        DetectDeath();
    }

    private void DetectDeath()
    {
        if (_currentHealth <= 0)
        {
            _boxCollider2D.enabled = false;
            _polygonCollider2D.enabled = false;

            _animalAI.SetDeathState(); // Переводим AI в состояние смерти

            OnDeath?.Invoke(this, EventArgs.Empty);
        }
    }
}
