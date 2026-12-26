using UnityEngine;

public interface IFlockFormationMember
{
    Vector2 Position { get; }

    void MoveToSlot(Vector2 currentAnchor, Vector2 nextAnchor, Vector2 slotOffset, float maxCorrection);
}
