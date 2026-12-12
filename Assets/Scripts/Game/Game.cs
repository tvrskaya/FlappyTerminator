using UnityEngine;
using UnityEngine.SceneManagement;

public class Game : MonoBehaviour
{
    private static bool _startImmediatelyAfterReload;

    [SerializeField] private ScoreView _scoreView;
    [SerializeField] private ScoreCounter _scoreCounter;

    [SerializeField] private Bird _bird;
    [SerializeField] private InputReader _inputReader;

    [SerializeField] private EnemySpawner _enemySpawner;

    [SerializeField] private StartScreen _startScreen;
    [SerializeField] private EndGameScreen _endGameScreen;
    
    private bool _isRestarting;

    private void OnEnable()
    {
        _bird.BirdDied += ProcessBirdDied;

        _enemySpawner.EnemyDied += _scoreCounter.IncrementScore;
        _scoreCounter.ScoreChanged += _scoreView.ProcessScoreUpdated;

        _startScreen.PlayButtonClicked += ProcessStartPressed;
        _endGameScreen.RestartButtonClicked += ProcessRestartPressed;
    }

    private void OnDisable()
    {
        _bird.BirdDied -= ProcessBirdDied;

        _enemySpawner.EnemyDied -= _scoreCounter.IncrementScore;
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
        _bird.Initialize(_inputReader);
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
        _bird.StopListeningToInput();
        Time.timeScale = 0f;
        _endGameScreen.Open();
    }
}
