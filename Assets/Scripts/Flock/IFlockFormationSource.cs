using System.Collections.Generic;

public interface IFlockFormationSource
{
    IReadOnlyList<IFlockFormationMember> Members { get; }
}
