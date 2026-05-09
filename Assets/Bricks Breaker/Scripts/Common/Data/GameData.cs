using UnityEngine;
using System.Collections.Generic;
using System;

public static class GameData 
{
    // ===== ОСНОВНЫЕ ДАННЫЕ =====
    public static int BestScore
    {
        get => PlayerPrefs.GetInt("BestScore", 0);
        set
        {
            if (value > BestScore)
                PlayerPrefs.SetInt("BestScore", value);
        }
    }

    public static int BestTurn
    {
        get => PlayerPrefs.GetInt("BestTurn", 0);
        set
        {
            if (value > BestTurn)
                PlayerPrefs.SetInt("BestTurn", value);
        }
    }

    public static float PlayerExp
    {
        get => PlayerPrefs.GetFloat("PlayerExp", 0);
        set => PlayerPrefs.SetFloat("PlayerExp", value);
    }

    public static float PlayerMaxExp => PlayerLevel + ((PlayerLevel - 1) * 5) * (PlayerLevel * 500);

    public static int PlayerLevel
    {
        get => PlayerPrefs.GetInt("PlayerLevel", 1);
        set => PlayerPrefs.SetInt("PlayerLevel", value);
    }

    public static int ReviewCount
    {
        get => PlayerPrefs.GetInt("ReviewCount", 0);
        set => PlayerPrefs.SetInt("ReviewCount", value);
    }

    public static bool ReviewSuccess
    {
        get => PlayerPrefs2.GetBool("ReviewSuccess");
        set => PlayerPrefs2.SetBool("ReviewSuccess", value);
    }

    public static int Save_Turn
    {
        get => PlayerPrefs.GetInt("Save_Turn", 0);
        set => PlayerPrefs.SetInt("Save_Turn", value);
    }

    public static int Save_Score
    {
        get => PlayerPrefs.GetInt("Save_Score", 0);
        set => PlayerPrefs.SetInt("Save_Score", value);
    }
    
    public static int Turn
    {
        get => PlayerPrefs.GetInt("Turn", 0);
        set => PlayerPrefs.SetInt("Turn", value);
    }

    public static int Score
    {
        get => PlayerPrefs.GetInt("Score", 0);
        set => PlayerPrefs.SetInt("Score", value);
    }

    public static int Select_Icon
    {
        get => PlayerPrefs.GetInt("Select_Icon", 0);
        set => PlayerPrefs.SetInt("Select_Icon", value);
    }

    public static int CountPlay
    {
        get => PlayerPrefs.GetInt("CountPlay", 0);
        set => PlayerPrefs.SetInt("CountPlay", value);
    }

    public static int CountBreakBricks
    {
        get => PlayerPrefs.GetInt("CountBreakBricks", 0);
        set => PlayerPrefs.SetInt("CountBreakBricks", value);
    }

    public static int CountAllClear
    {
        get => PlayerPrefs.GetInt("CountAllClear", 0);
        set => PlayerPrefs.SetInt("CountAllClear", value);
    }

    public static int CountLuckyBonus
    {
        get => PlayerPrefs.GetInt("CountLuckyBonus", 0);
        set => PlayerPrefs.SetInt("CountLuckyBonus", value);
    }

    public static int CountHighestCombo
    {
        get => PlayerPrefs.GetInt("CountHighestCombo", 0);
        set => PlayerPrefs.SetInt("CountHighestCombo", value);
    }

    public static void SaveData()
    {
        if (PlayManager.Instance != null)
        {
            CountPlay += PlayManager.Instance.countPlay;
            CountBreakBricks += PlayManager.Instance.countBreakeBrick;
            CountAllClear += PlayManager.Instance.countAllClear;
            CountLuckyBonus += PlayManager.Instance.countLuckyBonus;
            
            if (PlayManager.Instance.countHighestCombo > CountHighestCombo)
                CountHighestCombo = PlayManager.Instance.countHighestCombo;
        }
        PlayerPrefs.Save();
    }

    public static int BgmCount
    {
        get => PlayerPrefs.GetInt("BgmCount", 0);
        set => PlayerPrefs.SetInt("BgmCount", value);
    }

