using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class NecromancerVisual : MonoBehaviour
{
    [SerializeField] private NecromancerAI _necromancerAI;
    [SerializeField] private NecromancerEntity _necromancerEntity;
    [SerializeField] private GameObject _enemyShadow;

    private Animator _animator;
    private SpriteRenderer _spriteRenderer;

    private const string IS_RUNNING = "isRunning";
    private const string TAKEHIT = "TakeDamage";
    private const string IS_DIE = "Death";
    private const string CAST_FIRE_SKULL = "CastFireSkull";
    private const string SUMMON_NIGHT_STALKER = "SummonNightStalker";
    private const string SUMMON_SKELETONS = "SummonSkeletons";

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator.applyRootMotion = false;
        transform.rotation = Quaternion.Euler(0, 0, 0);
    }

    private void Start()
    {
        _necromancerAI.OnFireSkullAttack += NecromancerAI_OnFireSkullAttack;
        _necromancerAI.OnSummonNightStalker += NecromancerAI_OnSummonNightStalker;
        _necromancerAI.OnSummonSkeletons += NecromancerAI_OnSummonSkeletons;
        _necromancerEntity.OnTakeHit += NecromancerEntity_OnTakeHit;
        _necromancerEntity.OnDeath += NecromancerEntity_OnDeath;
    }

    private void FixedUpdate()
    {
        if (_necromancerAI != null)
        {
            Vector3 parentRotation = _necromancerAI.transform.rotation.eulerAngles;
            float yRotation = Mathf.Approximately(parentRotation.y, 180f) ? 180f : 0f;
            transform.rotation = Quaternion.Euler(0, yRotation, 0);
        }
    }

    private void LateUpdate()
    {
        if (_necromancerAI != null)
        {
            Vector3 parentRotation = _necromancerAI.transform.rotation.eulerAngles;
            float yRotation = Mathf.Approximately(parentRotation.y, 180f) ? 180f : 0f;
            transform.rotation = Quaternion.Euler(0, yRotation, 0);
        }
    }

    private void NecromancerEntity_OnDeath(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(IS_DIE);
        _spriteRenderer.sortingOrder = -1;
        if (_enemyShadow != null)
        {
            _enemyShadow.SetActive(false);
        }
        StartCoroutine(DestroyAfterDeathAnimation());
    }

    private void NecromancerEntity_OnTakeHit(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(TAKEHIT);
    }

    private void NecromancerAI_OnFireSkullAttack(object sender, System.EventArgs e)
    {
        Debug.Log("Setting CastFireSkull trigger");
        _animator.SetTrigger(CAST_FIRE_SKULL);
    }

    private void NecromancerAI_OnSummonNightStalker(object sender, System.EventArgs e)
    {
        Debug.Log("Setting SummonNightStalker trigger");
        _animator.SetTrigger(SUMMON_NIGHT_STALKER);
    }

    private void NecromancerAI_OnSummonSkeletons(object sender, System.EventArgs e)
    {
        Debug.Log("Setting SummonSkeletons trigger");
        _animator.SetTrigger(SUMMON_SKELETONS);
    }

    public void TriggerShootFireSkull()
    {
        Debug.Log("Triggering ShootFireSkull at: " + Time.time);
        if (_necromancerAI != null) _necromancerAI.ShootFireSkull();
    }

    public void TriggerSummonNightStalker()
    {
        Debug.Log("Triggering SummonNightStalker method at: " + Time.time);
        if (_necromancerAI != null) _necromancerAI.SummonNightStalker();
    }

    public void TriggerSummonSkeletons()
    {
        Debug.Log("Triggering SummonSkeletons method at: " + Time.time);
        if (_necromancerAI != null) _necromancerAI.SummonSkeletons();
    }

    private void Update()
    {
        _animator.SetBool(IS_RUNNING, _necromancerAI.IsRunning);
    }

    private IEnumerator DestroyAfterDeathAnimation()
    {
        yield return new WaitUntil(() => _animator.GetCurrentAnimatorStateInfo(0).IsName("NecromancerDeath"));
        AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);
        float animationLength = stateInfo.length / _animator.GetCurrentAnimatorStateInfo(0).speed;
        yield return new WaitForSeconds(animationLength);
        Destroy(transform.parent.gameObject);
    }

    private void OnDestroy()
    {
        _necromancerAI.OnFireSkullAttack -= NecromancerAI_OnFireSkullAttack;
        _necromancerAI.OnSummonNightStalker -= NecromancerAI_OnSummonNightStalker;
        _necromancerAI.OnSummonSkeletons -= NecromancerAI_OnSummonSkeletons;
        _necromancerEntity.OnTakeHit -= NecromancerEntity_OnTakeHit;
        _necromancerEntity.OnDeath -= NecromancerEntity_OnDeath;
    }
}