using System;
using System.Collections;
using System.Collections.Generic;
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

    internal readonly List<Block> mTowerBlocks = new();

    private IEnumerator Start()
    {
        Vector3? previousStopPosition = null;
        while (true)
        {
            GameObject go = Instantiate(BlockPrefab, transform);
            Block block = go.GetComponent<Block>();
            block.mSpawner = this;

            float height = CurrentHightestBlockHeight + InitialHeight + 5.0f;
            float x = (previousStopPosition ?? Vector3.zero).x;
            float z = (previousStopPosition ?? Vector3.zero).z;
            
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
            mr.sharedMaterial = BlockMaterials[Random.Range(0, BlockMaterials.Length)];

            while (block.StoppedPosition == null)
                yield return null;
            previousStopPosition = block.StoppedPosition;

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
}
