using System.Collections.Generic;
using UnityEngine;

public class FlockFormation : MonoBehaviour
{
    [SerializeField] private MonoBehaviour _formationSource;
    [SerializeField] private Rigidbody2D _leaderBody;
    [SerializeField, Min(0.01f)] private float _horizontalSpacing = 1.5f;
    [SerializeField, Min(0.01f)] private float _verticalSpacing = 0.9f;
    [SerializeField, Min(0f)] private float _slotRadius = 0.15f;
    [SerializeField, Min(0f)] private float _maxReturnSpeed = 30f;
    [SerializeField, Min(0f)] private float _returnSpeedVariation = 5f;
    [SerializeField, Min(0f)] private float _maxSpeedDistance = 2.5f;

    private readonly Dictionary<IFlockFormationMember, float> _memberSpeeds =
        new Dictionary<IFlockFormationMember, float>();

    private IFlockFormationSource _source;

    private void Awake()
    {
        _source = _formationSource as IFlockFormationSource;
    }

    private void FixedUpdate()
    {
        if (_source == null || _formationSource == null || !_formationSource.isActiveAndEnabled || _leaderBody == null)
            return;

        Vector2 anchor = _leaderBody.position;
        float speedRampDistance = _maxSpeedDistance - _slotRadius;
        var members = _source.Members;

        for (int index = 0; index < members.Count; index++)
        {
            int row = index / 2 + 1;
            int side = index % 2 == 0 ? 1 : -1;
            var offset = new Vector2(-row * _horizontalSpacing, side * row * _verticalSpacing);
            IFlockFormationMember member = members[index];
            if (!_memberSpeeds.TryGetValue(member, out float maxReturnSpeed))
            {
                float minimumSpeed = Mathf.Max(0f, _maxReturnSpeed - _returnSpeedVariation);
                float maximumSpeed = _maxReturnSpeed + _returnSpeedVariation;
                maxReturnSpeed = Random.Range(minimumSpeed, maximumSpeed);
                _memberSpeeds.Add(member, maxReturnSpeed);
            }

            float distance = Vector2.Distance(member.Position, anchor + offset);
            float distanceOutsideSlot = distance - _slotRadius;
            if (distanceOutsideSlot <= 0f)
                continue;

            float speedFraction = speedRampDistance > 0f
                ? Mathf.Clamp01(distanceOutsideSlot / speedRampDistance)
                : 1f;
            float returnSpeed = maxReturnSpeed * speedFraction;
            float maxCorrection = Mathf.Min(distanceOutsideSlot, returnSpeed * Time.fixedDeltaTime);
            member.MoveToSlot(anchor, anchor, offset, maxCorrection);
        }

        if (_memberSpeeds.Count > members.Count)
            RemoveDepartedMembers(members);
    }

    private void RemoveDepartedMembers(IReadOnlyList<IFlockFormationMember> members)
    {
        var departedMembers = new HashSet<IFlockFormationMember>(_memberSpeeds.Keys);
        departedMembers.ExceptWith(members);

        foreach (IFlockFormationMember member in departedMembers)
            _memberSpeeds.Remove(member);
    }
}
