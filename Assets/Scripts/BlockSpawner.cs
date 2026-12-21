using System.Collections;
using UnityEngine;

public class BlockSpawner : MonoBehaviour
{
    [SerializeField] public GameObject BlockPrefab;
    [SerializeField] public Vector3 InitialSpawn;
    [SerializeField] public float HeightIncrease;
    
    private float mCurrentHeightIncrease;

    private IEnumerator Start()
    {
        while (true)
        {
            Vector3 spawnPosition = InitialSpawn + Vector3.up * mCurrentHeightIncrease;
            mCurrentHeightIncrease += HeightIncrease;
            
            GameObject go = Instantiate(BlockPrefab, spawnPosition, Quaternion.identity);
            yield return new WaitForSeconds(0.5f);
        }
    }
}
