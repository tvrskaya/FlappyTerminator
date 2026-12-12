using UnityEditor.Animations;
using UnityEngine;

[CreateAssetMenu(menuName = "Enemy/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [SerializeField] private Sprite _sprite;
    [SerializeField] private AnimatorController _animatorController;

    public Sprite View => _sprite;
    public AnimatorController AnimatorController => _animatorController;
}
