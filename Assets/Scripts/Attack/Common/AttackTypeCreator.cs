using System.Collections.Generic;

public class AttackTypeCreator : ObjectCreator<BaseAttackType>
{
    private readonly Queue<BaseAttackType> _disabledAttacks = new();

    public void ReturnCompletedAttack(BaseAttackType attack)
    {
        if (attack.isActiveAndEnabled)
        {
            Release(attack);
            return;
        }

        // Wait for OnDisable to finish before changing the object's activation.
        _disabledAttacks.Enqueue(attack);
    }

    protected override void ActionOnGet(BaseAttackType attack)
    {
        attack.enabled = true;
        base.ActionOnGet(attack);
    }

    private void LateUpdate()
    {
        while (_disabledAttacks.Count > 0)
        {
            BaseAttackType attack = _disabledAttacks.Dequeue();

            if (attack != null)
            {
                Release(attack);
            }
        }
    }
}
