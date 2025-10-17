using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class NightStalkerVisual : MonoBehaviour
{
    [SerializeField] private NightStalkerAI _nightStalkerAI;
    [SerializeField] private NightStalkerEntity _nightStalkerEntity;
    [SerializeField] private GameObject _enemyShadow;

    private Animator _animator;
    private SpriteRenderer _spriteRenderer;

    private const string IS_RUNNING = "isRunning";
    private const string TAKEHIT = "takeDamage";
    private const string IS_DIE = "die";
    private const string ATTACK = "isAttacking";

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator.applyRootMotion = false; // Отключаем Root Motion
        // Сброс начального вращения
        transform.rotation = Quaternion.Euler(0, 0, 0);
    }

    private void Start()
    {
        _nightStalkerAI.OnEnemyAttack += NightStalkerAI_OnEnemyAttack;
        _nightStalkerEntity.OnTakeHit += NightStalkerEntity_OnTakeHit;
        _nightStalkerEntity.OnDeath += NightStalkerEntity_OnDeath;
    }

    private void FixedUpdate()
    {
        // Принудительная фиксация вращения
        if (_nightStalkerAI != null)
        {
            Vector3 parentRotation = _nightStalkerAI.transform.rotation.eulerAngles;
            float yRotation = Mathf.Approximately(parentRotation.y, 180f) ? 180f : 0f;
            transform.rotation = Quaternion.Euler(0, yRotation, 0); // X и Z всегда 0
        }
    }

    private void LateUpdate()
    {
        // Дополнительная фиксация вращения
        if (_nightStalkerAI != null)
        {
            Vector3 parentRotation = _nightStalkerAI.transform.rotation.eulerAngles;
            float yRotation = Mathf.Approximately(parentRotation.y, 180f) ? 180f : 0f;
            transform.rotation = Quaternion.Euler(0, yRotation, 0); // X и Z всегда 0
        }
    }

    private void NightStalkerEntity_OnDeath(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(IS_DIE);
        _spriteRenderer.sortingOrder = -1;
        if (_enemyShadow != null)
        {
            _enemyShadow.SetActive(false);
        }
        StartCoroutine(DestroyAfterDeathAnimation());
    }

    private void NightStalkerEntity_OnTakeHit(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(TAKEHIT);
    }

    private void NightStalkerAI_OnEnemyAttack(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(ATTACK);
    }

    private void Update()
    {
        _animator.SetBool(IS_RUNNING, _nightStalkerAI.IsRunning);
    }

    public void TriggerAttackAnimationTurnOff()
    {
        _nightStalkerEntity.PolygonColliderTurnOff();
    }

    public void TriggerAttackAnimationTurnOn()
    {
        _nightStalkerEntity.PolygonColliderTurnOn();
    }

    public void TriggerExplosionDamage() // Animation Event для взрыва
    {
        _nightStalkerEntity.ExplosionColliderTurnOn();
    }

    private IEnumerator DestroyAfterDeathAnimation()
    {
        // Ждём, пока начнётся анимация смерти
        yield return new WaitUntil(() => _animator.GetCurrentAnimatorStateInfo(0).IsName("die"));

        // Получаем длительность анимации
        AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);
        float animationLength = stateInfo.length / _animator.GetCurrentAnimatorStateInfo(0).speed; // Учитываем скорость анимации
        Debug.Log("Death animation length: " + animationLength);

        // Ждём завершения анимации
        yield return new WaitForSeconds(animationLength);

        Destroy(transform.parent.gameObject);
        Debug.Log("NightStalker destroyed after death animation");
    }

    private void OnDestroy()
    {
        _nightStalkerAI.OnEnemyAttack -= NightStalkerAI_OnEnemyAttack;
        _nightStalkerEntity.OnTakeHit -= NightStalkerEntity_OnTakeHit;
        _nightStalkerEntity.OnDeath -= NightStalkerEntity_OnDeath;
    }
}