using UnityEngine;

public class FlockSlave : FlockMember, IFlockFormationMember
{
    [SerializeField] protected AttackTypeCreator _attackTypeCreator;
    [SerializeField] protected AttackStats _attackStats;

    private Rigidbody2D _body;

    Vector2 IFlockFormationMember.Position => _body.position;

    protected override void Awake()
    {
        _body = GetComponent<Rigidbody2D>();
        base.Awake();
    }

    protected override void Start()
    {
        _attack.Initialize(_attackTypeCreator, _attackStats);
        base.Start();
    }

    public void MoveToSlot(Vector2 currentAnchor, Vector2 nextAnchor, Vector2 slotOffset, float maxCorrection)
    {
        Vector2 currentOffset = _body.position - currentAnchor;
        Vector2 nextOffset = Vector2.MoveTowards(currentOffset, slotOffset, maxCorrection);
        _body.MovePosition(nextAnchor + nextOffset);
    }

    public void Attack()
    {
        _attack.PerformAttack();
    }
}
