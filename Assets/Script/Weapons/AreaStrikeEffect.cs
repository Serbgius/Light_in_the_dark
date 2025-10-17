using UnityEngine;
using System;

public class AreaStrikeEffect : MonoBehaviour
{
    public event EventHandler OnAreaStrike;

    private PolygonCollider2D _polygonCollider2D;
    [SerializeField] private int _damageAmount = 5; // ”рон от взрыва, настраиваемый в инспекторе

    private void Awake()
    {
        _polygonCollider2D = GetComponent<PolygonCollider2D>();
        _polygonCollider2D.enabled = false; //  оллайдер выключен по умолчанию
    }

    public void Activate()
    {
        _polygonCollider2D.enabled = true;
        OnAreaStrike?.Invoke(this, EventArgs.Empty);
        StartCoroutine(DisableCollider());
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // ѕроверка столкновени€ с врагами или животными
        if (collision.transform.TryGetComponent(out NightStalkerEntity nightStalker))
        {
            nightStalker.TakeDamage(_damageAmount);
            Debug.Log("AreaStrikeEffect: Hit NightStalker for " + _damageAmount);
        }
        else if (collision.transform.TryGetComponent(out EnemyEntity enemyEntity))
        {
            enemyEntity.TakeDamage(_damageAmount);
            Debug.Log("AreaStrikeEffect: Hit Enemy for " + _damageAmount);
        }
        else if (collision.transform.TryGetComponent(out NecromancerEntity necromancerEntity))
        {
            necromancerEntity.TakeDamage(_damageAmount);
            Debug.Log("AreaStrikeEffect: Hit Necromancer for " + _damageAmount);
        }
        else if (collision.transform.TryGetComponent(out AnimalEntity animalEntity))
        {
            animalEntity.TakeDamage(_damageAmount);
            Debug.Log("AreaStrikeEffect: Hit Animal for " + _damageAmount);
        }
    }

    private System.Collections.IEnumerator DisableCollider()
    {
        yield return new WaitForSeconds(0.2f); // ƒлительность действи€ коллайдера (настрой под анимацию)
        _polygonCollider2D.enabled = false;
    }
}