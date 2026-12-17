using UnityEngine;
using System.Collections;

public class EnemyAttackBehaviour : MonoBehaviour
{
    private Attack _attack;

    public void Initialize(Attack attack)
    {
        _attack = attack;
    }

    public void StartAttackingContiniously()
    {
        StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        var wait = new WaitForSeconds(_attack.Cooldown);
        while (enabled)
        {
            yield return wait;
            _attack.PerformAttack();
        }
    }
}
