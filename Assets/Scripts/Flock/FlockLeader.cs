using System;

public class FlockLeader : FlockMember
{
    public event Action LeaderAttacked;

    protected override void OnEnable()
    {
        _attack.AttackPerformed += ProcessLeaderAttack;
        base.OnEnable();
    }

    protected override void OnDisable()
    {
        _attack.AttackPerformed -= ProcessLeaderAttack;
        base.OnDisable();
    }

    public void MakeRecruited()
    {
        IsRecruited = true;
    }

    public void MakeUnrecruited()
    {
        IsRecruited = false;
    }

    private void ProcessLeaderAttack()
    {
        LeaderAttacked?.Invoke();
    }
}
