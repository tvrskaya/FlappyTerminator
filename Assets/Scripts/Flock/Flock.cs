using System.Collections.Generic;
using UnityEngine;

public class Flock : MonoBehaviour, IFlockFormationSource
{
    [SerializeField] private FlockLeader _leader;

    private readonly List<FlockSlave> _members = new List<FlockSlave>();
    private bool _leaderDied;

    IReadOnlyList<IFlockFormationMember> IFlockFormationSource.Members => _members;

    private void OnEnable()
    {
        _leader.MemberDied += StopRecruiting;
        _leader.NewMemberTouched += ProcessNewFlockMemberTouched;
        _leader.MakeRecruited();
    }

    private void OnDisable()
    {
        _leader.MemberDied -= StopRecruiting;
        _leader.NewMemberTouched -= ProcessNewFlockMemberTouched;
        _leader.MakeUnrecruited();
    }

    private void TryRecruit(FlockMember recruit)
    {
        if (recruit is FlockSlave == false)
            return;

        if (_leaderDied || !isActiveAndEnabled || Time.timeScale == 0f || recruit.IsRecruited)
            return;

        recruit.Join(_leader.gameObject.layer);
        recruit.MemberDied += ProcessFlockMemberDied;
        recruit.NewMemberTouched += ProcessNewFlockMemberTouched;

        _leader.LeaderAttacked += ((FlockSlave)recruit).Attack;

        _members.Add((FlockSlave)recruit);
    }

    private void Remove(FlockSlave member)
    {
        _members.Remove(member);
    }

    private void ProcessFlockMemberDied(FlockMember member)
    {
        member.MemberDied -= ProcessFlockMemberDied;
        member.NewMemberTouched -= ProcessNewFlockMemberTouched;

        _leader.LeaderAttacked -= ((FlockSlave)member).Attack;

        Remove((FlockSlave)member);
    }

    private void ProcessNewFlockMemberTouched(FlockMember member)
    {
        TryRecruit(member);
    }

    private void StopRecruiting(FlockMember _)
    {
        _leaderDied = true;
    }
}
