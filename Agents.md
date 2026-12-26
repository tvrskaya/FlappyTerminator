# Development Rules

## Authority
- The human owns all game design decisions.
- Do not invent gameplay mechanics, restrictions, interactions or balancing rules.
- If a gameplay requirement is ambiguous, ask before implementing it.
- Discuss technical implementation before coding.

## Implementation
- Inspect existing systems before creating new ones. Do not duplicate functionality that already exists.
- Do not modify unrelated systems.
- Do not perform unsolicited refactoring.
- Expose gameplay tuning parameters in the Unity Inspector where practical.
- Do not inherit if there is no "is A" relations.
- Before implementing, list for each new or changed component its single responsibility in one sentence. If the sentence needs "and", split the component.
- Do not change access modifiers of existing members. Use protected only in classes you create, and only when a justified inheritance requires it.
- If reuse requires access that doesn't exist, propose options (event, interface, wrapper component) and wait for my decision.
- We do not use internal keyword in this project.
- Every component introduce one responsibility. Make interfaces if different behaviour of the same component is needed.
- Components communicate via C# event Action events or interfaces. Do not reference concrete component classes of other systems directly; depend on interfaces or subscribe to events. Never use SendMessage, Find, or string-based lookups. 
- Subscribe in OnEnable and unsubscribe in OnDisable. Never leave a subscription without a matching unsubscription.
- Introduce interfaces when more than one realization of the same functionality is needed.
- If a rule blocks the implementation, stop and report the conflict. Do not work around it.
- Components do not process collisions, they use separated component for that which sends events.
- Action events always public. Entity maintainer is responsible for controll those events.


## Workflow
1. Analyze the requested feature and existing implementation.
2. Identify missing gameplay decisions and possible conflicts.
3. Discuss about technical realization: from components relationships to concrete concepts in individual parts of code.
4. If you need to expand existing components functionality or responsibility, propose options and wait for my decision.
5. Propose a behavioral specification.
6. Propose me list of new components, list of changes in current components, list of relations between component, events publishers and listeners.  
7. Wait for approval before modifying code.
8. Implement only the approved scope.
9. Report changed files, assumptions, tests and manual verification steps.
10. Do not inspect files from .codexignore without approval for tokens saving reason.

## Priorities
- Controllability over autonomy.
- Small, reversible changes over large rewrites.
- Explicit requirements over inferred intentions.


## Good code examples:
1. Events using

Systems has chains of events:

public class EnemyWaves : MonoBehaviour
{
    [SerializeField] private EnemyCreator _enemyPool;

    [SerializeField] private float _wavesCreationFrequency;
    [SerializeField] private int _enemyAmountInWave;

    public event Action EnemyKilled;

    private IEnumerator EnemyCreatorRoutine()
    {
        var wait = new WaitForSeconds(_wavesCreationFrequency);

        while (enabled)
        {
            return wait;

            for (int i = 0; i < _enemyAmountInWave; ++i)
            {
                var enemy = _enemyPool.Get();
                // init enemy
                enemy.EnemyDied += ProcessEnemyDied;
            }
        }
    }

    private void ProcessEnemyDied(Enemy enemy)
    {
        enemy.EnemyDied -= ProcessEnemyDied;
        EnemyKilled?.Invoke();
        _enemyPool.Release(enemy);
    }
}

public class Enemy : MonoBehaviour
{
    private Health _health;

    public event Action<Enemy> EnemyDied;

    private void OnEnable()
    {
        _health.HealthEnded += ProcessHealthEnded;
    }

    private void OnDisable()
    {
        _health.HealthEnded -= ProcessHealthEnded;
    }

    private void ProcessHealthEnded()
    {
        EnemyDied?.Invoke();
    }
}

2. Logic bottleneck
All systems intersected in one place.

public class Game : MonoBehaviour
{
    [SerializeField] private ScoreCounter _scoreCounter;
    [SerializeField] private EnemyWaves _enemyWaves;

    private void OnEnable()
    {
        _enemyWaves.EnemyKilled += _scoreCounter.IncrementScore;
    } 

    private void OnDisable()
    {
        _enemyWaves.EnemyKilled -= _scoreCounter.IncrementScore;
    } 
}

3. Never use raw GetComponent

public class EnemyMover : MonoBehaviour
{
    [SerializeField] private float _moveSpeed;

    private Rigidbody2D _rgbody2d;

    private Coroutine _moveToPointRoutine;

    private void Awake()
    {
        _rgbody2d = GetComponent<Rigidbody2D>();
    }

    public void FlyLeft()
    {
        _rgbody2d.linearVelocity = Vector2.left * _moveSpeed;
    }
}

4. Never use raw while

public class EnemyWaves : MonoBehaviour
{
    private IEnumerator SpawnWaves()
    {
        var wait = new WaitForSeconds(_waveInterval);

        while (disable) // NOT WHILE TRUE!!!
        {
            yield return wait;
            SpawnWave();
        }
    }
}

4. Never use yield return new in cycles

public class EnemyWaves : MonoBehaviour
{
    private IEnumerator SpawnWaves()
    {
        var wait = new WaitForSeconds(_waveInterval); // INIT IT HERE!!!!!!!!!!!

        while (disable)
        {
            yield return wait;
            SpawnWave();
        }
    }
}
