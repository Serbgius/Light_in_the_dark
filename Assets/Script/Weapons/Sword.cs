using UnityEngine;
using System;

public class Sword : MonoBehaviour
{
    public event EventHandler OnSwordSwing;

    private PolygonCollider2D _polygonCollider2D;

    [SerializeField] public int _damageAmount = 1;

    private void Awake()
    {
        _polygonCollider2D = GetComponent<PolygonCollider2D>();
        _polygonCollider2D.enabled = false;
    }

    public void Attack()
    {
        _polygonCollider2D.enabled = true;
        OnSwordSwing?.Invoke(this, EventArgs.Empty);
        StartCoroutine(DisableCollider());
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Если коллизия с врагом (NightStalker, EnemyEntity, NecromancerEntity) или животным
        if (collision.transform.TryGetComponent(out NightStalkerEntity nightStalker))
        {
            nightStalker.TakeDamage(_damageAmount);
        }
        else if (collision.transform.TryGetComponent(out EnemyEntity enemyEntity))
        {
            enemyEntity.TakeDamage(_damageAmount);
        }
        else if (collision.transform.TryGetComponent(out NecromancerEntity necromancerEntity))
        {
            necromancerEntity.TakeDamage(_damageAmount);
        }
        else if (collision.transform.TryGetComponent(out AnimalEntity animalEntity))
        {
            animalEntity.TakeDamage(_damageAmount);
        }
    }

    private System.Collections.IEnumerator DisableCollider()
    {
        yield return new WaitForSeconds(0.2f);
        _polygonCollider2D.enabled = false;
    }
}