using UnityEngine;
using TMPro;

public class ScoreDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private bool isBestScore = true;
    [SerializeField] private string prefix = "";

    private void Start()
    {
        if (scoreText == null)
            scoreText = GetComponent<TextMeshProUGUI>();

        UpdateDisplay();
        ScoreManager.OnBestScoreUpdated += OnBestScoreUpdated;
    }

    private void OnDestroy()
    {
        ScoreManager.OnBestScoreUpdated -= OnBestScoreUpdated;
    }

    private void OnEnable()
    {
        UpdateDisplay();
    }

    private void OnBestScoreUpdated(int newScore)
    {
        UpdateDisplay();
    }

    public void UpdateDisplay()
    {
        if (scoreText != null && ScoreManager.Instance != null && isBestScore)
        {
            scoreText.text = prefix + Utility.ChangeThousandsSeparator(ScoreManager.Instance.GetBestScore());
        }
    }
}