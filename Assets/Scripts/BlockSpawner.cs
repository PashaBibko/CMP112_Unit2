using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BlockSpawner : MonoBehaviour
{
    [SerializeField] private Material[] BlockMaterials;
    [SerializeField] public GameObject BlockPrefab;
    [SerializeField] public Vector3 InitialSpawn;
    [SerializeField] public Text ScoreText;

    public float CurrentHightestBlockHeight { get; private set; }

    internal readonly List<Block> mTowerBlocks = new();
    
    private IEnumerator Start()
    {
        while (true)
        {
            Vector3 spawnPosition = InitialSpawn + Vector3.up * (CurrentHightestBlockHeight + 2.5f);
            GameObject go = Instantiate(BlockPrefab, spawnPosition, Quaternion.identity);
            go.transform.SetParent(transform, true);
            
            Block block = go.GetComponent<Block>();
            block.mSpawner = this;
            
            MeshRenderer mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = BlockMaterials[Random.Range(0, BlockMaterials.Length)];

            while (!block.HasStopped)
                yield return null;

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
