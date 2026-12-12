using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    private static readonly int MinHealth = 0;

    [SerializeField] private int _health;

    private int _initialHealth;

    public event Action HealthEnded;
    public event Action HealthChanged;

    public void Awake()
    {
        _initialHealth = _health;
    }

    public int Hp => _health;

    public void TakeDamage(int damage)
    {
        if (_health <= 0)
            return;

        _health = Math.Clamp(_health - damage, MinHealth, _initialHealth);

        HealthChanged?.Invoke();

        if (_health <= MinHealth)
            HealthEnded?.Invoke();
    }

    public void Reset()
    {
        _health = _initialHealth;
        
        HealthChanged?.Invoke();
    }
}
