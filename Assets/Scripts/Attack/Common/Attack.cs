using System;
using UnityEngine;

public class Attack : MonoBehaviour
{
    [SerializeField] private LayerMask _mask;
    [SerializeField] private AttackPoint _attackPoint;

    private AttackTypeCreator _attackTypeCreator;
    private AttackStats _attackStats;

    private float _nextAttackTime;

    public event Action AttackPerformed;

    public void Initialize(AttackTypeCreator attackCreator, AttackStats attackStats)
    {
        _attackTypeCreator = attackCreator;
        _attackStats = attackStats;
        _nextAttackTime = 0f;
    }

    public int Damage => _attackStats.Damage;
    public float Cooldown => _attackStats.Cooldown;

    public void PerformAttack()
    {
        if (IsCanAttack() == false)
            return;

        Vector2 direction = _attackPoint.transform.position - transform.position;
        _nextAttackTime = Time.time + Cooldown;
        Launch(direction);
        AttackPerformed?.Invoke();
    }

    private void Launch(Vector2 direction)
    {
        var attackType = _attackTypeCreator.Get();
        attackType.transform.position = _attackPoint.transform.position;
        attackType.Initialize(Damage, direction, _mask);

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
