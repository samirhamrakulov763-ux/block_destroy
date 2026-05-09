using UnityEngine;
using TMPro;
using System;

public class ScoreManager : MonoBehaviour
{
    private static ScoreManager _instance;
    public static ScoreManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<ScoreManager>();
                if (_instance == null)
                {
                    GameObject obj = new GameObject("ScoreManager");
                    _instance = obj.AddComponent<ScoreManager>();
                    DontDestroyOnLoad(obj);
                }
            }
            return _instance;
        }
    }
    
    public int CurrentScore 
    { 
        get => PlayManager.Instance != null ? PlayManager.Instance.score : 0; 
        private set { if (PlayManager.Instance != null) PlayManager.Instance.score = value; }
    }
    
    public int CurrentTurn 
    { 
        get => PlayManager.Instance != null ? PlayManager.Instance.turn : 0; 
        private set { if (PlayManager.Instance != null) PlayManager.Instance.turn = value; }
    }
    
    public bool IsNewRecord { get; private set; }
    public static event Action<int> OnBestScoreUpdated;
    
    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    public void StartNewGame()
    {
        CurrentScore = 0;
        CurrentTurn = 0;
        IsNewRecord = false;
    }
    
    public void LoadGameFromSave()
    {
        CurrentScore = PlayerPrefs.GetInt("Save_Score", 0);
        CurrentTurn = PlayerPrefs.GetInt("Save_Turn", 0);
        IsNewRecord = false;
    }
    
    public void AddScore(int points) => CurrentScore += points;
    public void SetTurn(int turn) => CurrentTurn = turn;
    
    public void SaveGameResults()
    {
        int currentScore = CurrentScore;
        int currentTurn = CurrentTurn;
        int savedBestScore = GetBestScore();
        
        IsNewRecord = false;
        
        if (currentScore > savedBestScore)
        {
            IsNewRecord = true;
            PlayerPrefs.SetInt("BestScore", currentScore);
            OnBestScoreUpdated?.Invoke(currentScore);
            UpdateAllBestScoreUI();
        }
        
        int savedBestTurn = PlayerPrefs.GetInt("BestTurn", 0);
        if (currentTurn > savedBestTurn)
        {
            PlayerPrefs.SetInt("BestTurn", currentTurn);
        }
        
        PlayerPrefs.SetInt("Save_Score", currentScore);
        PlayerPrefs.SetInt("Save_Turn", currentTurn);
        PlayerPrefs.Save();
    }
    
    public int GetBestScore() => PlayerPrefs.GetInt("BestScore", 0);
    public int GetBestTurn() => PlayerPrefs.GetInt("BestTurn", 0);
    
    private void UpdateAllBestScoreUI()
    {
        var allTexts = FindObjectsByType<TextMeshProUGUI>(FindObjectsSortMode.None);
        int bestScore = GetBestScore();
        
        foreach (var text in allTexts)
        {
            if (text.name.Contains("BestScore") || text.name.Contains("bestScore"))
            {
                text.text = Utility.ChangeThousandsSeparator(bestScore);
            }
        }
    }
    
    public void UpdateBestScoreUI(TextMeshProUGUI textElement)
    {
        if (textElement != null)
        {
            textElement.text = Utility.ChangeThousandsSeparator(GetBestScore());
        }
    }
    
    public void ResetAllData()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        UpdateAllBestScoreUI();
    }
    
    void OnDestroy()
    {
        if (_instance == this) _instance = null;
    }
}