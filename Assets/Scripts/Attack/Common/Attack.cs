using UnityEngine;

public class Attack : MonoBehaviour
{
    [SerializeField] private LayerMask _mask;
    [SerializeField] private AttackPoint _attackPoint;
    
    private AttackTypeCreator _attackTypeCreator;

    private int _damage;
    private float _cooldown;
    private float _nextAttackTime;

    public void Initialize(AttackTypeCreator attackCreator, int damage, float cooldown)
    {
        _attackTypeCreator = attackCreator;
        _damage = damage;
        _cooldown = cooldown;
        _nextAttackTime = Time.time;
    }

    public void PerformAttack()
    {
        if (IsCanAttack() == false)
            return;

        var attackType = _attackTypeCreator.Get();

        attackType.transform.position = transform.position;

        var direction = _attackPoint.transform.position - transform.position;
        attackType.Initialize(_damage, direction, _mask);

        attackType.AttackEnded += ProcessAttackEnded;

        _nextAttackTime = Time.time + _cooldown;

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

        _attackTypeCreator.ReturnCompletedAttack(attackType);
    }
}
