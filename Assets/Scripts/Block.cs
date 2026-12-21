using UnityEngine;

public class Block : MonoBehaviour
{
    [SerializeField] private Rigidbody Body;
    [SerializeField] private Vector3 StartPosition;
    [SerializeField] private Vector3 EndPosition;

    private bool mIsPartOfTower;
    private float mHeight;
    private float mLerp;

    internal BlockSpawner mSpawner;
    
    public bool HasStopped { get; private set; } = false;

    private void Awake()
    {
        mHeight = transform.position.y;
        Body.Sleep();
        
        UpdatePosition();
    }

    private void Update()
    {
        if (!HasStopped)
        {
            mLerp += Time.deltaTime * mSpawner.CurrentSpeed;
            mLerp %= 2f;

            UpdatePosition();

            if (Input.GetKeyDown(KeyCode.Space))
            {
                HasStopped = true;
                Body.WakeUp();
            }
        }
    }

    private void UpdatePosition()
    {
        Vector3 currentStart = mLerp <= 1f ? StartPosition : EndPosition;
        Vector3 currentEnd = mLerp <= 1f ? EndPosition : StartPosition;
        transform.position = new Vector3
        {
            x = Mathf.SmoothStep(currentStart.x, currentEnd.x, mLerp % 1f),
            y = mHeight,
            z = Mathf.SmoothStep(currentStart.z, currentEnd.z, mLerp % 1f)
        };
    }

    private void OnCollisionEnter(Collision coll)
    {
        if (mIsPartOfTower)
        {
            return;
        }

        if (coll.gameObject.TryGetComponent(out Block other))
        {
            if (other.mIsPartOfTower)
            {
                mSpawner.mTowerBlocks.Add(this);
                mIsPartOfTower = true;
            }
        }

        else if (coll.gameObject.name == "TowerBase")
        {
            mSpawner.mTowerBlocks.Add(this);
            mIsPartOfTower = true;
        }
    }
}
