using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(EnemyCreator))]
public class EnemyWaves : MonoBehaviour, IEnemyDeathSource
{
    [SerializeField] private Camera _camera;
    [SerializeField] private EnemyReturningArea _returningArea;
    [SerializeField] private AttackTypeCreator _attackTypeCreator;
    [SerializeField, Min(0.01f)] private float _waveInterval = 2f;
    [SerializeField, Min(1)] private int _enemiesPerWave = 3;
    [SerializeField, Min(0.01f)] private float _spawnSquareSize = 3f;
    [SerializeField, Min(0f)] private float _minimumFirstShotDelay = 0.25f;
    [SerializeField, Min(0f)] private float _maximumFirstShotDelay = 1f;

    private readonly HashSet<Enemy> _activeEnemies = new HashSet<Enemy>();
    private EnemyCreator _enemyCreator;

    public event Action EnemyDied;

    private void Awake()
    {
        _enemyCreator = GetComponent<EnemyCreator>();
    }

    private void OnValidate()
    {
        _maximumFirstShotDelay = Mathf.Max(_minimumFirstShotDelay, _maximumFirstShotDelay);
    }

    private void OnEnable()
    {
        _returningArea.CollisionDetected += ReturnEnemy;
        StartCoroutine(SpawnWaves());
    }

    private void OnDisable()
    {
        _returningArea.CollisionDetected -= ReturnEnemy;
        StopAllCoroutines();
        foreach (Enemy enemy in _activeEnemies)
        {
            if (enemy != null && _enemyCreator != null)
                _enemyCreator.Release(enemy);
        }
        _activeEnemies.Clear();
    }

    private IEnumerator SpawnWaves()
    {
        var wait = new WaitForSeconds(_waveInterval);
        while (enabled)
        {
            yield return wait;
            SpawnWave();
        }
    }

    private void SpawnWave()
    {
        Vector3 center = _camera.transform.position;
        float halfWidth = _camera.orthographicSize * _camera.aspect;
        float spawnLeft = center.x + halfWidth + 1f;
        float spawnBottom = center.y - _spawnSquareSize * 0.5f;
        _returningArea.SetBounds(center.x - halfWidth, center.y,
            Mathf.Max(_camera.orthographicSize * 2f, _spawnSquareSize));

        for (int index = 0; index < _enemiesPerWave; index++)
        {
            Enemy enemy = _enemyCreator.Get();
            float x = spawnLeft + Random.Range(0f, _spawnSquareSize);
            float y = spawnBottom + Random.Range(0f, _spawnSquareSize);
            enemy.transform.position = new Vector3(x, y, transform.position.z);
            _activeEnemies.Add(enemy);
            enemy.Initialize(_attackTypeCreator);
            enemy.StartWaveFlight(Random.Range(_minimumFirstShotDelay, _maximumFirstShotDelay), ProcessEnemyKilled);
        }
    }

    private void ReturnEnemy(Enemy enemy)
    {
        if (_activeEnemies.Remove(enemy))
            _enemyCreator.Release(enemy);
    }

    private void ProcessEnemyKilled(Enemy enemy)
    {
        if (!_activeEnemies.Contains(enemy))
            return;

        ReturnEnemy(enemy);
        EnemyDied?.Invoke();
    }
}
