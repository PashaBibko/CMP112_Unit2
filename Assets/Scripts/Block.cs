using UnityEngine;

public class Block : MonoBehaviour
{
    private float mLerp;

    [SerializeField] private Vector3 StartPosition;
    [SerializeField] private Vector3 EndPosition;

    private Vector3 mStoppedPosition;
    private float mHeight;
    
    public bool HasStopped { get; private set; } = false;

    private void Start()
    {
        mHeight = transform.position.y;
    }

    private void Update()
    {
        if (!HasStopped)
        {
            mLerp += Time.deltaTime;
            mLerp %= 1f;

            Vector3 pos = Vector3.Lerp(StartPosition, EndPosition, mLerp);
            pos.y = mHeight;

            transform.position = pos;

            if (Input.GetKeyDown(KeyCode.Space))
            {
                mStoppedPosition = transform.position;
                HasStopped = true;
            }
        }
        else
        {
            transform.position = mStoppedPosition;
        }
    }
}
