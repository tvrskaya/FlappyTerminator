using System.Collections;
using System;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private EnemyCreator _enemyCreator;
    [SerializeField] private AttackTypeCreator _attackTypeCreator;
    [SerializeField] private EnemyPointsHolder _enemyPointsHolder;
    [SerializeField] private float _spawnTimer = 2f;

    private Coroutine _spawnRoutine;

    public event Action EnemyDied;

    private void OnEnable()
    {
        _spawnRoutine = StartCoroutine(EnemySpawnRoutine());
    }

    private void OnDisable()
    {
        if (_spawnRoutine != null)
        {
            StopCoroutine(_spawnRoutine);
            _spawnRoutine = null;
        }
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
            }
        }
    }

    private void ProcessEnemyDied(Enemy enemy)
    {
        enemy.EnemyDied -= ProcessEnemyDied;

        _enemyPointsHolder.ReleasePointForEnemy(enemy);

        _enemyCreator.Release(enemy);
        
        EnemyDied?.Invoke();
    }
}
