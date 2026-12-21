using System.Collections;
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

    private bool mHasFullySpawned = false;

    private IEnumerator Start()
    {
        mHeight = transform.position.y;
        Body.useGravity = false;
        
        transform.localScale = Vector3.zero;
        float scale = 0f;

        while (!Mathf.Approximately(scale, 1.0f))
        {
            // Sometimes the block does not go the correct position initially
            // So we set it every frame just to make sure
            UpdatePosition();
            
            scale = Mathf.Clamp01(scale + Time.deltaTime * 2.5f);
            transform.localScale = new Vector3(scale * 5f, scale, scale * 5f);
            yield return null;
        }
        
        mHasFullySpawned = true;
    }

    private void Update()
    {
        if (!mHasFullySpawned)
            return;
        
        if (!HasStopped)
        {
            mLerp += Time.deltaTime * mSpawner.CurrentSpeed;
            mLerp %= 2f;

            UpdatePosition();

            if (Input.GetKeyDown(KeyCode.Space))
            {
                HasStopped = true;
                Body.useGravity = true;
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
