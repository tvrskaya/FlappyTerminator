using System;
using System.Collections;
using UnityEngine;

public abstract class BaseAttackType : MonoBehaviour
{
    [SerializeField] protected AttackView _attackView;

    protected int _damage;
    protected Vector2 _direction;
    protected LayerMask _mask;
    protected Coroutine _coroutine;
    
    public event Action<BaseAttackType> AttackEnded;

    protected virtual void OnDisable()
    {
        StopCoroutine();
    }

    public virtual void Initialize(int damage, Vector2 direction, LayerMask mask)
    {
        _damage = damage;
        _direction = direction.normalized;
        _mask = mask;
    }

    public virtual void Run()
    {
        if (_coroutine != null)
            return;

        _coroutine = StartCoroutine(AttackRoutine());
    }

    public virtual void Stop()
    {
        StopCoroutine();
        EndAttack();
    }

    protected abstract IEnumerator AttackRoutine();

    protected virtual void StopCoroutine()
    {
        if (_coroutine != null)
        {
            StopCoroutine(_coroutine);
            _coroutine = null;
        }
    }

    protected void EndAttack()
    {
        _coroutine = null;
        AttackEnded?.Invoke(this);
    }
}
