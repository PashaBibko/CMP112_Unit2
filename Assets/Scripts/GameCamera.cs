using UnityEngine;

public class GameCamera : MonoBehaviour
{
    [SerializeField] private Vector3 BasePosition;
    [SerializeField] private BlockSpawner Spawner;
    [SerializeField] private float MinHeight;

    private Vector3 mCameraVelocity;
    
    private void Awake() => transform.position = BasePosition;

    private void Update()
    {
        Vector3 targetPosition = BasePosition + Vector3.up * Spawner.CurrentHightestBlockHeight;
        targetPosition.y = Mathf.Max(MinHeight, targetPosition.y);
        
        transform.position = Vector3.SmoothDamp
        (
            transform.position,
            targetPosition,
            ref mCameraVelocity,
            0.5f
        );
    }
}
