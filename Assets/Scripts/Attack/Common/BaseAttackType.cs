using System;
using System.Collections;
using UnityEngine;

public abstract class BaseAttackType : MonoBehaviour
{
    [SerializeField] protected AttackView _attackView;

    protected int _damage;
    protected Vector2 _direction;
    protected LayerMask _mask;
    private Coroutine _coroutine;
    private bool _isRunning;

    public event Action<BaseAttackType> AttackEnded;

    protected virtual void OnDisable()
    {
        StopAttackRoutine();
        _isRunning = false;
    }

    public virtual void Initialize(int damage, Vector2 direction, LayerMask mask)
    {
        _damage = damage;
        _direction = direction.normalized;
        _mask = mask;
    }

    public virtual void Run()
    {
        if (_isRunning || !isActiveAndEnabled)
            return;

        _isRunning = true;
        Coroutine coroutine = StartCoroutine(AttackRoutine());

        if (_isRunning)
            _coroutine = coroutine;
    }

    public virtual void Stop()
    {
        if (!_isRunning)
            return;

        StopAttackRoutine();
        EndAttack();
    }

    protected abstract IEnumerator AttackRoutine();

    protected virtual void OnAttackFinished()
    {
        Debug.Log("WARN: not implemented");
    }

    private void StopAttackRoutine()
    {
        if (_coroutine != null)
        {
            StopCoroutine(_coroutine);
            _coroutine = null;
        }
    }

    protected void EndAttack()
    {
        if (!_isRunning)
            return;

        _isRunning = false;
        _coroutine = null;

        OnAttackFinished();
        AttackEnded?.Invoke(this);
    }
}
