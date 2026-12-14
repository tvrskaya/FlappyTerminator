using System;
using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private EntityView _enemyData;
    [SerializeField] private Health _health;
    [SerializeField] private Attack _attack;
    [SerializeField] private AttackStats _attackStats;
    [SerializeField] private EntityRenderer _renderer;
    [SerializeField] private EnemyMover _mover;
    [SerializeField] private Animator _animator;

    public event Action<Enemy> EnemyDied;

    private void Start()
    {
        _renderer.Initialize(_enemyData.View);
    }

    private void OnEnable()
    {
        _health.HealthEnded += ProcessHealthEnded;
    }

    private void OnDisable()
    {
        _health.HealthEnded -= ProcessHealthEnded;
    }

    private void Awake()
    {
        _animator.runtimeAnimatorController = _enemyData.AnimatorController;
    }

    public void Initialize(AttackTypeCreator attackCreator)
    {
        _attack.Initialize(attackCreator, _attackStats.Damage, _attackStats.Cooldown);
        
        StartCoroutine(AttackRoutine());
    }

    public void MoveToPoint(Transform targetPoint)
    {
        _mover.MoveToPoint(targetPoint);
    }

    private IEnumerator AttackRoutine()
    {
        var wait = new WaitForSeconds(_attackStats.Cooldown);
        while (enabled)
        {
            yield return wait;
            _attack.PerformAttack();
        }
    }

    private void ProcessHealthEnded()
    {
        _health.HealthEnded -= ProcessHealthEnded;

        EnemyDied?.Invoke(this);
    }
}
