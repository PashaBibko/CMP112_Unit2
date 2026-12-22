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
        // Gravity is disabled until the player chooses for it to start falling
        Body.useGravity = false;
        
        // Makes the object invisible to start with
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
            yield return null; // Returning null just waits until the next frame
        }
        
        // Used to tell Update() that the starting coroutine has finished
        mHasFullySpawned = true;
    }

    private void Update()
    {
        // Early return if it hasn't fully spawned in yet or the game is being restarted
        if (!mHasFullySpawned || mSpawner.IsResetting)
            return;
        
        // Only moves the block if the player hasn't dropped it yet
        if (StoppedPosition == null)
        {
            // Lerp between the start and end position, so that the player has to time when it should land
            mLerp += Time.deltaTime * mSpawner.CurrentSpeed;
            mLerp %= 2f;
            UpdatePosition();

            // Detect the key getting pressed down, not checking if it is down to stop it getting dropped immediately
            // if the key hasn't been released since the last block object was dropped
            if (Input.GetKeyDown(KeyCode.Space))
            {
                StoppedPosition = transform.position;
                Body.useGravity = true;
            }
        }
    }

    private void UpdatePosition()
    {
        // Chooses the correct start and end position depending on the lerp
        Vector3 currentStart = mLerp <= 1f ? StartPosition : EndPosition;
        Vector3 currentEnd = mLerp <= 1f ? EndPosition : StartPosition;
        
        // Uses smoothstep instead of standard lerp so it is slowed down at the edges
        // and so it doesn't turn around abruptly
        transform.position = new Vector3
        {
            x = Mathf.SmoothStep(currentStart.x, currentEnd.x, mLerp % 1f),
            y = Mathf.SmoothStep(currentStart.y, currentEnd.y, mLerp % 1f),
            z = Mathf.SmoothStep(currentStart.z, currentEnd.z, mLerp % 1f)
        };
    }

    private void OnCollisionEnter(Collision coll)
    {
        // Stops the block being added to the tower before the player has chosen to drop it or if it
        // has already been added
        if (mIsPartOfTower || !mHasFullySpawned || StoppedPosition == null)
            return;

        // Checks to see if it was another block, and if it was only adds itself to the tower if that part
        // is already part of the tower
        if (coll.gameObject.TryGetComponent(out Block other))
        {
            if (other.mIsPartOfTower)
                AddToTower();
        }

        // Else checks if it collided with the base of the tower, in which case it is now part of the tower
        else if (coll.gameObject.name == "TowerBase")
            AddToTower();
    }

    private void AddToTower()
    {
        // Adds the block to the list of blocks in the tower held by the spawner and registers itself as part of
        // the tower so other blocks can check when/if they collide with it
        mSpawner.mTowerBlocks.Add(this);
        mIsPartOfTower = true;
        
        // Chooses and plays a sound effect depending on how the block landed, flat landings give better sounds
        Vector3 av = Body.angularVelocity;
        bool cleanLanding = Mathf.Abs(av.x) < 1.5f && Mathf.Abs(av.y) < 1.5f && Mathf.Abs(av.z) < 1.5f;
        SfxManager.Play(cleanLanding ? Sfx.ImpactLight : Sfx.ImpactHeavy);
    }
}
