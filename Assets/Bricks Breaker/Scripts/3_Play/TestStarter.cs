using UnityEngine;

public class TestStarter : MonoBehaviour
{
    [ContextMenu("Start Test Game (Wave 99999, Score 5,999,940)")]
    public void StartTestGame()
    {
        // Устанавливаем тестовый режим
        PlayerPrefs.SetInt("TestMode", 1);
        PlayerPrefs.Save();
        
        Debug.Log("Test mode activated! Starting at wave 99999 with score 5,999,940");
        Debug.Log("Wave 99999-100003: box_26");
        Debug.Log("Wave 100004-100007: box_27");
        Debug.Log("Wave 100008+: box_28");
        
        // Загружаем сцену игры
        PlayManager.Instance.LoadScene(Data.scene_play);
    }
    
    [ContextMenu("Disable Test Mode")]
    public void DisableTestMode()
    {
        PlayerPrefs.DeleteKey("TestMode");
        PlayerPrefs.Save();
        Debug.Log("Test mode disabled");
    }
    
    [ContextMenu("Clear All Game Data")]
    public void ClearAllGameData()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Debug.Log("All game data cleared");
    }
}