# Development state

The flock prototype is implemented and ready for hands-on playtesting in [FlockPrototype.unity](../Assets/Scenes/FlockPrototype.unity). The experiment is to find out whether controlling, growing, and losing members of a flying formation is enjoyable.

## Completed features

- Each run starts with a solo leader and four scene-placed recruits drifting left. Contact with the leader or any living follower recruits a bird automatically.
- Followers snap into a V behind the leader, alternating above and below in recruitment order. They move with the leader and receive the same flap event. Space flaps and E fires the leader’s weapon.
- Each bird has 5 HP. An enemy projectile damages only the bird it hits. A follower dies on ground contact or at zero HP, and survivors close the gap. Losing the leader ends the run. Restart restores the initial scene state.
- Projectiles launch from the configured attack point. Returned projectiles clear their previous firing state so they can fire again when reused.

## Current implementation status

- [SampleScene](../Assets/Scenes/SampleScene.unity) is the first enabled build scene and contains the single-bird game. [FlockPrototype](../Assets/Scenes/FlockPrototype.unity) is enabled second and shares the existing input, movement, damage, scoring, and restart systems.
- The prototype has scene-local combat tuning. Enemies have 3 HP, and leader and enemy projectiles deal 1 damage. Formation spacing, recruit drift speed, and leader movement are configurable in the Inspector.
- Unity 6000.6.7f1 automated Play Mode checks passed for recruitment through the leader and followers, V placement, jump dispatch, individual damage, follower removal, game over, restart, and loading SampleScene. A follow-up check verified bird and enemy shot launch and reuse of a pooled projectile. See [CurrentArchitecture.md](CurrentArchitecture.md) for component and scene details.

## Known issues and verification gaps

- The headless check invoked the jump method directly. Physical Space input, tap and hold behavior, and visual flap synchronization still need a manual check in the Unity Game view.
- The headless Editor logged an exception from Unity Search indexing during startup. The gameplay and projectile checks still passed.

## Unresolved decisions

- Decide after playtesting whether automatic recruitment and slot compaction make flock growth and loss easy to read and control.
- Decide when to bring the broader [game rules](GameRules.md) into scope. Accept-or-sacrifice choices, player-selected placement, rearrangement, and follower abilities remain design work. The current prototype uses automatic recruitment, automatic placement, and leader-only firing.

## Proposed next steps

1. Play several runs in the Game view. Tap and hold Space, recruit through both the leader and a follower, lose a follower, then lose the leader and restart. Check that the V remains readable in motion.
2. Record where recruits feel hard to reach, the formation becomes difficult to control, or follower losses are hard to notice. Use those observations to evaluate the existing spacing, drift speed, and movement settings.
3. Review the playtest findings with the game designer before expanding the prototype or changing its rules.
