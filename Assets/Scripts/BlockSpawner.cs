using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockSpawner : MonoBehaviour
{
    [SerializeField] public GameObject BlockPrefab;
    [SerializeField] public Vector3 InitialSpawn;
    
    private float mCurrentHightestBlockHeight;

    internal readonly List<Block> mTowerBlocks = new();
    
    private IEnumerator Start()
    {
        while (true)
        {
            Vector3 spawnPosition = InitialSpawn + Vector3.up * (mCurrentHightestBlockHeight + 5f);
            GameObject go = Instantiate(BlockPrefab, spawnPosition, Quaternion.identity);
            Block block = go.GetComponent<Block>();
            block.mSpawner = this;

            while (!block.HasStopped)
                yield return null;

            yield return new WaitForSeconds(0.25f);
        }
    }

    private void Update()
    {
        mCurrentHightestBlockHeight = 0f;
        foreach (Block block in mTowerBlocks)
            mCurrentHightestBlockHeight = Mathf.Max(mCurrentHightestBlockHeight, block.transform.position.y);
        
        Debug.Log(mCurrentHightestBlockHeight);
    }
}
