using UnityEngine;

public class GameCamera : MonoBehaviour
{
    [SerializeField] private Vector3 BasePosition;
    [SerializeField] private BlockSpawner Spawner;
    [SerializeField] private float MinHeight;

    private Vector3 mCameraVelocity;

    private Vector3 GetCurrentTargetPosition()
    {
        // Adds a bit of height onto the tallest block so the player can see above it, also makes
        // the camera be above a minimum height so it doesn't end up in the floor
        Vector3 targetPosition = BasePosition + Vector3.up * (Spawner.CurrentHightestBlockHeight + 5f);
        targetPosition.y = Mathf.Max(MinHeight, targetPosition.y);
        
        // If the game is resetting it sets it to the minimum height so when the game is fully reset
        // the player can start the game immediately and doesn't have to wait for the camera to come down
        if (Spawner.IsResetting)
            targetPosition.y = MinHeight;
        
        return targetPosition;
    }

    // Sets it to the current target position so the game doesn't start with the camera immediately moving
    private void Awake() => transform.position = GetCurrentTargetPosition();

    private void Update()
    {
        // Moves the camera towards the target position, uses SmoothDamp so it is smooth at the start
        // and end and doesn't stop/start abruptly
        transform.position = Vector3.SmoothDamp
        (
            transform.position,
            GetCurrentTargetPosition(),
            ref mCameraVelocity,
            0.5f
        );
    }
}
