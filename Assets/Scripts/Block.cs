using System.Collections;
using UnityEngine;

public class Block : MonoBehaviour
{
    [SerializeField] private Rigidbody Body;
    
    public Vector3 StartPosition { get; set; }
    public Vector3 EndPosition { get; set; }

    private bool mHasFullySpawned;
    private bool mIsPartOfTower;
    private float mLerp;

    internal BlockSpawner mSpawner;
    
    public Vector3? StoppedPosition { get; private set; }

    private IEnumerator Start()
    {
        Body.useGravity = false;
        
        transform.localScale = Vector3.zero;
        float scale = 0f;

        while (!Mathf.Approximately(scale, 1.0f))
        {
            // Sometimes the block does not go the correct position initially
            // So we set it every frame just to make sure
            UpdatePosition();
            
            // They can also spawn spinning for some reason so we forcefully stop that
            transform.rotation = Quaternion.identity;
            Body.angularVelocity = Vector3.zero;
            
            scale = Mathf.Clamp01(scale + Time.deltaTime * 2.5f);
            transform.localScale = new Vector3(scale * 5f, scale, scale * 5f);
            yield return null;
        }
        
        mHasFullySpawned = true;
    }

    private void Update()
    {
        if (!mHasFullySpawned || mSpawner.IsResetting)
            return;
        
        if (StoppedPosition == null)
        {
            mLerp += Time.deltaTime * mSpawner.CurrentSpeed;
            mLerp %= 2f;

            UpdatePosition();

            if (Input.GetKeyDown(KeyCode.Space))
            {
                StoppedPosition = transform.position;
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
            y = Mathf.SmoothStep(currentStart.y, currentEnd.y, mLerp % 1f),
            z = Mathf.SmoothStep(currentStart.z, currentEnd.z, mLerp % 1f)
        };
    }

    private void OnCollisionEnter(Collision coll)
    {
        if (mIsPartOfTower || !mHasFullySpawned || StoppedPosition == null)
            return;

        if (coll.gameObject.TryGetComponent(out Block other))
        {
            if (other.mIsPartOfTower)
                AddToTower();
        }

        else if (coll.gameObject.name == "TowerBase")
            AddToTower();
    }

    private void AddToTower()
    {
        mSpawner.mTowerBlocks.Add(this);
        mIsPartOfTower = true;
        
        Vector3 av = Body.angularVelocity;
        bool cleanLanding = Mathf.Abs(av.x) < 1.5f && Mathf.Abs(av.y) < 1.5f && Mathf.Abs(av.z) < 1.5f;
        SfxManager.Play(cleanLanding ? Sfx.ImpactLight : Sfx.ImpactHeavy);
    }
}
