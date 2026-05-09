using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class BlockGroup : MonoBehaviour
{
    public List<BlockBase> blockBases = new List<BlockBase>();
    public int id;

    private static readonly int[][] blockProbabilities = new int[][]
    {
        new int[] { 20, 50, 100 },                 // Turns 0-10
        new int[] { 5, 35, 75, 100 },              // Turns 11-20
        new int[] { 25, 60, 85, 100 },              // Turns 21-30
        new int[] { 10, 40, 75, 100 },              // Turns 31-40
        new int[] { 5, 35, 75, 100 },               // Turns 41-50
        new int[] { 30, 70, 100 },                   // Turns 51-60
        new int[] { 25, 65, 100 },                   // Turns 61-70
        new int[] { 20, 60, 100 },                   // Turns 71-80
        new int[] { 20, 60, 100 },                   // Turns 81-90
        new int[] { 15, 55, 100 },                   // Turns 91-100
        new int[] { 40, 100 },                       // Turns 101-200
        new int[] { 30, 100 }                        // Turns 201-300
    };

    private static readonly int[][] blockCounts = new int[][]
    {
        new int[] { 2, 3, 4 },
        new int[] { 2, 3, 4, 5 },
        new int[] { 3, 4, 5, 6 },
        new int[] { 3, 4, 5, 6 },
        new int[] { 3, 4, 5, 6 },
        new int[] { 4, 5, 6 },
        new int[] { 4, 5, 6 },
        new int[] { 4, 5, 6 },
        new int[] { 4, 5, 6 },
        new int[] { 4, 5, 6 },
        new int[] { 5, 6 },
        new int[] { 5, 6 }
    };

    public void SetBlockGroup(int num = 0, int health = 0)
    {
        id = num;
        CtrBlock.Instance.ShuffleSlot();

        int blockCount = GetBlockCount();
        for (int i = 0; i < blockCount && i < CtrBlock.Instance.firstTransform.Count; i++)
        {
            BlockBase blockBase;

            if (i == 0)
                blockBase = PoolManager.Spawn(CtrPool.Instance.pBlockAddBall, Vector3.zero, Quaternion.identity).GetComponent<BlockBase>();
            else
                blockBase = PoolManager.Spawn(CtrPool.Instance.pBlockDefault, Vector3.zero, Quaternion.identity).GetComponent<BlockBase>();

            if (blockBase == null) continue;

            blockBase.gameObject.tag = "Block";
            blockBase.Reset();
            blockBase.transform.SetParent(transform);
            blockBase.transform.position = CtrBlock.Instance.firstTransform[i].position;
            blockBase.blockGroup = this;
            blockBase.SetData(health);

            blockBases.Add(blockBase);
        }
    }

    private int GetBlockCount()
    {
        int turnCount = CtrGame.Instance.turnCount;
        int random = Random.Range(0, 100);

        int rangeIndex = GetRangeIndex(turnCount);
        int[] probs = blockProbabilities[rangeIndex];
        int[] counts = blockCounts[rangeIndex];

        for (int i = 0; i < probs.Length; i++)
        {
            if (random < probs[i])
                return counts[i];
        }

        return counts[counts.Length - 1];
    }

    private int GetRangeIndex(int turn)
    {
        if (turn <= 10) return 0;
        if (turn <= 20) return 1;
        if (turn <= 30) return 2;
        if (turn <= 40) return 3;
        if (turn <= 50) return 4;
        if (turn <= 60) return 5;
        if (turn <= 70) return 6;
        if (turn <= 80) return 7;
        if (turn <= 90) return 8;
        if (turn <= 100) return 9;
        if (turn <= 200) return 10;
        return 11;
    }

    public void Move(float time)
    {
        id++;
        transform.DOMove(CtrBlock.Instance.transfomY[id].position, time).SetEase(Ease.InOutSine).OnComplete(() =>
        {
            if (id >= CtrBlock.Instance.transfomY.Length - 1)
                Destory();
        });
    }

    public void Destory(bool isContinue = false)
    {
        int count = blockBases.Count;
        for (int i = 0; i < count; i++)
        {
            if (blockBases.Count > 0)
                blockBases[0]?.Destory();
        }

        if (!isContinue && count > 0)
            CtrGame.Instance.GameOver();

        blockBases.Clear();
        CtrBlock.Instance.blockGroups.Remove(this);
        PoolManager.Despawn(gameObject);
    }
}