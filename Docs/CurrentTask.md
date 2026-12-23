
Make enemy waves entity.
Every N seconds, spawn enemies beyond the right edge of the visible screen.
Enemies fly left across the screen. When they reach the collider beyond the left edge, it triggers their return. Make enemies implement IInteractable and give the collider the component
EnemyReturningArea with event that it touched enemy.
Set field of EnemyWaves to EnemyReturningArea. Send event from EnemyReturningArea to EnemyWaves whenever it touched enemy.
Enemies starts attacking after a little delay to randomize their attack.
Enemies spawned in random positions in square.

Contains EnemyPrefab.
Have params in inspector:
Timer to spawn wave.
Amount of enemies in wave.

EnemyWaves entity only responsible for:
Creating enemies
Removing them
Delay for enemy attack

