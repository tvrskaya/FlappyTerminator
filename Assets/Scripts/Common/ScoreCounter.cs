using UnityEngine;
using System;

public class ScoreCounter : MonoBehaviour
{
    public event Action<int> ScoreChanged;

    public int Score { get; private set; }

    public void IncrementScore()
    {
        Score += 1;
        ScoreChanged?.Invoke(Score);
    }
}
