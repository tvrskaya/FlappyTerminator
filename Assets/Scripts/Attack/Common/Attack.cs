using System;
using UnityEngine;

public class Attack : MonoBehaviour
{
    [SerializeField] private LayerMask _mask;
    [SerializeField] private AttackPoint _attackPoint;
    
    private AttackTypeCreator _attackTypeCreator;

    private int _damage;
    private float _cooldown;
    private float _nextAttackTime;

    internal event Action<Vector2> AttackPerformed;

    public void Initialize(AttackTypeCreator attackCreator, int damage, float cooldown)
    {
        _attackTypeCreator = attackCreator;
        _damage = damage;
        _cooldown = cooldown;
        _nextAttackTime = 0f;
    }

    public void PerformAttack()
    {
        if (IsCanAttack() == false)
            return;

        Vector2 direction = _attackPoint.transform.position - transform.position;
        _nextAttackTime = Time.time + _cooldown;
        Launch(direction);
        AttackPerformed?.Invoke(direction);
    }

    internal void Launch(Vector2 direction)
    {
        var attackType = _attackTypeCreator.Get();
        attackType.transform.position = _attackPoint.transform.position;
        attackType.Initialize(_damage, direction, _mask);

        attackType.AttackEnded += ProcessAttackEnded;

        attackType.Run();
    }

    private bool IsCanAttack()
    {
        if (Time.time < _nextAttackTime)
            return false;

        return true;
    }

    private void ProcessAttackEnded(BaseAttackType attackType)
    {
        attackType.AttackEnded -= ProcessAttackEnded;

        _attackTypeCreator.Release(attackType);
    }
}
