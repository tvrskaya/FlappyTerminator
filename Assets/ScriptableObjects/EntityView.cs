using UnityEngine;

[CreateAssetMenu(menuName = "Entity View")]
public class EntityView : ScriptableObject
{
    [SerializeField] private Sprite _sprite;
    [SerializeField] private RuntimeAnimatorController _animatorController;

    public Sprite View => _sprite;
    public RuntimeAnimatorController AnimatorController => _animatorController;
}
