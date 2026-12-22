using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class BlockSpawner : MonoBehaviour
{
    [SerializeField] private Material[] BlockMaterials;
    [SerializeField] public GameObject BlockPrefab;
    [SerializeField] public float InitialHeight;
    [SerializeField] public Text ScoreText;
    [SerializeField] public float SpawnDistance;

    public float CurrentHightestBlockHeight { get; private set; }
    public bool IsResetting { get; private set; }

    internal readonly List<Block> mTowerBlocks = new();
    
    private int mPreviousMaterialIndex = -1;
    private Vector3? mPreviousStopPosition;
    private bool mForceSpawnNewBlock;

    private IEnumerator Start()
    {
        while (true)
        {
            GameObject go = Instantiate(BlockPrefab, transform);
            Block block = go.GetComponent<Block>();
            block.mSpawner = this;

            float height = CurrentHightestBlockHeight + InitialHeight + 5.0f;
            float x = (mPreviousStopPosition ?? Vector3.zero).x;
            float z = (mPreviousStopPosition ?? Vector3.zero).z;
            
            switch (Random.Range(0, 4))
            {
                case 0:
                    block.StartPosition = new Vector3(-SpawnDistance, height, z);
                    block.EndPosition = new Vector3(SpawnDistance, height, z);
                    break;
                
                case 1:
                    block.StartPosition = new Vector3(SpawnDistance, height, z);
                    block.EndPosition = new Vector3(-SpawnDistance, height, z);
                    break;
                
                case 2:
                    block.StartPosition = new Vector3(x, height, -SpawnDistance);
                    block.EndPosition = new Vector3(x, height, SpawnDistance);
                    break;
                
                case 3:
                    block.StartPosition = new Vector3(x, height, SpawnDistance);
                    block.EndPosition = new Vector3(x, height, -SpawnDistance);
                    break;
                
                default:
                    throw new Exception("Unknown spawn type");
            }

            MeshRenderer mr = go.GetComponent<MeshRenderer>();

            int matIndex;
            do {
                matIndex = Random.Range(0, BlockMaterials.Length);
            } while (matIndex == mPreviousMaterialIndex);
            mr.sharedMaterial = BlockMaterials[matIndex];
            mPreviousMaterialIndex = matIndex;

            while (block.StoppedPosition == null && !mForceSpawnNewBlock)
                yield return null;

            mPreviousStopPosition = block.StoppedPosition;
            mForceSpawnNewBlock = false; // Resets if it was turned on

            yield return new WaitForSeconds(0.4f);
        }
    }

    public float CurrentSpeed => Mathf.Clamp01((mTowerBlocks.Count / 100f + 1f) / 5.0f);

    private void Update()
    {
        ScoreText.text = mTowerBlocks.Count.ToString();
        
        CurrentHightestBlockHeight = 0f;
        foreach (Block block in mTowerBlocks)
            CurrentHightestBlockHeight = Mathf.Max(CurrentHightestBlockHeight, block.transform.position.y);
    }

    public void ResetGame()
    {
        if (IsResetting)
            return;

        StartCoroutine(ResetGameRoutine());
    }

    private IEnumerator ResetGameRoutine()
    {
        IsResetting = true;
        yield return new WaitForSeconds(1.0f);

        List<Transform> children = transform.Cast<Transform>().ToList();

        float lerp = 1f;
        while (!Mathf.Approximately(lerp, 0f))
        {
            lerp = Mathf.Clamp01(lerp - Time.deltaTime / 2f);
            foreach (Transform child in children)
                child.localScale = new Vector3(lerp * 5f, lerp, lerp * 5f);
            
            yield return null;
        }
        
        foreach (Transform child in children)
            Destroy(child.gameObject);
        
        mPreviousStopPosition = null;
        mForceSpawnNewBlock = true;
        mTowerBlocks.Clear();
        
        IsResetting = false;
    }
}
