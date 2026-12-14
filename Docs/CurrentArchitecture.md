# FlappyTerminator architecture

[Build Settings](../ProjectSettings/EditorBuildSettings.asset) enables [SampleScene](../Assets/Scenes/SampleScene.unity) first and [FlockPrototype](../Assets/Scenes/FlockPrototype.unity) second. The scenes share the run lifecycle, projectile system, enemy spawning, and score UI. Scene objects and prefabs connect these components through serialized Inspector references. [Prototype](../Assets/Scenes/Prototype.unity) is a separate camera-only scene outside the build list.

| Scene | Controls and movement | Ground |
| --- | --- | --- |
| SampleScene | The `Main` input map binds **Space** to jump and **E** to fire. `BirdJumpMover` applies jump velocity and pitches the bird up, then eases the sprite nose-down between jumps. | `GroundMover` scrolls and wraps the ground. Ground contact ends the run. |
| FlockPrototype | The `FlockPrototype` input map reads mouse position and held **LMB**. `BirdMover` projects the cursor onto the bird's plane and moves the kinematic leader toward that point on physics ticks. The leader stays inside the camera bounds. Followers keep their formation offsets and can extend outside the view. Birds face right throughout movement. | The `GroundMover` object and its ground child are inactive. |

## Run lifecycle and input

- [Game](../Assets/Scripts/Game/Game.cs) pauses scaled time on the start screen. Play resumes time and connects the scene's [InputReader](../Assets/Scripts/Common/InputReader.cs) to [Bird](../Assets/Scripts/Bird/Bird.cs). The reader polls its selected map from the shared [input action asset](../Assets/Input.inputactions). The prototype reader skips movement and fire input while paused.
- `Bird` routes prototype pointer coordinates to [BirdMover](../Assets/Scripts/Bird/BirdMover.cs), legacy jump input to [BirdJumpMover](../Assets/Scripts/Bird/BirdJumpMover.cs) and `BirdAnimator`, and attack input to `Attack`.
- Depleting the leader's health ends the run. `Game` pauses scaled time and opens the end screen. Restart reloads the current scene and starts the next run immediately, resetting the flock, health, score, and enemy slots.

## Formation and combat

- FlockPrototype starts with a solo leader and four scene-placed recruits drifting left. Contact with the leader or a living follower automatically recruits a bird, switches it to the Player layer, and gives it the next slot in the V. [Flock](../Assets/Scripts/Bird/Flock.cs) positions followers each physics tick using the leader's next movement position. Slots alternate above and below the leader, with successive pairs farther back.
- Holding **LMB** fires one projectile per living flock bird on the leader's 0.5-second cooldown. The leader's successful shot triggers the volley. Each follower fires straight ahead from its own attack point in the same direction as the leader. Release stops new volleys. Recruits join on the next volley, and followers that run out of health are removed immediately. Surviving followers close the gap in recruitment order.
- Bird and enemy [attacks](../Assets/Scripts/Attack) share the scene's projectile pool. Each projectile damages the first target with `Health` on an allowed layer. Bird shots target Enemy, and enemy shots target Player. Projectiles return to the pool on hit or expiry.
- [EnemySpawner](../Assets/Scripts/Enemy/EnemySpawner.cs) checks for an empty slot among three scene markers and sends each new enemy to its assigned slot. Each enemy fires on its own timer. On enemy death, the spawner frees the slot and emits `EnemyDied`. `Game` routes that event to `ScoreCounter`, which adds one point and updates the TextMeshPro score.

## Assets and tuning

- [EntityView](../Assets/ScriptableObjects/EntityView.cs) stores a sprite and runtime animator controller. [RavenView](../Assets/ScriptableObjects/Birds/RavenView.asset) supplies visuals for the player in SampleScene and all five birds in FlockPrototype through `EntityRenderer`. The base enemy prefab and prototype variant share [EnemyData](../Assets/ScriptableObjects/Enemies/EnemyData.asset), which is also an `EntityView`.
- In FlockPrototype, the leader and each recruit have 5 HP. The [prototype enemy](../Assets/Prefabs/FlockPrototype/PrototypeEnemy.prefab) has 3 HP. The [flock attack stats](../Assets/Prefabs/FlockPrototype/LeaderAttackStats.asset) and [enemy attack stats](../Assets/Prefabs/FlockPrototype/EnemyAttackStats.asset) both deal 1 damage per shot.
- Use the Inspector to tune pointer follow speed and camera edge padding on `BirdMover`, horizontal and vertical spacing on `Flock`, and drift speed on each [FlockMember](../Assets/Scripts/Bird/FlockMember.cs). SampleScene's jump and tilt settings live on `BirdJumpMover`. Projectile speed and lifetime live on the [projectile prefab](../Assets/Prefabs/Projectile.prefab).
