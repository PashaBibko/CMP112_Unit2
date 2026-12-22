using UnityEngine;

public class GameCamera : MonoBehaviour
{
    [SerializeField] private Vector3 BasePosition;
    [SerializeField] private BlockSpawner Spawner;
    [SerializeField] private float MinHeight;

    private Vector3 mCameraVelocity;

    private Vector3 GetCurrentTargetPosition()
    {
        Vector3 targetPosition = BasePosition + Vector3.up * (Spawner.CurrentHightestBlockHeight + 5f);
        targetPosition.y = Mathf.Max(MinHeight, targetPosition.y);
        
        if (Spawner.IsResetting)
            targetPosition.y = MinHeight;
        
        return targetPosition;
    }

    private void Awake() => transform.position = GetCurrentTargetPosition();

    private void Update()
    {
        transform.position = Vector3.SmoothDamp
        (
            transform.position,
            GetCurrentTargetPosition(),
            ref mCameraVelocity,
            0.5f
        );
    }
}
