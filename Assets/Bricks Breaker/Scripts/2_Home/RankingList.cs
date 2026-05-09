using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RankingList : MonoBehaviour
{
    [Header("Medals")]
    [SerializeField] private Image[] medalImages; // 0 - gold, 1 - silver, 2 - bronze

    [Header("Text Elements")]
    [SerializeField] private TextMeshProUGUI rankText;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI turnsText;

    [Header("Images")]
    [SerializeField] private Image flagImage;
    [SerializeField] private Image backgroundImage;

    [Header("Colors")]
    [SerializeField] private Color defaultNameColor = Color.white;
    [SerializeField] private Color playerNameColor = Color.yellow;
    [SerializeField] private Color defaultBackgroundColor = new Color(1, 1, 1, 0.1f);
    [SerializeField] private Color playerBackgroundColor = new Color(1, 1, 0, 0.2f);

    public void SetList(int rank, Sprite flag, string name, int score, int turns, bool isCurrentPlayer = false)
    {
        HideMedals();
        SetupRank(rank);
        SetupFlag(flag);
        SetupName(name, isCurrentPlayer);
        SetupScore(score);
        SetupTurns(turns);
        SetupBackground(isCurrentPlayer);

        gameObject.SetActive(true);
    }

    public void SetList(int rank, Sprite flag, string name, int score, int turns, bool isCurrentPlayer,
                        string customRankText, Color rankColor)
    {
        HideMedals();
        
        if (rank > 0 && rank <= 3 && medalImages != null && medalImages.Length >= rank)
        {
            ShowMedal(rank);
        }
        else if (rankText != null)
        {
            rankText.gameObject.SetActive(true);
            rankText.text = string.IsNullOrEmpty(customRankText) ? rank.ToString() : customRankText;
            rankText.color = rankColor;
        }

        SetupFlag(flag);
        SetupName(name, isCurrentPlayer);
        SetupScore(score);
        SetupTurns(turns);
        SetupBackground(isCurrentPlayer);

        gameObject.SetActive(true);
    }

    private void HideMedals()
    {
        if (medalImages == null) return;

        foreach (var medal in medalImages)
        {
            if (medal != null)
                medal.gameObject.SetActive(false);
        }
    }

    private void ShowMedal(int rank)
    {
        if (rankText != null)
            rankText.gameObject.SetActive(false);

        if (medalImages != null && medalImages.Length >= rank)
            medalImages[rank - 1].gameObject.SetActive(true);
    }

    private void SetupRank(int rank)
    {
        if (rank > 0 && rank <= 3)
        {
            ShowMedal(rank);
        }
        else if (rankText != null)
        {
            rankText.gameObject.SetActive(true);
            rankText.text = rank > 0 ? rank.ToString() : "-";
            rankText.color = Color.white;
        }
    }

    private void SetupFlag(Sprite flag)
    {
        if (flagImage == null) return;

        flagImage.sprite = flag;
        flagImage.gameObject.SetActive(flag != null);
    }

    private void SetupName(string name, bool isCurrentPlayer)
    {
        if (nameText == null) return;

        nameText.text = string.IsNullOrEmpty(name) ? "Unknown" : name;
        nameText.color = isCurrentPlayer ? playerNameColor : defaultNameColor;
    }

    private void SetupScore(int score)
    {
        if (scoreText == null) return;

        scoreText.text = score > 0 ? FormatScore(score) : "-";
    }

    private void SetupTurns(int turns)
    {
        if (turnsText == null) return;

        turnsText.text = turns > 0 ? turns.ToString() : "-";
    }

    private void SetupBackground(bool isCurrentPlayer)
    {
        if (backgroundImage == null) return;

        backgroundImage.color = isCurrentPlayer ? playerBackgroundColor : defaultBackgroundColor;
    }

    private string FormatScore(int score)
    {
        if (score >= 1000000)
            return (score / 1000000f).ToString("0.0") + "M";
        if (score >= 1000)
            return (score / 1000f).ToString("0.0") + "K";

        return score.ToString("N0");
    }
}