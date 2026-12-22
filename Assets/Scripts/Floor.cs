using UnityEngine;

public class Floor : MonoBehaviour
{
    [SerializeField] private BlockSpawner Spawner;
    
    private void OnCollisionEnter(Collision other)
    {
        if (!other.gameObject.TryGetComponent(out Block block))
            return;

        if (block.StoppedPosition == null)
            return;

        Spawner.ResetGame();
    }
}
