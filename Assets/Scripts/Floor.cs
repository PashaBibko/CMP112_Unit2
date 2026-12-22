using UnityEngine;

public class Floor : MonoBehaviour
{
    [SerializeField] private BlockSpawner Spawner;
    
    private void OnCollisionEnter(Collision other)
    {
        // Stops objects that are not blocks from ending the game
        if (!other.gameObject.TryGetComponent(out Block block))
            return;

        // If the block has not dropped yet, stops it from ending the game, happens when blocks spawn in
        // and have not been moved to their starting position yet
        if (block.StoppedPosition == null)
            return;

        Spawner.ResetGame();
    }
}
