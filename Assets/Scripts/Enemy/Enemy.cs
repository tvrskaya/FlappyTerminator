using System;
using UnityEngine;

public class Enemy : MonoBehaviour, IInteractable
{
    [SerializeField] private EntityView _enemyData;
    [SerializeField] private Health _health;
    [SerializeField] private Attack _attack;
    [SerializeField] private EnemyAttackBehaviour _attackBehaviour;
    [SerializeField] private AttackStats _attackStats;
    [SerializeField] private EntityRenderer _renderer;
    [SerializeField] private EnemyMover _mover;
    [SerializeField] private Animator _animator;

    private Action<Enemy> _onWaveEnemyKilled;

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
        _onWaveEnemyKilled = null;
    }

    private void Awake()
    {
        _animator.runtimeAnimatorController = _enemyData.AnimatorController;
    }

    public void Initialize(AttackTypeCreator attackCreator)
    {
        _attack.Initialize(attackCreator, _attackStats);
        _attackBehaviour.Initialize(_attack);
    }

    public void MoveToPoint(Transform targetPoint)
    {
        _mover.MoveToPoint(targetPoint);
    }

    public void StartWaveFlight(float firstShotDelay, Action<Enemy> onKilled)
    {
        _onWaveEnemyKilled = onKilled;
        _health.Reset();
        _mover.FlyLeft();
        _attackBehaviour.StartAttackingContiniously(firstShotDelay);
    }

    public void StartAttacking()
    {
        _attackBehaviour.StartAttackingContiniously();
    }

    private void ProcessHealthEnded()
    {
        _health.HealthEnded -= ProcessHealthEnded;

        EnemyDied?.Invoke(this);
        _onWaveEnemyKilled?.Invoke(this);
    }
}
