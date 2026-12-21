using UnityEngine;

public class Block : MonoBehaviour
{
    private float mLerp;

    [SerializeField] private Vector3 StartPosition;
    [SerializeField] private Vector3 EndPosition;

    private float mHeight;

    private void Start()
    {
        mHeight = transform.position.y;
    }

    private void Update()
    {
        mLerp += Time.deltaTime;
        mLerp %= 1f;

        Vector3 pos = Vector3.Lerp(StartPosition, EndPosition, mLerp);
        pos.y = mHeight;
        
        transform.position = pos;
    }
}
