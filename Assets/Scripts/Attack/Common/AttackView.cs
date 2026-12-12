using UnityEngine;

[CreateAssetMenu(menuName = "Attack/Attack View")]
public class AttackView : ScriptableObject
{
    [SerializeField] private Sprite _view;

    public Sprite View => _view;
}
