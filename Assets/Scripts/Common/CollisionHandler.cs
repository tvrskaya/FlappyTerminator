using System;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class CollisionHandler<T> : MonoBehaviour
{
    public event Action<T> CollisionDetected;

    private void OnValidate()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out T interactable))
        {
            CollisionDetected?.Invoke(interactable);
        }
    }
}
