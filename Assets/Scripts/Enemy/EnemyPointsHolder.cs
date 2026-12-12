using UnityEngine;

public class EnemyPointsHolder : MonoBehaviour
{
    [SerializeField] private EnemyPoint[] _enemyPoints;

    public bool TryGetEmptyPoint(out EnemyPoint enemyPoint)
    {
        enemyPoint = null;
        foreach (var point in _enemyPoints)
        {
            if (point.HasEnemy() == false)
            {
                enemyPoint = point;
                break;
            }
        }

        return enemyPoint != null;
    }

    public void ReleasePointForEnemy(Enemy enemy)
    {
        foreach (var enemyPoint in _enemyPoints)
        {
            if (enemyPoint.HasThisEnemy(enemy))
            {
                enemyPoint.Reset();
                break;
            }
        }
    }
}
