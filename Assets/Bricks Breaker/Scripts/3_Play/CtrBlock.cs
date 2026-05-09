using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class CtrBlock : MonoBehaviour
{
    private static CtrBlock _instance;
    public static CtrBlock Instance
    {
        get
        {
            if (_instance == null)
                _instance = FindObjectOfType<CtrBlock>();
            return _instance;
        }
    }

    [Header("Block Settings")]
    public Transform[] transfomY;
    public List<Transform> firstTransform = new List<Transform>();
    public Sprite[] blockSprites;

    [HideInInspector] public List<BlockGroup> blockGroups = new List<BlockGroup>();

    public Sprite GetBlockSprite => blockSprites[Random.Range(0, blockSprites.Length)];

    public void ShuffleSlot()
    {
        firstTransform = Utility.ShuffleList(firstTransform);
    }

    public void SpwanBlock(int numY = 0, int health = 0)
    {
        BlockGroup blockGroup = PoolManager
            .Spawn(CtrPool.Instance.pBlockGroups, transfomY[numY].position, Quaternion.identity)
            .GetComponent<BlockGroup>();
            
        blockGroups.Add(blockGroup);
        blockGroup.SetBlockGroup(numY, health);
    }

    public void NextTurn(float time = 0.2f)
    {
        SoundManager.Instance?.PlayEffect(SoundList.sound_play_sfx_block_down);
        StartCoroutine(NextTurnCo(time));
    }

    private IEnumerator NextTurnCo(float time)
    {
        for (int i = 0; i < blockGroups.Count; i++)
        {
            blockGroups[i]?.Move(time);
        }

        yield return new WaitForSeconds(time);
        SpwanBlock(0, CtrGame.Instance.turnCount);

        CtrGame.Instance.NextTurnMoveEnd();
    }

    public void DestroyContinueBlock()
    {
        SoundManager.Instance?.PlayEffect(SoundList.sound_play_sfx_revival);
        
        for (int i = 0; i < 4 && blockGroups.Count > 0; i++)
        {
            blockGroups[0]?.Destory(true);
        }
    }

    public void CheckAllClear()
    {
        for (int i = 0; i < blockGroups.Count; i++)
        {
            if (blockGroups[i] != null && blockGroups[i].blockBases.Count > 0)
                return;
        }

        CtrUI.Instance?.AllClear();
    }
}