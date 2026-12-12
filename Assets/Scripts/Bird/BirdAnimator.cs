using UnityEngine;

public class BirdAnimator : MonoBehaviour
{
    private static readonly string FlapTriggerName = "Flap";

    [SerializeField] private Animator _animator;

    public void PlayFlapAnimation()
    {
        _animator.SetTrigger(FlapTriggerName);
    }
}
