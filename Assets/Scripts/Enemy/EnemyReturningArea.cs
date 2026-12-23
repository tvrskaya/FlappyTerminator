using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class EnemyReturningArea : CollisionHandler<Enemy>
{
    public void SetBounds(float leftEdge, float centerY, float height)
    {
        BoxCollider2D area = GetComponent<BoxCollider2D>();
        transform.position = new Vector3(leftEdge - 2f, centerY, transform.position.z);
        area.size = new Vector2(2f, height + 2f);
    }
}
