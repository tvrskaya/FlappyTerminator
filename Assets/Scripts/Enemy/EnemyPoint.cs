using UnityEngine;

public class EnemyPoint : MonoBehaviour
{
    private Enemy _currentEnemy;

    public void SetEnemy(Enemy enemy)
    {
        _currentEnemy = enemy;
    }

    public bool HasEnemy()
    {
        return _currentEnemy != null;
    }
    
    public bool HasThisEnemy(Enemy enemy)
    {
        return enemy == _currentEnemy;
    }

    public void Reset()
    {
        _currentEnemy = null;
    }
}
