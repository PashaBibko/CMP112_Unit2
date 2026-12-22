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
        // Endless loop, could be handled by Update but done in a coroutine to take advantage of yield returns
        while (true)
        {
            // Spawns a new block and set's itself as the spawner so the block can interact with it when needed
            GameObject go = Instantiate(BlockPrefab, transform);
            Block block = go.GetComponent<Block>();
            block.mSpawner = this;

            // Calculates information about where the block should spawn depending on the previous spawns so it
            // is possible for the player to line them up perfectly
            float height = CurrentHightestBlockHeight + InitialHeight + 5.0f;
            float x = (mPreviousStopPosition ?? Vector3.zero).x;
            float z = (mPreviousStopPosition ?? Vector3.zero).z;
            
            // Chooses a random spawn configuration so blocks come from all 4 cardinal directions to give
            // the player more variety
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
                
                // Throws an exception if the configuration was not set to stop invalid Blocks
                // from being part of the game and causing other issues
                default:
                    throw new Exception("Unknown spawn type");
            }

            // Fetches the mesh renderer of the block and assigns it a random material from the selection. Also
            // makes sure that the material is different to the one that was assigned to the previous block
            // which is done via rejection sampling.
            MeshRenderer mr = go.GetComponent<MeshRenderer>();
            int matIndex;
            do {
                matIndex = Random.Range(0, BlockMaterials.Length);
            } while (matIndex == mPreviousMaterialIndex);
            mr.sharedMaterial = BlockMaterials[matIndex];
            mPreviousMaterialIndex = matIndex;

            // Waits until the player drops the block or the flag to force spawn a new block is set
            while (block.StoppedPosition == null && !mForceSpawnNewBlock)
                yield return null; // Returning null just waits until the next frame

            mPreviousStopPosition = block.StoppedPosition;
            mForceSpawnNewBlock = false; // Resets if it was turned on

            // Has a small pause between the block being dropped and the next one so they cannot overlap
            yield return new WaitForSeconds(0.4f);
        }
    }

    // Calculates the current speed of the game so it slowly increases as the tower gets larger and larger
    public float CurrentSpeed => Mathf.Clamp01((mTowerBlocks.Count / 100f + 1f) / 5.0f);

    private void Update()
    {
        // Updates the score text to display how many blocks make up the tower
        ScoreText.text = mTowerBlocks.Count.ToString();
        
        // Iterates over all of the blocks in the tower to get the height of the one currently at the top
        CurrentHightestBlockHeight = 0f;
        foreach (Block block in mTowerBlocks)
            CurrentHightestBlockHeight = Mathf.Max(CurrentHightestBlockHeight, block.transform.position.y);
    }

    public void ResetGame()
    {
        // Stops the ResetGameRoutine from running more than once at a time
        if (IsResetting)
            return;

        // Starts the coroutine which resets the game
        StartCoroutine(ResetGameRoutine());
    }

    private IEnumerator ResetGameRoutine()
    {
        // Sets the flag to stop the coroutine being run more than once at a time
        IsResetting = true;
        
        // Allows other parts of the tower to fall before they start getting destroyed
        yield return new WaitForSeconds(1.0f);

        // Gathers all the current children (spawned blocks) of the spawner, cannot use
        // the list of tower blocks as it does not always store all of the blocks as they
        // are only added on becoming part of the tower not when they are spawned in
        List<Transform> children = transform.Cast<Transform>().ToList();

        // Shrinks each of the spawned in blocks until they become invisible
        float lerp = 1f;
        while (!Mathf.Approximately(lerp, 0f))
        {
            lerp = Mathf.Clamp01(lerp - Time.deltaTime / 2f);
            foreach (Transform child in children)
                child.localScale = new Vector3(lerp * 5f, lerp, lerp * 5f);
            
            yield return null; // Returning null just waits until the next frame
        }
        
        // Destroys the blocks as they can no longer be seen
        foreach (Transform child in children)
            Destroy(child.gameObject);
        
        // Clears the tower blocks and previous stop position so the game starts from scratch
        mPreviousStopPosition = null;
        mTowerBlocks.Clear();
        
        // Forces the spawn loop to spawn a new block as it will be waiting for the current one
        // to drop, but we have already destroyed it, so it will never drop
        mForceSpawnNewBlock = true;
        
        // Allows the coroutine to be run again
        IsResetting = false;
    }
}
