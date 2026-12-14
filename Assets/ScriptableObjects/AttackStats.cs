using UnityEngine;

[CreateAssetMenu(menuName = "Attack/Attack Stats")]
public class AttackStats : ScriptableObject
{
    [SerializeField] private int _damage;
    [SerializeField] private float _cooldown;

    public int Damage => _damage;
    public float Cooldown => _cooldown;
}
