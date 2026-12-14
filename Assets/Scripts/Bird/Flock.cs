using System.Collections.Generic;
using UnityEngine;

public class Flock : MonoBehaviour
{
    [SerializeField] private Bird _leader;
    [SerializeField] private Attack _leaderAttack;
    [SerializeField] private AttackTypeCreator _projectileCreator;
    [SerializeField] private AttackStats _attackStats;
    [SerializeField, Min(0.01f)] private float _horizontalSpacing = 1.5f;
    [SerializeField, Min(0.01f)] private float _verticalSpacing = 0.9f;

    private readonly List<FlockMember> _members = new List<FlockMember>();
    private Rigidbody2D _leaderBody;
    private BirdMover _leaderMover;
    private bool _leaderDied;

    private void Awake()
    {
        _leaderBody = _leader.GetComponent<Rigidbody2D>();
        _leaderMover = _leader.GetComponent<BirdMover>();
    }

    private void OnEnable()
    {
        _leader.Jumped += PlayFlapAnimations;
        _leader.BirdDied += StopRecruiting;
        _leaderAttack.AttackPerformed += FireVolley;
    }

    private void OnDisable()
    {
        _leader.Jumped -= PlayFlapAnimations;
        _leader.BirdDied -= StopRecruiting;
        _leaderAttack.AttackPerformed -= FireVolley;
    }

    private void FixedUpdate()
    {
        for (int index = 0; index < _members.Count; index++)
        {
            int row = index / 2 + 1;
            int side = index % 2 == 0 ? 1 : -1;
            var offset = new Vector2(-row * _horizontalSpacing, side * row * _verticalSpacing);
            _members[index].Follow(_leaderBody.position + offset);
        }
    }

    private void LateUpdate()
    {
        Quaternion rotation = _leaderMover.VisualRotation;

        foreach (FlockMember member in _members)
            member.SetVisualRotation(rotation);
    }

    public void TryRecruit(FlockMember recruit, Collider2D contact)
    {
        if (_leaderDied || !isActiveAndEnabled || Time.timeScale == 0f || recruit.IsRecruited)
            return;

        if (contact.attachedRigidbody != _leaderBody &&
            (!contact.TryGetComponent(out FlockMember member) || !_members.Contains(member)))
            return;

        recruit.Join(_leader.gameObject.layer, _projectileCreator, _attackStats);
        recruit.SetVisualRotation(_leaderMover.VisualRotation);
        _members.Add(recruit);
    }

    public void Remove(FlockMember member)
    {
        _members.Remove(member);
    }

    private void PlayFlapAnimations()
    {
        if (_leaderDied)
            return;

        Quaternion rotation = _leaderMover.VisualRotation;

        foreach (FlockMember member in _members)
        {
            member.SetVisualRotation(rotation);
            member.PlayFlapAnimation();
        }
    }

    private void StopRecruiting()
    {
        _leaderDied = true;
    }

    private void FireVolley(Vector2 direction)
    {
        if (_leaderDied || Time.timeScale == 0f)
            return;

        Quaternion rotation = _leaderMover.VisualRotation;

        foreach (FlockMember member in _members)
        {
            member.SetVisualRotation(rotation);
            member.FireVolleyShot(direction);
        }
    }
}
