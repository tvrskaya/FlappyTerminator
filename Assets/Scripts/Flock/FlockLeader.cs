using System;

public class FlockLeader : FlockMember
{
    private Attack _attack;

    public event Action LeaderAttacked;

    protected override void Awake()
    {
        _attack = GetComponent<Attack>();
        base.Awake();
    }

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
