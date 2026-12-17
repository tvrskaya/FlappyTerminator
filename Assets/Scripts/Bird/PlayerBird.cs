
public class PlayerBird : Bird
{
    private BirdMover _birdMover;
    private InputReader _inputReader;

    protected override void Awake()
    {
        _birdMover = GetComponent<BirdMover>();
        _inputReader = GetComponent<InputReader>();
        base.Awake();
    }

    protected override void OnEnable()
    {
        _inputReader.AttackPressed += _attack.PerformAttack;
        _inputReader.PointerPositionRead += _birdMover.SetPointerPosition;
        base.OnEnable();
    }

    protected override void OnDisable()
    {
        _health.HealthEnded -= ProcessHealthEnded;
        DisconnectInput();
        base.OnDisable();
    }

    protected void DisconnectInput()
    {
        if (_inputReader == null)
            return;

        _inputReader.AttackPressed -= _attack.PerformAttack;
        _inputReader.PointerPositionRead -= _birdMover.SetPointerPosition;
        _inputReader = null;
    }
}
