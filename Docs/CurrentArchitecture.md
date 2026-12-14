# FlappyTerminator architecture

[Build Settings](../ProjectSettings/EditorBuildSettings.asset) enables [SampleScene](../Assets/Scenes/SampleScene.unity) first and [FlockPrototype](../Assets/Scenes/FlockPrototype.unity) second. SampleScene contains the single-bird game. FlockPrototype uses the same game loop with a leader and four scene-placed recruits. [Prototype](../Assets/Scenes/Prototype.unity) is a separate camera-only scene outside the build list. Scene objects and prefabs connect gameplay components through serialized Inspector references.

## Modules

| Module | Responsibility |
| --- | --- |
| [Game](../Assets/Scripts/Game) | `Game` connects the bird, input reader, enemy spawner, score, and screens. It pauses scaled time on the start screen and after bird death. Play resumes time and connects input to the bird. Restart reloads the scene and starts the next run immediately. |
| [Bird](../Assets/Scripts/Bird) | `Bird` routes jump input to `BirdMover` and `BirdAnimator`, then emits `Jumped`. It routes attack input to `Attack` and disconnects input when disabled. `BirdMover` sets 2D rigidbody velocity and tilts the sprite. Ground contact or depleted health raises `BirdDied`. |
| [Flock](../Assets/Scripts/Bird/Flock.cs) | `Flock` stores followers in recruitment order, positions them relative to the leader’s rigidbody on each physics tick, and plays their flap animations on `Bird.Jumped`. [FlockMember](../Assets/Scripts/Bird/FlockMember.cs) handles recruit drift, contact, and follower death using a kinematic `Rigidbody2D`, a trigger collider, and its own `Health`. |
| [Attack](../Assets/Scripts/Attack) | Bird and enemy attacks use the scene’s shared `AttackTypeCreator` and [projectile prefab](../Assets/Prefabs/Projectile.prefab). `Attack` enforces cooldown, spawns at `AttackPoint`, and aims from the shooter toward that point. A projectile damages the first target with `Health` on an allowed layer. On hit or expiry, the attack clears its coroutine reference before returning the projectile to the pool so it can fire again. |
| [Enemy](../Assets/Scripts/Enemy) | `EnemySpawner` periodically checks for the first free slot among three scene markers. It obtains an enemy through `EnemyCreator` and sends it toward the slot with `EnemyMover`. An initialized enemy fires on a timer. On death, the spawner frees the slot, destroys the instance, and emits `EnemyDied`. |
| [Environment](../Assets/Scripts/Environment) | `GroundMover` scrolls and wraps the ground. `Ground` implements `IInteractable` so the bird’s trigger handler can recognize it. The scene’s `CameraFollower` component has its movement code commented out. |
| [Common](../Assets/Scripts/Common) | `InputReader` polls the Jump and Attack actions every frame while held. Shared components provide health events, typed 2D trigger detection, sprite setup, scoring, and prefab allocation. |
| [UI](../Assets/Scripts/UI) | `StartScreen` and `EndGameScreen` publish Play and Restart button events. Their shared `Window` controls visibility and raycast blocking. `ScoreView` displays the score through TextMeshPro. |

## Runtime flow

1. Play closes the start screen, resumes scaled time, and connects player input. The [input action asset](../Assets/Input.inputactions) binds **Space** to Jump and **E** to Attack.
2. The leader flaps or fires while enemies spawn and fire on timers. Leader projectiles target the Enemy layer, and enemy projectiles target the Player layer. Followers flap on the leader’s jump event. Firing stays with the leader.
3. In FlockPrototype, recruits drift left until they touch the leader or a living follower. The recruit joins immediately, switches to the Player layer, and snaps into position on the next physics tick. Slots alternate above and below the leader, starting above, with each pair farther back.
4. An enemy projectile damages only the flock member it hits. A follower that touches the ground or reaches zero health is removed, and the survivors close the gap in recruitment order. When an enemy dies, `Game` routes `EnemyDied` to `ScoreCounter`, which adds one point and updates `ScoreView`.
5. When the leader hits the ground or runs out of health, `Game` pauses scaled time and opens the end screen. Restart reloads the current scene and starts the next run immediately, resetting the flock, health, score, and enemy slots.

## Configuration

- SampleScene uses the original [bird attack stats](../Assets/Scripts/Bird/BirdAttackStats.asset), [enemy attack stats](../Assets/Scripts/Enemy/EnemyAttackStats.asset), and [enemy prefab](../Assets/Prefabs/Enemy.prefab).
- FlockPrototype gives the leader and each recruit 5 HP. Its [enemy prefab variant](../Assets/Prefabs/FlockPrototype/PrototypeEnemy.prefab) gives enemies 3 HP. Its [leader](../Assets/Prefabs/FlockPrototype/LeaderAttackStats.asset) and [enemy](../Assets/Prefabs/FlockPrototype/EnemyAttackStats.asset) attack assets set projectile damage to 1.
- Tune horizontal and vertical slot spacing on `Flock`, recruit drift speed on each `FlockMember`, and jump force and movement speed on the leader’s `BirdMover`.
- [Enemy data](../Assets/Scripts/Enemy/EnemyData.asset) supplies the enemy sprite and animator controller. [Projectile view](../Assets/Scripts/Attack/Projectile/ProjectileView.asset) supplies the projectile sprite. The projectile prefab holds speed and lifetime.
