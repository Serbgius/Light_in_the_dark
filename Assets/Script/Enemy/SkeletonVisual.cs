using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class SkeletonVisual : MonoBehaviour
{
    [SerializeField] private EnemyAI _enemyAI;
    [SerializeField] private SkeletonEntity _enemyEntity;
    [SerializeField] private GameObject _enemyShadow;

    private Animator _animator;
    private SpriteRenderer _spriteRenderer;

    private const string IS_RUNNING = "IsRunning";
    private const string TAKEHIT = "TakeHit";
    private const string IS_DIE = "IsDie"; // Теперь это триггер
    private const string CHASING_SPEED_MULTIPLIER = "ChasingSpeedMultiplier";
    private const string ATTACK = "Attack";

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        _enemyAI.OnEnemyAttack += _enemyAI_OnEnemyAttack;
        _enemyEntity.OnTakeHit += _enemyEntity_OnTakeHit;
        _enemyEntity.OnDeath += _enemyEntity_OnDeath;
    }

    private void _enemyEntity_OnDeath(object sender, System.EventArgs e)
    {
        Debug.Log($"{gameObject.name}: Triggering death animation with IsDie trigger.");
        _animator.SetTrigger(IS_DIE);
        _spriteRenderer.sortingOrder = -1;
        _enemyShadow.SetActive(false);
        if (_enemyAI != null) _enemyAI.PlayDeathSound(); // Звук смерти
        StartCoroutine(DestroyAfterDeathAnimation()); // Запускаем корутину для ожидания анимации
    }

    private void _enemyEntity_OnTakeHit(object sender, System.EventArgs e)
    {
        Debug.Log($"{gameObject.name}: Triggering take hit animation with TAKEHIT.");
        _animator.SetTrigger(TAKEHIT);
        if (_enemyAI != null) _enemyAI.PlayHitSound(); // Звук получения урона
    }

    private void OnDestroy()
    {
        _enemyAI.OnEnemyAttack -= _enemyAI_OnEnemyAttack;
    }

    private void Update()
    {
        _animator.SetBool(IS_RUNNING, _enemyAI.IsRunning);
        _animator.SetFloat(CHASING_SPEED_MULTIPLIER, _enemyAI.GetRoamingAnimationSpeed());
    }

    public void TriggerAttackAnimationTurnOff()
    {
        _enemyEntity.PolygonColliderTurnOff();
    }

    public void TriggerAttackAnimationTurnOn()
    {
        _enemyEntity.PolygonColliderTurnOn();
    }

    private void _enemyAI_OnEnemyAttack(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(ATTACK);
    }

    private IEnumerator DestroyAfterDeathAnimation()
    {
        // Ждём, пока начнётся анимация смерти
        yield return new WaitUntil(() => _animator.GetCurrentAnimatorStateInfo(0).IsName("SkeletonDeath"));

        // Получаем длительность анимации
        AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);
        float animationLength = stateInfo.length / _animator.GetCurrentAnimatorStateInfo(0).speed;
        Debug.Log($"{gameObject.name}: Death animation length: {animationLength}");

        // Ждём завершения анимации
        yield return new WaitForSeconds(animationLength);

        // Уничтожаем объект
        Destroy(transform.parent.gameObject);
        Debug.Log($"{gameObject.name}: Destroyed after death animation.");
    }

    // Метод для анимационного события
    public void TriggerAttackSound()
    {
        if (_enemyAI != null)
        {
            _enemyAI.PlayAttackSound(); // Звук атаки
        }
    }
}