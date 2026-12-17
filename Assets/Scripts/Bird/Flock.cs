using System.Collections.Generic;
using UnityEngine;

public class Flock : MonoBehaviour
{
    [SerializeField] private FlockLeader _leader;

    // TODO: Flock must not have responsibility of bird attack 
    [SerializeField] private AttackTypeCreator _projectileCreator;
    [SerializeField] private AttackStats _attackStats;

    [SerializeField, Min(0.01f)] private float _horizontalSpacing = 1.5f;
    [SerializeField, Min(0.01f)] private float _verticalSpacing = 0.9f;
    [SerializeField, Min(0.01f)] private float _slotMoveSpeed = 8f;

    private readonly List<FlockSlave> _members = new List<FlockSlave>();
    // private Rigidbody2D _leaderBody;
    private BirdMover _leaderMover;
    private bool _leaderDied;

    private void Awake()
    {
        // _leaderBody = _leader.GetComponent<Rigidbody2D>();
        _leaderMover = _leader.GetComponent<BirdMover>();
    }

    private void OnEnable()
    {
        _leader.LeaderAttacked += FireVolley;
        _leader.MemberDied += StopRecruiting;
        _leader.NewMemberTouched += ProcessNewFlockMemberTouched;
        _leader.MakeRecruited();
    }

    private void OnDisable()
    {
        _leader.LeaderAttacked -= FireVolley;
        _leader.MemberDied -= StopRecruiting;
        _leader.NewMemberTouched -= ProcessNewFlockMemberTouched;
        _leader.MakeUnrecruited();
    }

    private void FixedUpdate()
    {
        Vector2 currentAnchor = _leader.transform.position;
        Vector2 nextAnchor = _leaderMover.GetFormationAnchor();
        float maxCorrection = _slotMoveSpeed * Time.fixedDeltaTime;

        for (int index = 0; index < _members.Count; index++)
        {
            int row = index / 2 + 1;
            int side = index % 2 == 0 ? 1 : -1;
            var offset = new Vector2(-row * _horizontalSpacing, side * row * _verticalSpacing);
            _members[index].MoveToSlot(currentAnchor, nextAnchor, offset, maxCorrection);
        }
    }

    private void TryRecruit(FlockMember recruit)
    {
        if (recruit is FlockSlave == false)
            return;

        if (_leaderDied || !isActiveAndEnabled || Time.timeScale == 0f || recruit.IsRecruited)
            return;

        recruit.Join(_leader.gameObject.layer, _projectileCreator, _attackStats);
        recruit.MemberDied += ProcessFlockMemberDied;
        recruit.NewMemberTouched += ProcessNewFlockMemberTouched;

        _members.Add((FlockSlave)recruit);
    }

    private void Remove(FlockMember member)
    {
        if (member is FlockSlave)
            _members.Remove((FlockSlave)member);
    }

    private void ProcessFlockMemberDied(FlockMember member)
    {
        member.MemberDied -= ProcessFlockMemberDied;
        member.NewMemberTouched -= ProcessNewFlockMemberTouched;
        Remove(member);
    }

    private void ProcessNewFlockMemberTouched(FlockMember member)
    {
        TryRecruit(member);
    }

    private void StopRecruiting(FlockMember _)
    {
        _leaderDied = true;
    }

    private void FireVolley()
    {
        if (_leaderDied || Time.timeScale == 0f)
            return;

        Debug.Log("FIRE!!!");

        // foreach (FlockMember member in _members)
        //     member.FireVolleyShot();
    }
}
