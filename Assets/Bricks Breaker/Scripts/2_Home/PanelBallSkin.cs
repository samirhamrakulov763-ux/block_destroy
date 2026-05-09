using System.Collections.Generic;
using UnityEngine;

public enum CostType
{
    Default,
    Coin,
    Gem,
    Ads
}

[System.Serializable]
public class BallSkinData
{
    [HideInInspector] public int id;
    [HideInInspector] public bool isUnlock;
    public string ballName;
    public CostType costType;
    public int cost;
}

public class PanelBallSkin : PanelBase
{
    [Header("Ball Skin Data")]
    public BallSkinData[] ballDatas;
    public Sprite[] ballSprites;

    [Header("UI Elements")]
    public GameObject pListSlot;
    public Transform listTransform;
    public PanelBallSkinList selectSkinList;

    private List<PanelBallSkinList> panelBallLists = new List<PanelBallSkinList>();

    public override void SetData()
    {
        for (int i = 0; i < ballDatas.Length; i++)
        {
            ballDatas[i].id = i;
            
            GameObject obj = Instantiate(pListSlot, listTransform, false);
            PanelBallSkinList skinList = obj.GetComponent<PanelBallSkinList>();
            
            skinList.ballSkinData = ballDatas[i];
            skinList.SetList();
            panelBallLists.Add(skinList);
        }

        if (panelBallLists.Count > GameData.SelectBallNum)
        {
            panelBallLists[GameData.SelectBallNum].Select();
        }
    }

    public Sprite GetBallSprite(string name)
    {
        foreach (Sprite sprite in ballSprites)
        {
            if (name == sprite.name)
                return sprite;
        }
        return null;
    }
}