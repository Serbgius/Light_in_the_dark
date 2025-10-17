using System;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(NecromancerAI))]
public class NecromancerEntity : MonoBehaviour
{
    [SerializeField] private NecromancerSO _necromancerSO;

    public event EventHandler OnTakeHit;
    public event EventHandler OnDeath;

    private int _currentHealth;
    private BoxCollider2D _boxCollider2D;
    private NecromancerAI _necromancerAI;

    private void Awake()
    {
        _boxCollider2D = GetComponent<BoxCollider2D>();
        _necromancerAI = GetComponent<NecromancerAI>();
    }

    private void Start()
    {
        _currentHealth = _necromancerSO.enemyHealth;
    }

    public NecromancerSO GetNecromancerSO()
    {
        return _necromancerSO;
    }

    public void TakeDamage(int damage)
    {
        _currentHealth -= damage;
        OnTakeHit?.Invoke(this, EventArgs.Empty);
        DetectDeath();
    }

    private void DetectDeath()
    {
        if (_currentHealth <= 0)
        {
            _boxCollider2D.enabled = false;
            _necromancerAI.SetDeathState();
            OnDeath?.Invoke(this, EventArgs.Empty);
        }
    }
}