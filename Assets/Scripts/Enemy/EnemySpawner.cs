using System.Collections;
using System;
using UnityEngine;

public class EnemySpawner : MonoBehaviour, IEnemyDeathSource
{
    [SerializeField] private EnemyCreator _enemyCreator;
    [SerializeField] private AttackTypeCreator _attackTypeCreator;
    [SerializeField] private EnemyPointsHolder _enemyPointsHolder;
    [SerializeField] private float _spawnTimer = 2f;

    public event Action EnemyDied;

    private void Start()
    {
        StartCoroutine(EnemySpawnRoutine());
    }

    private IEnumerator EnemySpawnRoutine()
    {
        var wait = new WaitForSeconds(_spawnTimer);

        while (enabled)
        {
            yield return wait;

            if (_enemyPointsHolder.TryGetEmptyPoint(out EnemyPoint enemyPoint))
            {
                var enemy = _enemyCreator.Get();

                enemy.transform.position = transform.position;

                enemy.Initialize(_attackTypeCreator);

                enemyPoint.SetEnemy(enemy);

                enemy.EnemyDied += ProcessEnemyDied;

                enemy.MoveToPoint(enemyPoint.transform);
                enemy.StartAttacking();
            }
        }
    }

    private void ProcessEnemyDied(Enemy enemy)
    {
        enemy.EnemyDied -= ProcessEnemyDied;

        _enemyPointsHolder.ReleasePointForEnemy(enemy);

        Destroy(enemy.gameObject);
        
        EnemyDied?.Invoke();
    }
}
