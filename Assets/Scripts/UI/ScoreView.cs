using TMPro;
using UnityEngine;

public class ScoreView : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;

    public void ProcessScoreUpdated(int newScore)
    {
        _text.text = $"{newScore}";
    }
}
