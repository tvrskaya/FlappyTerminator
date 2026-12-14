using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class EntityRenderer : MonoBehaviour
{
    [SerializeField] private Sprite _sprite;
    [SerializeField] private EntityView _entityView;

    private SpriteRenderer _renderer;

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();

        if (_entityView == null)
            return;

        _sprite = _entityView.View;
        if (TryGetComponent(out Animator animator))
            animator.runtimeAnimatorController = _entityView.AnimatorController;
    }

    private void Start()
    {
        _renderer.sprite = _sprite;
    }

    public void Initialize(Sprite sprite)
    {
        _sprite = sprite;
        _renderer.sprite = _sprite;
    }
}
