using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class Game : MonoBehaviour
{
    private static bool _startImmediatelyAfterReload;

    [SerializeField] private ScoreView _scoreView;
    [SerializeField] private ScoreCounter _scoreCounter;

    [FormerlySerializedAs("_bird")]
    [SerializeField] private Bird _playerBird;
    [SerializeField] private InputReader _inputReader;

    [FormerlySerializedAs("_enemySpawner")]
    [SerializeField] private MonoBehaviour _enemyDeathPublisher;
    private IEnemyDeathSource _enemyDeathSource;

    [SerializeField] private StartScreen _startScreen;
    [SerializeField] private EndGameScreen _endGameScreen;
    
    private bool _isRestarting;

    private void OnEnable()
    {
        _enemyDeathSource = (IEnemyDeathSource)_enemyDeathPublisher;
        _playerBird.BirdDied += ProcessBirdDied;

        _enemyDeathSource.EnemyDied += _scoreCounter.IncrementScore;
        _scoreCounter.ScoreChanged += _scoreView.ProcessScoreUpdated;

        _startScreen.PlayButtonClicked += ProcessStartPressed;
        _endGameScreen.RestartButtonClicked += ProcessRestartPressed;
    }

    private void OnDisable()
    {
        _playerBird.BirdDied -= ProcessBirdDied;

        _enemyDeathSource.EnemyDied -= _scoreCounter.IncrementScore;
        _scoreCounter.ScoreChanged -= _scoreView.ProcessScoreUpdated;

        _startScreen.PlayButtonClicked -= ProcessStartPressed;
        _endGameScreen.RestartButtonClicked -= ProcessRestartPressed;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetRestartState()
    {
        _startImmediatelyAfterReload = false;
    }

    private void Start()
    {
        _endGameScreen.Close();

        if (_startImmediatelyAfterReload)
        {
            _startImmediatelyAfterReload = false;
            ProcessStartPressed();
            return;
        }

        Time.timeScale = 0f;
        _startScreen.Open();
    }

    private void ProcessStartPressed()
    {
        Time.timeScale = 1;
        _startScreen.Close();
    }

    private void ProcessRestartPressed()
    {
        if (_isRestarting)
            return;

        _isRestarting = true;
        _startImmediatelyAfterReload = true;
        _endGameScreen.Close();

        SceneManager.LoadSceneAsync(gameObject.scene.buildIndex, LoadSceneMode.Single);
    }

    private void ProcessBirdDied()
    {
        Time.timeScale = 0f;
        _endGameScreen.Open();
    }
}
