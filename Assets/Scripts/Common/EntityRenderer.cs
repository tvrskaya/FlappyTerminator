using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class EntityRenderer : MonoBehaviour
{
    [SerializeField] private Sprite _sprite;

    private SpriteRenderer _renderer;

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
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