    public static bool RandomADs
    {
        get => PlayerPrefs2.GetBool("RandomADs");
        set => PlayerPrefs2.SetBool("RandomADs", value);
    }

    public static string CountryCode
    {
        get => PlayerPrefs.GetString("CountryCode", "us");
        set => PlayerPrefs.SetString("CountryCode", value);
    }

    public static string NickName
    {
        get => PlayerPrefs.GetString("NickName", "");
        set => PlayerPrefs.SetString("NickName", value);
    }

    public static bool HapticOff
    {
        get => PlayerPrefs2.GetBool("HapticOff");
        set => PlayerPrefs2.SetBool("HapticOff", value);
    }

    public static bool AutoLogin
    {
        get => PlayerPrefs2.GetBool("AutoLogin");
        set => PlayerPrefs2.SetBool("AutoLogin", value);
    }

    public static int Coin
    {
        get => PlayerPrefs.GetInt("Coin", 9999999);  // 👈 9999999 монет при старте
        set
        {
            PlayerPrefs.SetInt("Coin", value);
            PlayManager.Instance?.commonUI?._CoinGem?.SetCoin();
        }
    }

    public static int Gem
    {
        get => PlayerPrefs.GetInt("Gem", 9999999);   // 👈 9999999 алмазов при старте
        set
        {
            PlayerPrefs.SetInt("Gem", value);
            PlayManager.Instance?.commonUI?._CoinGem?.SetGem();
        }
    }

    public static int SelectBallNum
    {
        get => PlayerPrefs.GetInt("SelectBallNum", 0);
        set => PlayerPrefs.SetInt("SelectBallNum", value);
    }

    // ===== ЛОКАЛЬНЫЙ РЕЙТИНГ =====
    private static List<RankingData> _cachedRankings;
    public static List<RankingData> CachedRankings
    {
        get
        {
            if (_cachedRankings == null)
                CreateSampleRankings();
            return _cachedRankings;
        }
    }

    public static void SaveLocalScore(int score)
    {
        if (score > BestScore)
        {
            BestScore = score;
            UpdateLocalRankings();
        }
    }

    private static void UpdateLocalRankings()
    {
        CreateSampleRankings();
    }

    public static void CreateSampleRankings()
    {
        var rankings = new List<RankingData>
        {
            new RankingData { rank = 1, userName = "🏆 Champion", score = 50000, countryCode = "us", turns = 300 },
            new RankingData { rank = 2, userName = "🥈 ProGamer", score = 35000, countryCode = "kr", turns = 250 },
            new RankingData { rank = 3, userName = "🥉 Player3", score = 28000, countryCode = "jp", turns = 200 },
            new RankingData { rank = 4, userName = "Player4", score = 22000, countryCode = "cn", turns = 180 },
            new RankingData { rank = 5, userName = "Player5", score = 18000, countryCode = "ru", turns = 150 }
        };

        if (!string.IsNullOrEmpty(NickName) && BestScore > 0)
        {
            int playerRank = 6;
            for (int i = 0; i < rankings.Count; i++)
            {
                if (BestScore > rankings[i].score)
                {
                    playerRank = i + 1;
                    break;
                }
            }

            if (playerRank <= 5)
            {
                rankings.Insert(playerRank - 1, new RankingData
                {
                    rank = playerRank,
                    userName = NickName,
                    score = BestScore,
                    countryCode = CountryCode,
                    turns = BestTurn
                });

                for (int i = playerRank; i < rankings.Count; i++)
                    rankings[i].rank = i + 1;

                if (rankings.Count > 5)
                    rankings.RemoveRange(5, rankings.Count - 5);
            }
            else
            {
                rankings.Add(new RankingData
                {
                    rank = playerRank,
                    userName = NickName,
                    score = BestScore,
                    countryCode = CountryCode,
                    turns = BestTurn
                });
            }
        }

        _cachedRankings = rankings;
    }

    public static void ClearAllData()
    {
        PlayerPrefs.DeleteAll();
        _cachedRankings = null;
    }
}