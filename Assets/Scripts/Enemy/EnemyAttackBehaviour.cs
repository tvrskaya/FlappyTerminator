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
        StartAttackingContiniously(_attack.Cooldown);
    }

    public void StartAttackingContiniously(float firstShotDelay)
    {
        StartCoroutine(AttackRoutine(firstShotDelay));
    }

    private IEnumerator AttackRoutine(float firstShotDelay)
    {
        yield return new WaitForSeconds(firstShotDelay);
        var wait = new WaitForSeconds(_attack.Cooldown);
        while (enabled)
        {
            _attack.PerformAttack();
            yield return wait;
        }
    }
}
