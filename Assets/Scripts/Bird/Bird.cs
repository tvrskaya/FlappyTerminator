using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bird : MonoBehaviour
{
    [SerializeField] protected Attack _attack;
    [SerializeField] protected AttackTypeCreator _attackTypeCreator;
    [SerializeField] protected AttackStats _attackStats;
    [SerializeField] protected Health _health;
    [SerializeField] protected BirdAnimator _birdAnimator;

    public event Action BirdDied;

    protected virtual void Awake()
    {
    }

    protected virtual void Start()
    {
        _attack.Initialize(_attackTypeCreator, _attackStats);
    }

    protected virtual void OnEnable()
    {
        _health.HealthEnded += ProcessHealthEnded;
    }

    protected virtual void OnDisable()
    {
        _health.HealthEnded -= ProcessHealthEnded;
    }

    public void Reset()
    {
        _health.Reset();
    }

    protected void ProcessHealthEnded()
    {
        BirdDied?.Invoke();
    }
}
